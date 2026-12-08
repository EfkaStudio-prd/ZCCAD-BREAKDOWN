using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using LitCAD.ApplicationServices;
using LitCAD.DatabaseServices;
using OutPutG;
using netDxf;
using netDxf.Entities;

namespace LitCAD.Windows;

public class MainWin : Form
{
	public DxfDocument mdxd;

	public OutKF mOutK;

	public MachinePara mMachineP;

	private static MainWin m_ᜀ;

	private ToolStripMgr m_ᜁ;

	private IContainer m_ᜂ;

	private GroupBox m_ᜃ;

	private GroupBox m_ᜄ;

	private TabPage m_ᜅ;

	private Button m_ᜆ;

	private GroupBox m_ᜇ;

	private Button m_ᜈ;

	private Button m_ᜉ;

	private Button m_ᜊ;

	private Button m_ᜋ;

	private Button m_ᜌ;

	private Button m_ᜍ;

	private PictureBox m_ᜎ;

	private Button m_ᜏ;

	private GroupBox m_ᜐ;

	private Button m_ᜑ;

	private Button m__1712;

	private GroupBox m__1713;

	private Button m__1714;

	private TextBox m__1715;

	private TextBox m__1716;

	private Label m__1717;

	private Label m__1718;

	private Label m__1719;

	private Label m__171A;

	private Button m__171B;

	private GroupBox m__171C;

	private Button m__171D;

	private Button m__171E;

	private Button m_ᜟ;

	private GroupBox m_ᜠ;

	private Button m_ᜡ;

	private Button m_ᜢ;

	private Button m_ᜣ;

	private Button m_ᜤ;

	private Button m_ᜥ;

	private Button m_ᜦ;

	private Button m_ᜧ;

	private Button m_ᜨ;

	private TabControl m_ᜩ;

	private Button m_ᜪ;

	private Button m_ᜫ;

	private TextBox m_ᜬ;

	private Button m_ᜭ;

	private Button m_ᜮ;

	private Button m_ᜯ;

	public static MainWin Instance
	{
		get
		{
			MainWin result = default;
			while (true)
			{
				bool flag = MainWin.m_ᜀ == null;
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 0:
						if (flag)
						{
							num = 1;
							continue;
						}
						goto case 2;
					case 2:
						result = MainWin.m_ᜀ;
						num = 3;
						continue;
					case 1:
						MainWin.m_ᜀ = new MainWin();
						if (true)
						{
						}
						num = 2;
						continue;
					case 3:
						return result;
					}
					break;
				}
			}
		}
	}

	[DllImport("user32")]
	private static extern IntPtr GetActiveWindow();

	private MainWin()
	{
		int a_ = 17;
		mdxd = new DxfDocument();
		mOutK = null;
		mMachineP = new MachinePara();
		this.m_ᜁ = new ToolStripMgr();
		this.m_ᜂ = null;
		base._002Ector();
		ᜀ();
		try
		{
			string fileName = Application.StartupPath + Selections.b("⽲㡴ᙶၸᕺ卼ᙾ\ue280\uec82", a_);
			Icon = new Icon(fileName);
		}
		catch
		{
			int num = 0;
		}
		string text = Application.StartupPath + Selections.b("⽲╴ᙶ\u0b78\u1a7a㥼Ṿ\uf580\ue282ꮄ\ue386\ue888ﾊ", a_);
		dispKJ dispKJ2 = new dispKJ();
		dispKJ2.ShowDialog();
		if (File.Exists(text))
		{
			mMachineP = (MachinePara)SerialWorkData.UnSerializeCalibWorkData(text);
		}
		mOutK = new OutKF();
		mOutK.Dock = DockStyle.Fill;
		this.m_ᜃ.Controls.Add(mOutK);
		OutKF outKF = mOutK;
		outKF.mGetMarkPos = (OutKF.GetMarkAxisPos)Delegate.Combine(outKF.mGetMarkPos, new OutKF.GetMarkAxisPos(GetMarkAxisPosF));
		OutKF outKF2 = mOutK;
		outKF2.mSetYdxPos = (OutKF.SetYdxPos1)Delegate.Combine(outKF2.mSetYdxPos, new OutKF.SetYdxPos1(DispYdxP));
		mOutK.mGetDYMode = GetDYModeFun;
		GetIconFun1();
	}

	public void GetIconFun1()
	{
		int a_ = 9;
		while (true)
		{
			if (true)
			{
			}
			string text = Application.StartupPath + Selections.b("㝪Ŭnᙰᱲ൴䙶坸ᅺർ\u187e", a_);
			bool flag = File.Exists(text);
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
					this.m_ᜎ.Load(text);
					num = 0;
					continue;
				case 0:
					return;
				}
				break;
			}
		}
	}

	public void GetDYModeFun(ref int mode)
	{
		mode = mMachineP.dyDir;
	}

	public void DispYdxP()
	{
		if (true)
		{
		}
		WorkData wd = new WorkData();
		mOutK.getPreSideFrame(ref wd);
		DocumentForm documentForm = ActiveMdiChild as DocumentForm;
		documentForm.presenter.ᜬ();
		documentForm.presenter._1717(wd);
	}

	public void GetMarkAxisPosF(ref WorkData mDataW)
	{
		if (true)
		{
		}
		WorkData A_ = new WorkData();
		DocumentForm documentForm = ActiveMdiChild as DocumentForm;
		documentForm.presenter._1717(ref A_);
		mDataW = A_;
	}

	private void ᜌ()
	{
		switch (0)
		{
		}
		bool flag = default;
		while (true)
		{
			List<ToolStrip> list = ᜊ();
			ToolStripPanel toolStripPanle = this.m_ᜁ.GetToolStripPanle(DockStyle.Left);
			this.m_ᜄ.Controls.Add(toolStripPanle);
			int num = list.Count - 1;
			int num2 = 0;
			while (true)
			{
				switch (num2)
				{
				case 0:
				case 3:
					flag = num >= 0;
					num2 = 2;
					continue;
				case 2:
					if (!flag)
					{
						num2 = 1;
						continue;
					}
					toolStripPanle.Join(list[num]);
					num--;
					num2 = 3;
					continue;
				case 1:
					if (1 == 0)
					{
					}
					return;
				}
				break;
			}
		}
	}

	private MenuStrip ᜋ()
	{
		int a_ = 7;
		if (true)
		{
		}
		MenuStrip menuStrip = this.m_ᜁ.GetMenuStrip(Selections.b("⑨੪ѬŮ", a_));
		ᜀ(menuStrip);
		return menuStrip;
	}

	private void ᜀ(MenuStrip A_0)
	{
		int a_ = 9;
		if (true)
		{
		}
		ToolStripMenuItem toolStripMenuItem = new ToolStripMenuItem();
		toolStripMenuItem.Text = Selections.b("\uec0f鬢", a_);
		A_0.Items.Add(toolStripMenuItem);
		ToolStripMenuItem value = this.m_ᜁ.NewMenuItem(Selections.b("൪Ѭ\u036eᑰⱲ᭴ቶ\u0e78", a_), Selections.b("\udb0f露䅮彰嵲", a_), Resource1.file_new.ToBitmap(), ᝎ);
		toolStripMenuItem.DropDownItems.Add(value);
		ToolStripMenuItem value2 = this.m_ᜁ.NewMenuItem(Selections.b("൪Ѭ\u036eᑰⱲ\u1a74ݶᱸᕺ", a_), Selections.b("㠈洳䅮彰嵲", a_), Resource1.file_open.ToBitmap(), ᝍ);
		toolStripMenuItem.DropDownItems.Add(value2);
		ToolStripMenuItem value3 = this.m_ᜁ.NewMenuItem(Selections.b("൪Ѭ\u036eᑰⱲٴᙶ\u0f78Ṻ", a_), Selections.b("똥㔷", a_), Resource1.file_save.ToBitmap(), ᝌ);
		toolStripMenuItem.DropDownItems.Add(value3);
		ToolStripMenuItem value4 = this.m_ᜁ.NewMenuItem(Selections.b("൪Ѭ\u036eᑰⱲٴᙶ\u0f78Ṻᱼ౾", a_), Selections.b("费㔷唠彰嵲孴", a_), Resource1.file_saveas.ToBitmap(), ᝋ);
		toolStripMenuItem.DropDownItems.Add(value4);
	}

	private List<ToolStrip> ᜊ()
	{
		List<ToolStrip> list = new List<ToolStrip>();
		ToolStrip item = ᜇ();
		list.Add(item);
		List<ToolStrip> result = list;
		if (true)
		{
		}
		return result;
	}

	private ToolStrip ᜉ()
	{
		int a_ = 5;
		if (true)
		{
		}
		ToolStrip toolStrip = this.m_ᜁ.GetToolStrip(Selections.b("Ⅶhݪ\u086c", a_));
		ToolStripButton toolStripButton = this.m_ᜁ.NewToolStripButton(Selections.b("Ŧhݪ\u086cのὰᙲɴ", a_));
		toolStripButton.Text = "";
		toolStrip.Items.Add(toolStripButton);
		ToolStripButton toolStripButton2 = this.m_ᜁ.NewToolStripButton(Selections.b("Ŧhݪ\u086cのṰͲ\u1074\u1976", a_));
		toolStripButton2.Text = "";
		toolStrip.Items.Add(toolStripButton2);
		ToolStripButton toolStripButton3 = this.m_ᜁ.NewToolStripButton(Selections.b("Ŧhݪ\u086cのɰቲʹቶ", a_));
		toolStripButton3.Text = "";
		toolStrip.Items.Add(toolStripButton3);
		ToolStripButton toolStripButton4 = this.m_ᜁ.NewToolStripButton(Selections.b("Ŧhݪ\u086cのɰቲʹቶᡸࡺ", a_));
		toolStripButton4.Text = "";
		toolStrip.Items.Add(toolStripButton4);
		return toolStrip;
	}

	private ToolStrip ᜈ()
	{
		int a_ = 15;
		ToolStrip toolStrip = this.m_ᜁ.GetToolStrip(Selections.b("㑰\u1772ᱴͶ", a_));
		ToolStrip result = toolStrip;
		if (true)
		{
		}
		return result;
	}

	private ToolStrip ᜇ()
	{
		int a_ = 2;
		if (true)
		{
		}
		return this.m_ᜁ.GetToolStrip(Selections.b("\u2063ᑥ१ᵩ", a_));
	}

	private ToolStrip ᜆ()
	{
		int a_ = 2;
		if (true)
		{
		}
		return this.m_ᜁ.GetToolStrip(Selections.b("⥣॥౧\u0369੫\u176d", a_));
	}

	private ToolStrip ᜅ()
	{
		int a_ = 13;
		if (true)
		{
		}
		return this.m_ᜁ.GetToolStrip(Selections.b("⍮ၰੲ\u1074ն", a_));
	}

	private ToolStrip ᜄ()
	{
		int a_ = 2;
		if (true)
		{
		}
		return this.m_ᜁ.GetToolStrip(Selections.b("㑣ᑥݧ\u1a69५ᱭѯୱ", a_));
	}

	private ToolStripMenuItem ᜀ(string A_0, System.Drawing.Image A_1, EventHandler A_2)
	{
		if (true)
		{
		}
		ToolStripMenuItem toolStripMenuItem = new ToolStripMenuItem();
		toolStripMenuItem.Text = A_0;
		toolStripMenuItem.Image = A_1;
		toolStripMenuItem.Click += A_2;
		return toolStripMenuItem;
	}

	private void ᝎ(object A_0, EventArgs A_1)
	{
		ᜃ();
	}

	private void ᜃ()
	{
		if (true)
		{
		}
		DocumentForm documentForm = new DocumentForm(mMachineP);
		documentForm.Text = ᜂ();
		documentForm.MdiParent = this;
		documentForm.Dock = DockStyle.Fill;
		documentForm.Show();
		documentForm.SetActMachine(0);
	}

	private string ᜂ()
	{
		int a_ = 16;
		switch (0)
		{
		}
		uint result2 = default;
		bool flag5 = default;
		string text2 = default;
		DocumentForm documentForm = default;
		string result = default;
		bool flag3 = default;
		Database database = default;
		bool flag4 = default;
		bool flag2 = default;
		bool flag = default;
		while (true)
		{
			string text = Selections.b("ᱱᅳŵ", a_);
			uint num = 1u;
			Form[] mdiChildren = MdiChildren;
			int num2 = 0;
			int num3 = 12;
			while (true)
			{
				switch (num3)
				{
				case 16:
					num3 = 19;
					continue;
				case 1:
					num = result2 + 1;
					num3 = 14;
					continue;
				case 8:
					if (flag5)
					{
						num3 = 11;
						continue;
					}
					text2 = documentForm.Text;
					num3 = 10;
					continue;
				case 0:
				case 7:
					num2++;
					num3 = 15;
					continue;
				case 14:
					num3 = 16;
					continue;
				case 2:
					result = string.Format(Selections.b("ॱ䑳୵ͷ䭹Ż", a_), text, num);
					num3 = 3;
					continue;
				case 18:
					text2 = text2.Substring(text.Length);
					result2 = 0u;
					flag3 = uint.TryParse(text2, out result2);
					num3 = 6;
					continue;
				case 6:
					if (flag3)
					{
						num3 = 5;
						continue;
					}
					goto case 16;
				case 11:
					text2 = Path.GetFileNameWithoutExtension(database.fileName);
					num3 = 20;
					continue;
				case 12:
				case 15:
					num3 = 9;
					continue;
				case 9:
				{
					if (num2 >= mdiChildren.Length)
					{
						num3 = 2;
						continue;
					}
					Form form = mdiChildren[num2];
					documentForm = form as DocumentForm;
					flag4 = documentForm == null;
					num3 = 13;
					continue;
				}
				case 19:
					num3 = 0;
					continue;
				case 13:
					if (!flag4)
					{
						text2 = "";
						database = documentForm.document.database;
						flag5 = database.fileName != null;
						num3 = 8;
					}
					else
					{
						num3 = 21;
					}
					continue;
				case 21:
					if (true)
					{
					}
					num3 = 7;
					continue;
				case 10:
				case 20:
					text2 = text2.ToLower();
					flag2 = text2.IndexOf(text) == 0;
					num3 = 4;
					continue;
				case 4:
					if (flag2)
					{
						num3 = 18;
						continue;
					}
					goto case 19;
				case 5:
					flag = result2 >= num;
					num3 = 17;
					continue;
				case 17:
					if (flag)
					{
						num3 = 1;
						continue;
					}
					goto case 14;
				case 3:
					return result;
				}
				break;
			}
		}
	}

	private void ᝍ(object A_0, EventArgs A_1)
	{
		int a_ = 16;
		while (true)
		{
			OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.Filter = Selections.b("㹱ᵳɵ㭷㭹㡻落瘱ꪁ꺃ꢅ\ue487\ue389\uf88b\ued8d\uf18f\uf691꾓법뚗ﺙ\ue49b\uf89d覟\udea1躣袥쒧쎩\ud8ab춭톯횱辳鲵隷\udeb9쒻\ud8bd", a_);
			openFileDialog.ValidateNames = true;
			openFileDialog.CheckPathExists = true;
			openFileDialog.CheckFileExists = true;
			bool flag = openFileDialog.ShowDialog() == DialogResult.OK;
			if (true)
			{
			}
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (flag)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
				{
					string fileName = openFileDialog.FileName;
					ᜀ(fileName, 1);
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

	public void FileSaveDxf()
	{
		int a_ = 18;
		switch (0)
		{
		}
		Database database = default;
		bool flag20 = default;
		List<CombinateData> list2 = default;
		int num2 = default;
		List<EntityObject> list = default;
		bool flag11 = default;
		bool flag15 = default;
		Entity current = default;
		netDxf.Entities.Polyline polyline3 = default;
		PolySline polySline = default;
		int numberOfVertices2 = default;
		List<SplineVertex> list4 = default;
		int num6 = default;
		List<SplineVertex> list3 = default;
		int num4 = default;
		bool flag9 = default;
		bool flag10 = default;
		int numberOfVertices3 = default;
		netDxf.Entities.Polyline polyline = default;
		int num3 = default;
		bool flag19 = default;
		bool flag17 = default;
		int num5 = default;
		int numberOfVertices = default;
		LitCAD.DatabaseServices.Polyline polyline2 = default;
		bool flag14 = default;
		bool flag7 = default;
		bool flag8 = default;
		bool flag5 = default;
		bool flag12 = default;
		bool flag4 = default;
		bool flag18 = default;
		bool flag16 = default;
		bool flag13 = default;
		IEnumerator<Entity> enumerator = default;
		bool flag6 = default;
		string fileName = default;
		SaveFileDialog saveFileDialog = default;
		Block block = default;
		bool flag3 = default;
		bool flag2 = default;
		while (true)
		{
			DocumentForm documentForm = ActiveMdiChild as DocumentForm;
			bool flag = documentForm == null;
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
					database = documentForm.document.database;
					flag20 = database.fileName == null;
					num = 8;
					continue;
				case 10:
					try
					{
						num = 30;
						while (true)
						{
							switch (num)
							{
							case 2:
							case 3:
							case 7:
							case 41:
							case 53:
								num = 29;
								continue;
							case 8:
							{
								Vector2 startPoint2 = new Vector2(list2[num2]._vertices[0].x, list2[num2]._vertices[0].y);
								Vector2 endPoint2 = new Vector2(list2[num2]._vertices[1].x, list2[num2]._vertices[1].y);
								netDxf.Entities.Line line3 = new netDxf.Entities.Line(startPoint2, endPoint2);
								mdxd.AddEntity(line3);
								list.Add(line3);
								num = 32;
								continue;
							}
							case 44:
								if (flag11)
								{
									num = 55;
									continue;
								}
								flag15 = current is LitCAD.DatabaseServices.Arc;
								num = 16;
								continue;
							case 43:
								mdxd.AddEntity(polyline3);
								list.Add(polyline3);
								num = 53;
								continue;
							case 18:
								polySline = (PolySline)current;
								numberOfVertices2 = polySline.NumberOfVertices;
								list4 = new List<SplineVertex>();
								num6 = 0;
								num = 25;
								continue;
							case 4:
							case 22:
							case 32:
							case 33:
							case 38:
							case 57:
								num2++;
								num = 52;
								continue;
							case 35:
								list3 = new List<SplineVertex>();
								num4 = 0;
								num = 20;
								continue;
							case 36:
								if (flag9)
								{
									num = 8;
									continue;
								}
								flag10 = list2[num2].PointTyte == 1;
								num = 49;
								continue;
							case 37:
							{
								CombinateType combinateType = (CombinateType)current;
								list2 = new List<CombinateData>();
								list2 = combinateType.GetPolylineAV();
								numberOfVertices3 = combinateType.NumberOfVertices;
								num2 = 0;
								num = 34;
								continue;
							}
							case 46:
								polyline = new netDxf.Entities.Polyline();
								num3 = 0;
								num = 0;
								continue;
							case 5:
							case 25:
								flag19 = num6 < numberOfVertices2;
								num = 50;
								continue;
							case 50:
							{
								if (!flag19)
								{
									num = 39;
									continue;
								}
								SplineVertex item4 = new SplineVertex(polySline.GetPointAt(num6).x, polySline.GetPointAt(num6).y, 0.0);
								list4.Add(item4);
								num6++;
								num = 5;
								continue;
							}
							case 27:
							case 54:
								flag17 = num5 < numberOfVertices;
								num = 31;
								continue;
							case 31:
								if (flag17)
								{
									PolylineVertex item3 = new PolylineVertex(polyline2.GetPointAt(num5).x, polyline2.GetPointAt(num5).y, 0.0);
									polyline3.Vertexes.Add(item3);
									num5++;
									num = 54;
								}
								else
								{
									num = 43;
								}
								continue;
							case 15:
							case 20:
								flag14 = num4 < list2[num2]._vertices.Count;
								num = 12;
								continue;
							case 12:
							{
								if (!flag14)
								{
									num = 11;
									continue;
								}
								SplineVertex item2 = new SplineVertex(list2[num2]._vertices[num4].x, list2[num2]._vertices[num4].y, 0.0);
								list3.Add(item2);
								num4++;
								num = 15;
								continue;
							}
							case 39:
							{
								List<double> sPlineKnotVector = polySline.GetSPlineKnotVector();
								Spline spline2 = new Spline(list4, sPlineKnotVector, 3);
								mdxd.AddEntity(spline2);
								list.Add(spline2);
								num = 2;
								continue;
							}
							case 47:
								if (flag7)
								{
									num = 18;
									continue;
								}
								flag8 = current is CombinateType;
								num = 45;
								continue;
							case 9:
								num = 57;
								continue;
							case 55:
							{
								LitCAD.DatabaseServices.Line line = (LitCAD.DatabaseServices.Line)current;
								Vector2 startPoint = new Vector2(line.startPoint.x, line.startPoint.y);
								Vector2 endPoint = new Vector2(line.endPoint.x, line.endPoint.y);
								netDxf.Entities.Line line2 = new netDxf.Entities.Line(startPoint, endPoint);
								mdxd.AddEntity(line2);
								list.Add(line2);
								num = 41;
								continue;
							}
							case 42:
								if (flag5)
								{
									num = 9;
									continue;
								}
								flag12 = list2[num2].PointTyte == 4;
								num = 6;
								continue;
							case 49:
								if (flag10)
								{
									num = 26;
									continue;
								}
								flag4 = list2[num2].PointTyte == 2;
								num = 40;
								continue;
							case 26:
								num = 38;
								continue;
							case 34:
							case 52:
								flag18 = num2 < numberOfVertices3;
								num = 13;
								continue;
							case 13:
								if (flag18)
								{
									flag9 = list2[num2].PointTyte == 0;
									num = 36;
								}
								else
								{
									num = 24;
								}
								continue;
							case 1:
								if (!flag16)
								{
									flag7 = current is PolySline;
									num = 47;
								}
								else
								{
									num = 14;
								}
								continue;
							case 16:
								if (!flag15)
								{
									flag16 = current is LitCAD.DatabaseServices.Polyline;
									num = 1;
								}
								else
								{
									num = 21;
								}
								continue;
							case 24:
								num = 7;
								continue;
							case 45:
								if (flag8)
								{
									num = 37;
									continue;
								}
								goto case 2;
							case 14:
								polyline2 = (LitCAD.DatabaseServices.Polyline)current;
								polyline3 = new netDxf.Entities.Polyline();
								numberOfVertices = polyline2.NumberOfVertices;
								num5 = 0;
								num = 27;
								continue;
							case 10:
								if (flag13)
								{
									num = 35;
									continue;
								}
								goto case 4;
							case 21:
								num = 3;
								continue;
							case 23:
								num = 33;
								continue;
							case 19:
								mdxd.AddEntity(polyline);
								list.Add(polyline);
								num = 22;
								continue;
							case 6:
								if (!flag12)
								{
									flag13 = list2[num2].PointTyte == 5;
									num = 10;
								}
								else
								{
									num = 46;
								}
								continue;
							default:
								num = 48;
								continue;
							case 48:
								if (enumerator.MoveNext())
								{
									current = enumerator.Current;
									flag11 = current is LitCAD.DatabaseServices.Line;
									num = 44;
								}
								else
								{
									num = 56;
								}
								continue;
							case 0:
							case 17:
								flag6 = num3 < list2[num2]._vertices.Count;
								num = 51;
								continue;
							case 51:
							{
								if (!flag6)
								{
									num = 19;
									continue;
								}
								PolylineVertex item = new PolylineVertex(list2[num2]._vertices[num3].x, list2[num2]._vertices[num3].y, 0.0);
								polyline.Vertexes.Add(item);
								num3++;
								num = 17;
								continue;
							}
							case 11:
							{
								List<double> knot = list2[num2].knot;
								Spline spline = new Spline(list3, knot, 3);
								mdxd.AddEntity(spline);
								list.Add(spline);
								num = 4;
								continue;
							}
							case 40:
								if (!flag4)
								{
									flag5 = list2[num2].PointTyte == 3;
									num = 42;
								}
								else
								{
									num = 23;
								}
								continue;
							case 56:
								num = 28;
								continue;
							case 28:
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
									num = 1;
									continue;
								}
								break;
							case 1:
								enumerator.Dispose();
								num = 0;
								continue;
							case 0:
								break;
							}
							break;
						}
					}
					mdxd.Save(fileName);
					mdxd.RemoveEntity(list);
					num = 5;
					continue;
				case 8:
					if (flag20)
					{
						num = 12;
						continue;
					}
					goto case 6;
				case 5:
					num = 2;
					continue;
				case 4:
					num = 7;
					continue;
				case 2:
					num = 6;
					continue;
				case 11:
					fileName = saveFileDialog.FileName;
					block = database.blockTable[Selections.b("㥳\u1975ᱷόၻ\u2d7d\uf07f\ue381\ue783\ue385", a_)] as Block;
					flag3 = block != null;
					num = 9;
					continue;
				case 9:
					if (flag3)
					{
						num = 3;
						continue;
					}
					goto case 5;
				case 12:
					saveFileDialog = new SaveFileDialog();
					saveFileDialog.Title = Selections.b("ꤼ⸮", a_);
					saveFileDialog.Filter = Selections.b("\u1073\u0e75ṷﴜ訵噽ꩿ겁\ue083ﺅ\uee87ꎉ\uf08b\ua48d뺏\uf691\uec93\uf095", a_);
					saveFileDialog.FilterIndex = 0;
					saveFileDialog.RestoreDirectory = true;
					saveFileDialog.CheckPathExists = true;
					flag2 = saveFileDialog.ShowDialog() == DialogResult.OK;
					num = 0;
					continue;
				case 0:
					if (flag2)
					{
						num = 11;
						continue;
					}
					goto case 2;
				case 3:
					list = new List<EntityObject>();
					enumerator = block.GetEnumerator();
					num = 10;
					continue;
				case 6:
				case 7:
					if (1 == 0)
					{
					}
					return;
				}
				break;
			}
		}
	}

	public void OnFileSaveF()
	{
		int a_ = 17;
		switch (0)
		{
		}
		SaveFileDialog saveFileDialog = default;
		bool flag2 = default;
		while (true)
		{
			if (true)
			{
			}
			DocumentForm documentForm = ActiveMdiChild as DocumentForm;
			bool flag = documentForm == null;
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
					Database database = documentForm.document.database;
					saveFileDialog = new SaveFileDialog();
					saveFileDialog.Title = Selections.b("긽\u2d2f", a_);
					saveFileDialog.Filter = Selections.b("㝲ᑴͶᡸﰟ謲坾ꮀ궂\ue184\ue686ﶈ\uea8aꒌ\uf38e뮐붒\uf194\uf696\ued98漢", a_);
					saveFileDialog.FilterIndex = 0;
					saveFileDialog.RestoreDirectory = true;
					saveFileDialog.CheckPathExists = true;
					saveFileDialog.FileName = documentForm.Text;
					flag2 = saveFileDialog.ShowDialog() == DialogResult.OK;
					num = 5;
					continue;
				}
				case 6:
				{
					string fileName = saveFileDialog.FileName;
					documentForm.ᜀ(fileName, A_1: true);
					num = 4;
					continue;
				}
				case 5:
					if (flag2)
					{
						num = 6;
						continue;
					}
					goto case 4;
				case 2:
					num = 0;
					continue;
				case 0:
					return;
				case 4:
					num = 3;
					continue;
				case 3:
					return;
				}
				break;
			}
		}
	}

	private void ᜀ(string A_0, int A_1)
	{
		int a_ = 15;
		switch (0)
		{
		}
		DocumentForm documentForm = default;
		bool flag = default;
		bool flag2 = default;
		bool flag3 = default;
		string text2 = default;
		bool flag4 = default;
		DocumentForm documentForm2 = default;
		while (true)
		{
			string text = A_0.ToLower();
			Form[] mdiChildren = MdiChildren;
			int num = 0;
			int num2 = 9;
			while (true)
			{
				int num3;
				switch (num2)
				{
				case 10:
					num2 = 15;
					continue;
				case 15:
					num3 = (File.Exists(A_0) ? 1 : 0);
					goto IL_011b;
				case 8:
				case 9:
					num2 = 19;
					continue;
				case 19:
				{
					if (num >= mdiChildren.Length)
					{
						num2 = 0;
						continue;
					}
					Form form = mdiChildren[num];
					documentForm = form as DocumentForm;
					flag = documentForm == null;
					num2 = 6;
					continue;
				}
				case 1:
					if (flag2)
					{
						num2 = 11;
						continue;
					}
					flag3 = text == text2;
					num2 = 3;
					continue;
				case 20:
					if (flag4)
					{
						num2 = 5;
						continue;
					}
					goto case 21;
				case 18:
					num2 = 7;
					continue;
				case 0:
					documentForm2 = new DocumentForm(mMachineP);
					num2 = 13;
					continue;
				case 13:
					num2 = ((A_0 == null) ? 16 : 10);
					continue;
				case 21:
					documentForm2.MdiParent = this;
					documentForm2.WindowState = FormWindowState.Maximized;
					documentForm2.Show();
					documentForm2.SetActMachine(A_1);
					num2 = 12;
					continue;
				case 12:
					return;
				case 11:
					documentForm._MachinePara = mMachineP;
					documentForm.presenter._1718((_1757.ᜅ)FileSaveDxf);
					documentForm.presenter._1717((_1757.ᜄ)OnFileSaveF);
					documentForm.ᜁ(A_0);
					documentForm.SetActMachine(A_1);
					num2 = 17;
					continue;
				case 17:
					if (1 == 0)
					{
					}
					return;
				case 5:
					documentForm2.presenter._1718((_1757.ᜅ)FileSaveDxf);
					documentForm2.presenter._1717((_1757.ᜄ)OnFileSaveF);
					documentForm2._MachinePara = mMachineP;
					documentForm2.ᜁ(A_0);
					num2 = 21;
					continue;
				case 16:
					num3 = 0;
					goto IL_011b;
				case 3:
					num2 = (flag3 ? 2 : 4);
					continue;
				case 6:
					if (!flag)
					{
						text2 = documentForm.fileFullPath.ToLower();
						flag2 = text2 == Selections.b("ᕰᱲᙴɶᑸṺ፼\u0b7e\ue780\uec82\uf784\uea86", a_);
						num2 = 1;
					}
					else
					{
						num2 = 18;
					}
					continue;
				case 2:
					documentForm.Activate();
					num2 = 14;
					continue;
				case 14:
					return;
				case 4:
				case 7:
					{
						num++;
						num2 = 8;
						continue;
					}
					IL_011b:
					flag4 = (byte)num3 != 0;
					num2 = 20;
					continue;
				}
				break;
			}
		}
	}

	private void ᝌ(object A_0, EventArgs A_1)
	{
		int a_ = 14;
		switch (0)
		{
		}
		bool flag2 = default;
		SaveFileDialog saveFileDialog = default;
		bool flag3 = default;
		while (true)
		{
			DocumentForm documentForm = ActiveMdiChild as DocumentForm;
			bool flag = documentForm == null;
			int num = 6;
			while (true)
			{
				switch (num)
				{
				case 6:
				{
					if (flag)
					{
						num = 1;
						continue;
					}
					Database database = documentForm.document.database;
					flag2 = database.fileName == null;
					num = 5;
					continue;
				}
				case 9:
					num = 3;
					continue;
				case 3:
					return;
				case 2:
					saveFileDialog = new SaveFileDialog();
					saveFileDialog.Title = Selections.b("괠⨪", a_);
					saveFileDialog.Filter = Selections.b("㱯\u1b71s㕵㥷㹹\ufb1e蠳\ua87f\ua881ꪃ\uea85\ue187ﺉ\uef8b\uef8d\uf48f뮑\ue893법뚗\uf699\uf59b\uea9d쎟쎡삣", a_);
					saveFileDialog.FilterIndex = 0;
					saveFileDialog.RestoreDirectory = true;
					saveFileDialog.CheckPathExists = true;
					saveFileDialog.FileName = documentForm.Text;
					flag3 = saveFileDialog.ShowDialog() == DialogResult.OK;
					num = 0;
					continue;
				case 0:
					if (flag3)
					{
						num = 7;
						continue;
					}
					goto case 9;
				case 1:
					num = 8;
					continue;
				case 8:
					return;
				case 4:
					return;
				case 5:
					if (!flag2)
					{
						documentForm.ᜐ();
						num = 4;
						continue;
					}
					if (true)
					{
					}
					num = 2;
					continue;
				case 7:
				{
					string fileName = saveFileDialog.FileName;
					documentForm.ᜀ(fileName, A_1: true);
					num = 9;
					continue;
				}
				}
				break;
			}
		}
	}

	private void ᝋ(object A_0, EventArgs A_1)
	{
		switch (0)
		{
		default:
			if (true)
			{
			}
			while (true)
			{
				DocumentForm documentForm = ActiveMdiChild as DocumentForm;
				bool flag = documentForm == null;
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 3:
						if (flag)
						{
							num = 2;
							continue;
						}
						documentForm.ᜎ();
						num = 0;
						continue;
					case 0:
						return;
					case 2:
						num = 1;
						continue;
					case 1:
						return;
					}
					break;
				}
			}
		}
	}

	protected override void OnMdiChildActivate(EventArgs e)
	{
		int a_ = 19;
		switch (0)
		{
		}
		IEnumerator enumerator2 = default;
		bool flag3 = default;
		Control control2 = default;
		bool flag = default;
		Control control = default;
		bool flag2 = default;
		while (true)
		{
			base.OnMdiChildActivate(e);
			DocumentForm documentForm = ActiveMdiChild as DocumentForm;
			IEnumerator enumerator = Controls.GetEnumerator();
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 3:
					enumerator2 = Controls.GetEnumerator();
					num = 4;
					continue;
				case 0:
					ToolStripManager.RevertMerge(this.m_ᜁ.GetToolStrip(Selections.b("ぴ፶ၸ\u0f7a", a_)));
					ToolStripManager.Merge(documentForm.toolstripMgr.GetToolStrip(Selections.b("ぴ፶ၸ\u0f7a", a_)), this.m_ᜁ.GetToolStrip(Selections.b("ぴ፶ၸ\u0f7a", a_)));
					ToolStripManager.RevertMerge(this.m_ᜁ.GetToolStrip(Selections.b("ㅴնᡸ౺", a_)));
					ToolStripManager.Merge(documentForm.toolstripMgr.GetToolStrip(Selections.b("ㅴնᡸ౺", a_)), this.m_ᜁ.GetToolStrip(Selections.b("ㅴնᡸ౺", a_)));
					ToolStripManager.RevertMerge(this.m_ᜁ.GetToolStrip(Selections.b("㡴ᡶᵸቺ᭼پ", a_)));
					ToolStripManager.Merge(documentForm.toolstripMgr.GetToolStrip(Selections.b("㡴ᡶᵸቺ᭼پ", a_)), this.m_ᜁ.GetToolStrip(Selections.b("㡴ᡶᵸቺ᭼پ", a_)));
					ToolStripManager.RevertMerge(this.m_ᜁ.GetToolStrip(Selections.b("㥴ᙶxṺ\u0f7c", a_)));
					ToolStripManager.Merge(documentForm.toolstripMgr.GetToolStrip(Selections.b("㥴ᙶxṺ\u0f7c", a_)), this.m_ᜁ.GetToolStrip(Selections.b("㥴ᙶxṺ\u0f7c", a_)));
					ToolStripManager.RevertMerge(this.m_ᜁ.GetToolStrip(Selections.b("╴նᙸ\u0b7a\u187cൾ\uf580廒", a_)));
					ToolStripManager.Merge(documentForm.toolstripMgr.GetToolStrip(Selections.b("╴նᙸ\u0b7a\u187cൾ\uf580廒", a_)), this.m_ᜁ.GetToolStrip(Selections.b("╴նᙸ\u0b7a\u187cൾ\uf580廒", a_)));
					num = 3;
					continue;
				case 2:
					try
					{
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 5:
								num = 3;
								continue;
							case 4:
								if (flag3)
								{
									num = 0;
									continue;
								}
								goto case 5;
							default:
								num = 6;
								continue;
							case 6:
								if (enumerator.MoveNext())
								{
									control2 = (Control)enumerator.Current;
									flag3 = control2 is ToolStripPanel;
									num = 4;
								}
								else
								{
									num = 7;
								}
								continue;
							case 0:
								((ToolStripPanel)control2).SuspendLayout();
								num = 5;
								continue;
							case 7:
								num = 2;
								continue;
							case 2:
								break;
							}
							break;
						}
					}
					finally
					{
						while (true)
						{
							IL_031f:
							IDisposable disposable = enumerator as IDisposable;
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 2:
									if (disposable != null)
									{
										num = 1;
										continue;
									}
									goto end_IL_030c;
								case 1:
									disposable.Dispose();
									num = 0;
									continue;
								case 0:
									goto end_IL_030c;
								}
								goto IL_031f;
								continue;
								end_IL_030c:
								break;
							}
							break;
						}
					}
					if (true)
					{
					}
					flag = documentForm != null;
					num = 1;
					continue;
				case 4:
					try
					{
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 3:
								((ToolStripPanel)control).ResumeLayout();
								num = 2;
								break;
							case 7:
								if (flag2)
								{
									num = 3;
									break;
								}
								goto case 2;
							case 2:
								num = 6;
								break;
							default:
								num = 4;
								break;
							case 4:
								if (enumerator2.MoveNext())
								{
									control = (Control)enumerator2.Current;
									flag2 = control is ToolStripPanel;
									num = 7;
								}
								else
								{
									num = 5;
								}
								break;
							case 5:
								num = 0;
								break;
							case 0:
								return;
							}
						}
					}
					finally
					{
						while (true)
						{
							IL_0424:
							IDisposable disposable = enumerator2 as IDisposable;
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (disposable != null)
									{
										num = 2;
										continue;
									}
									goto end_IL_0411;
								case 2:
									disposable.Dispose();
									num = 1;
									continue;
								case 1:
									goto end_IL_0411;
								}
								goto IL_0424;
								continue;
								end_IL_0411:
								break;
							}
							break;
						}
					}
				case 1:
					if (flag)
					{
						num = 0;
						continue;
					}
					goto case 3;
				}
				break;
			}
		}
	}

	private void ᝊ(object A_0, EventArgs A_1)
	{
		while (true)
		{
			DocumentForm documentForm = ActiveMdiChild as DocumentForm;
			bool flag = documentForm != null;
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
					goto case 2;
				case 0:
					documentForm._1713();
					num = 2;
					continue;
				case 2:
					if (1 == 0)
					{
					}
					return;
				}
				break;
			}
		}
	}

	private void ᝉ(object A_0, EventArgs A_1)
	{
		int a_ = 17;
		bool flag2 = default;
		while (true)
		{
			ᜌ();
			string[] commandLineArgs = Environment.GetCommandLineArgs();
			bool flag = commandLineArgs.Length == 2;
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (flag)
					{
						num = 0;
						continue;
					}
					if (true)
					{
					}
					ᜃ();
					num = 2;
					continue;
				case 7:
					this.m_ᜩ.TabPages[0].Text = Selections.b("\uf417茺", a_);
					this.m_ᜃ.Text = Selections.b("\ue0fd輥", a_);
					mOutK.setEnglishText();
					num = 6;
					continue;
				case 2:
				case 3:
					this.m__1716.Text = mMachineP.MachineSizeX.ToString();
					this.m__1715.Text = mMachineP.MachineSizeY.ToString();
					SetControlLanguage(mMachineP.mLanguage);
					flag2 = mMachineP.mLanguage == 0;
					num = 1;
					continue;
				case 1:
					if (flag2)
					{
						num = 7;
						continue;
					}
					this.m_ᜩ.TabPages[0].Text = Selections.b("㕲ᱴ᭶ᱸ", a_);
					this.m_ᜃ.Text = Selections.b("ᱲtͶॸ\u0e7aॼ", a_);
					mOutK.setEnglishText(1);
					num = 5;
					continue;
				case 0:
					ᜀ(commandLineArgs[1], 0);
					num = 3;
					continue;
				case 5:
				case 6:
					Application.Idle += ᝊ;
					return;
				}
				break;
			}
		}
	}

	private void ᝈ(object A_0, EventArgs A_1)
	{
		int a_ = 3;
		while (true)
		{
			if (true)
			{
			}
			OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.Filter = Selections.b("⥤\u0e66ᵨ⡪ⱬ⭮\uf615蔼嵴嵶坸\u177aᑼ\u0b7e\ue280\ue282\ue184벆ꎈꖊ\ue98c\uf78e\uf790몒\ue994붖래\uf79a\uf49c\ueb9e슠슢솤鲦莨薪즬\ud7aeힰ", a_);
			openFileDialog.ValidateNames = true;
			openFileDialog.CheckPathExists = true;
			openFileDialog.CheckFileExists = true;
			bool flag = openFileDialog.ShowDialog() == DialogResult.OK;
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (flag)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
				{
					string fileName = openFileDialog.FileName;
					mOutK.readGcodePara();
					mOutK.TextComponentSet();
					ᜀ(fileName, 0);
					num = 2;
					continue;
				}
				case 2:
					return;
				}
				break;
			}
		}
	}

	private void ᝇ(object A_0, EventArgs A_1)
	{
		DocumentForm documentForm = ActiveMdiChild as DocumentForm;
		documentForm.presenter.ᜨ();
	}

	private void ᝆ(object A_0, EventArgs A_1)
	{
		DocumentForm documentForm = ActiveMdiChild as DocumentForm;
		documentForm.presenter._1732();
	}

	private void ᝅ(object A_0, EventArgs A_1)
	{
		DocumentForm documentForm = ActiveMdiChild as DocumentForm;
		documentForm.presenter._1717(mMachineP.DBOffset, 0, mMachineP.DBWKNS);
		if (1 == 0)
		{
		}
	}

	private void ᝄ(object A_0, EventArgs A_1)
	{
		DocumentForm documentForm = ActiveMdiChild as DocumentForm;
		documentForm.presenter.ᜪ();
	}

	private bool ᜁ()
	{
		return GetActiveWindow() == Handle;
	}

	private void ᝃ(object A_0, EventArgs A_1)
	{
	}

	private void ᝂ(object A_0, EventArgs A_1)
	{
		if (true)
		{
		}
		DocumentForm documentForm = ActiveMdiChild as DocumentForm;
		documentForm.presenter._1718(1.2, 1.2);
	}

	private void ᝁ(object A_0, EventArgs A_1)
	{
		if (true)
		{
		}
		DocumentForm documentForm = ActiveMdiChild as DocumentForm;
		documentForm.presenter.ᜬ();
		documentForm.presenter._1718(2);
	}

	private void ᝀ(object A_0, EventArgs A_1)
	{
		if (true)
		{
		}
		DocumentForm documentForm = ActiveMdiChild as DocumentForm;
		documentForm.presenter.ᜬ();
		documentForm.presenter._1718(1);
	}

	private void _173F(object A_0, EventArgs A_1)
	{
		switch (0)
		{
		}
		bool flag2 = default;
		while (true)
		{
			bool flag = string.IsNullOrEmpty(this.m__1716.Text);
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (flag)
					{
						num = 6;
						continue;
					}
					flag2 = string.IsNullOrEmpty(this.m__1715.Text);
					num = 5;
					continue;
				case 1:
					num = 2;
					continue;
				case 2:
					return;
				case 5:
				{
					if (flag2)
					{
						if (true)
						{
						}
						num = 1;
						continue;
					}
					int num2 = Convert.ToInt32(this.m__1716.Text);
					int num3 = Convert.ToInt32(this.m__1715.Text);
					DocumentForm documentForm = ActiveMdiChild as DocumentForm;
					documentForm.presenter._1717(num2, num3);
					mMachineP.MachineSizeX = num2;
					mMachineP.MachineSizeY = num3;
					SavePara(mMachineP);
					num = 3;
					continue;
				}
				case 6:
					num = 4;
					continue;
				case 4:
					return;
				case 3:
					return;
				}
				break;
			}
		}
	}

	public void SavePara(MachinePara mMP)
	{
		int a_ = 9;
		if (true)
		{
		}
		string strFileName = Application.StartupPath + Selections.b("㝪㵬\u0e6eͰቲㅴᙶ൸\u1a7a卼᭾\ue080\uf782", a_);
		SerialWorkData.SerializecalibWorkData(strFileName, mMP);
		string iniPath = Application.StartupPath + Selections.b("㝪㹬੮Ͱ\u1a72ᑴ᭶坸ቺ፼ᙾ", a_);
		IniFile iniFile = null;
		iniFile = new IniFile(iniPath);
		iniFile.writeIni(Selections.b("♪౬౮ᥰ\u1a72᭴ቶ⥸", a_), Selections.b("♪౬౮ᥰ\u1a72᭴ቶ⩸ቺݼ\u1a7e\ud980", a_), mMP.MachineSizeX.ToString());
		iniFile.writeIni(Selections.b("♪౬౮ᥰ\u1a72᭴ቶ⥸", a_), Selections.b("♪౬౮ᥰ\u1a72᭴ቶ⩸ቺݼ\u1a7e\ud880", a_), mMP.MachineSizeY.ToString());
		iniFile.writeIni(Selections.b("♪౬౮ᥰ\u1a72᭴ቶ⥸", a_), Selections.b("፪⽬╮㭰㽲", a_), mMP.xBJJL.ToString());
		iniFile.writeIni(Selections.b("♪౬౮ᥰ\u1a72᭴ቶ⥸", a_), Selections.b("ቪ⽬╮㭰㽲", a_), mMP.yBJJL.ToString());
		iniFile.writeIni(Selections.b("♪౬౮ᥰ\u1a72᭴ቶ⥸", a_), Selections.b("፪㥬㝮㭰㥲", a_), mMP.xTXJJ.ToString());
		iniFile.writeIni(Selections.b("♪౬౮ᥰ\u1a72᭴ቶ⥸", a_), Selections.b("ቪ㥬㝮㭰㥲", a_), mMP.yTXJJ.ToString());
		iniFile.writeIni(Selections.b("♪౬౮ᥰ\u1a72᭴ቶ⥸", a_), Selections.b("ཪᑬ⭮ᡰŲ", a_), mMP.dyDir.ToString());
		iniFile.writeIni(Selections.b("♪౬౮ᥰ\u1a72᭴ቶ⥸", a_), Selections.b("㽪\u2e6c\u2d6e㭰", a_), mMP.TCBJ.ToString());
		iniFile.writeIni(Selections.b("♪౬౮ᥰ\u1a72᭴ቶ⥸", a_), Selections.b("㽪\u2e6c\u2d6e㭰㝲ᱴѶ", a_), mMP.TCBJDis.ToString());
		iniFile.writeIni(Selections.b("♪౬౮ᥰ\u1a72᭴ቶ⥸", a_), Selections.b("㽪\u2e6c\u2d6e㭰㝲ᱴѶ䭸", a_), mMP.TCBJDis2.ToString());
		iniFile.writeIni(Selections.b("♪౬౮ᥰ\u1a72᭴ቶ⥸", a_), Selections.b("㽪\u2e6c╮㕰", a_), mMP.TCJD.ToString());
		iniFile.writeIni(Selections.b("♪౬౮ᥰ\u1a72᭴ቶ⥸", a_), Selections.b("❪❬Ɱ⡰㵲", a_), mMP.LJCYN.ToString());
		iniFile.writeIni(Selections.b("♪౬౮ᥰ\u1a72᭴ቶ⥸", a_), Selections.b("♪⽬Ɱ⡰㵲", a_), mMP.MBCYN.ToString());
		iniFile.writeIni(Selections.b("♪౬౮ᥰ\u1a72᭴ቶ⥸", a_), Selections.b("㽪\u2e6c\u2d6e㭰㹲㝴", a_), mMP.TCBJMB.ToString());
		iniFile.writeIni(Selections.b("♪౬౮ᥰ\u1a72᭴ቶ⥸", a_), Selections.b("㽪\u2e6c\u2d6e㭰㝲ᱴѶ㑸㥺", a_), mMP.TCBJDisMB.ToString());
		iniFile.writeIni(Selections.b("♪౬౮ᥰ\u1a72᭴ቶ⥸", a_), Selections.b("㽪\u2e6c\u2d6e㭰㝲ᱴѶ䭸㙺㽼", a_), mMP.TCBJDis2MB.ToString());
		iniFile.writeIni(Selections.b("♪౬౮ᥰ\u1a72᭴ቶ⥸", a_), Selections.b("㽪\u2e6c╮㕰㹲㝴", a_), mMP.TCJDMB.ToString());
		iniFile.writeIni(Selections.b("♪౬౮ᥰ\u1a72᭴ቶ⥸", a_), Selections.b("❪❬Ɱ⡰㵲㡴㕶", a_), mMP.LJCYNMB.ToString());
		iniFile.writeIni(Selections.b("♪౬౮ᥰ\u1a72᭴ቶ⥸", a_), Selections.b("♪⽬Ɱ⡰㵲㡴㕶", a_), mMP.MBCYNMB.ToString());
		iniFile.writeIni(Selections.b("♪౬౮ᥰ\u1a72᭴ቶ⥸", a_), Selections.b("㽪\u2e6c\u2d6e㭰㝲㝴", a_), mMP.TCBJDB.ToString());
		iniFile.writeIni(Selections.b("♪౬౮ᥰ\u1a72᭴ቶ⥸", a_), Selections.b("㽪\u2e6c\u2d6e㭰㝲ᱴѶ㵸㥺", a_), mMP.TCBJDisDB.ToString());
		iniFile.writeIni(Selections.b("♪౬౮ᥰ\u1a72᭴ቶ⥸", a_), Selections.b("㽪\u2e6c\u2d6e㭰㝲ᱴѶ䭸㽺㽼", a_), mMP.TCBJDis2DB.ToString());
		iniFile.writeIni(Selections.b("♪౬౮ᥰ\u1a72᭴ቶ⥸", a_), Selections.b("㽪\u2e6c╮㕰㝲㝴", a_), mMP.TCJDDB.ToString());
		iniFile.writeIni(Selections.b("♪౬౮ᥰ\u1a72᭴ቶ⥸", a_), Selections.b("❪❬Ɱ⡰㵲ㅴ㕶", a_), mMP.LJCYNDB.ToString());
		iniFile.writeIni(Selections.b("♪౬౮ᥰ\u1a72᭴ቶ⥸", a_), Selections.b("♪⽬Ɱ⡰㵲ㅴ㕶", a_), mMP.MBCYNDB.ToString());
		iniFile.writeIni(Selections.b("♪౬౮ᥰ\u1a72᭴ቶ⥸", a_), Selections.b("≪\u036c८ᡰὲᥴ⍶x\u0b7a\u187c", a_), mMP.InfillType.ToString());
		iniFile.writeIni(Selections.b("♪౬౮ᥰ\u1a72᭴ቶ⥸", a_), Selections.b("♪⽬Ɱᥰᱲ\u1a74Ѷᱸ", a_), mMP.MBChoose.ToString());
		iniFile.writeIni(Selections.b("♪౬౮ᥰ\u1a72᭴ቶ⥸", a_), Selections.b("♪⽬㡮㩰㵲♴", a_), mMP.MBWKNS.ToString());
		iniFile.writeIni(Selections.b("♪౬౮ᥰ\u1a72᭴ቶ⥸", a_), Selections.b("♪⽬\u206eᝰᕲٴቶ൸", a_), mMP.MBOffset.ToString());
		iniFile.writeIni(Selections.b("♪౬౮ᥰ\u1a72᭴ቶ⥸", a_), Selections.b("⽪⽬Ɱᥰᱲ\u1a74Ѷᱸ", a_), mMP.DBChoose.ToString());
		iniFile.writeIni(Selections.b("♪౬౮ᥰ\u1a72᭴ቶ⥸", a_), Selections.b("⽪⽬㡮㩰㵲♴", a_), mMP.DBWKNS.ToString());
		iniFile.writeIni(Selections.b("♪౬౮ᥰ\u1a72᭴ቶ⥸", a_), Selections.b("⽪⽬\u206eᝰᕲٴቶ൸", a_), mMP.DBOffset.ToString());
		iniFile.writeIni(Selections.b("♪౬౮ᥰ\u1a72᭴ቶ⥸", a_), Selections.b("٪Ⅼ\u0e6eὰᑲtᙶṸṺ", a_), mMP.mLanguage.ToString());
		iniFile.existINIFile();
	}

	private void _173E(object A_0, EventArgs A_1)
	{
		if (true)
		{
		}
		DocumentForm documentForm = ActiveMdiChild as DocumentForm;
		documentForm.presenter._1717(10.0, 0, 0);
	}

	private void _173D(object A_0, EventArgs A_1)
	{
		if (true)
		{
		}
		DocumentForm documentForm = ActiveMdiChild as DocumentForm;
		documentForm.presenter._1717(3.0, 9, 0);
	}

	private void _173C(object A_0, EventArgs A_1)
	{
		DocumentForm documentForm = ActiveMdiChild as DocumentForm;
		documentForm.presenter.ᜥ();
	}

	private void _173B(object A_0, EventArgs A_1)
	{
		DocumentForm documentForm = ActiveMdiChild as DocumentForm;
		documentForm.presenter.ᜨ();
	}

	private void _173A(object A_0, EventArgs A_1)
	{
		DocumentForm documentForm = ActiveMdiChild as DocumentForm;
		documentForm.presenter.ᜨ();
	}

	private void _1739(object A_0, EventArgs A_1)
	{
		DocumentForm documentForm = ActiveMdiChild as DocumentForm;
		documentForm.presenter.ᜨ();
	}

	private void _1738(object A_0, EventArgs A_1)
	{
		DocumentForm documentForm = ActiveMdiChild as DocumentForm;
		documentForm.presenter._1732();
	}

	private void _1737(object A_0, EventArgs A_1)
	{
		DocumentForm documentForm = ActiveMdiChild as DocumentForm;
		documentForm.presenter._1732();
	}

	private void _1736(object A_0, EventArgs A_1)
	{
		DocumentForm documentForm = ActiveMdiChild as DocumentForm;
		documentForm.presenter._1732();
	}

	private void _1735(object A_0, EventArgs A_1)
	{
	}

	private void _1734(object A_0, EventArgs A_1)
	{
	}

	private void _1733(object A_0, EventArgs A_1)
	{
	}

	private void _1732(object A_0, EventArgs A_1)
	{
	}

	private void ᜱ(object A_0, EventArgs A_1)
	{
	}

	private void ᜰ(object A_0, EventArgs A_1)
	{
	}

	private void ᜯ(object A_0, EventArgs A_1)
	{
	}

	private void ᜮ(object A_0, EventArgs A_1)
	{
		DocumentForm documentForm = ActiveMdiChild as DocumentForm;
		documentForm.presenter.ᜦ();
	}

	private void ᜭ(object A_0, EventArgs A_1)
	{
		int a_ = 4;
		Process.Start(Selections.b("礒㠀擶鄶❭㹯ㅱ婳፵wό", a_));
	}

	private void ᜬ(object A_0, EventArgs A_1)
	{
		if (true)
		{
		}
		DocumentForm documentForm = ActiveMdiChild as DocumentForm;
		documentForm.presenter._1719(1);
	}

	private void ᜫ(object A_0, EventArgs A_1)
	{
		if (true)
		{
		}
		DocumentForm documentForm = ActiveMdiChild as DocumentForm;
		documentForm.presenter.ᜬ();
		documentForm.presenter._1719(1);
	}

	private void ᜪ(object A_0, EventArgs A_1)
	{
		threeView();
	}

	private void ᜩ(object A_0, EventArgs A_1)
	{
	}

	private void ᜨ(object A_0, EventArgs A_1)
	{
		if (true)
		{
		}
		while (true)
		{
			DocumentForm documentForm = ActiveMdiChild as DocumentForm;
			PLPara pLPara = new PLPara(mMachineP.mLanguage);
			pLPara.SetPara(mMachineP.xBJJL, mMachineP.yBJJL, mMachineP.xTXJJ, mMachineP.yTXJJ, mMachineP.dyDir);
			bool flag = pLPara.ShowDialog() == DialogResult.OK;
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (flag)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					mMachineP.xBJJL = pLPara.xbjdist;
					mMachineP.yBJJL = pLPara.ybjdist;
					mMachineP.xTXJJ = pLPara.xdirpos;
					mMachineP.yTXJJ = pLPara.ydirpos;
					mMachineP.dyDir = pLPara.nIndexDY;
					SavePara(mMachineP);
					documentForm.presenter._1717(pLPara.xbjdist, pLPara.ybjdist, pLPara.xdirpos, pLPara.ydirpos, mMachineP.dyDir);
					num = 0;
					continue;
				case 0:
					return;
				}
				break;
			}
		}
	}

	private void ᜧ(object A_0, EventArgs A_1)
	{
		switch (0)
		{
		}
		bool flag3 = default;
		bool flag6 = default;
		bool flag7 = default;
		bool flag4 = default;
		bool flag2 = default;
		bool flag5 = default;
		while (true)
		{
			DocumentForm documentForm = ActiveMdiChild as DocumentForm;
			documentForm.presenter.ᜬ();
			inFill inFill2 = new inFill(mMachineP.mLanguage);
			inFill2.SetValueTOF(mMachineP.TCBJ, mMachineP.TCBJDis, mMachineP.TCJD, mMachineP.TCBJDis2, mMachineP.LJCYN, mMachineP.MBCYN, 0);
			inFill2.SetValueTOF(mMachineP.TCBJMB, mMachineP.TCBJDisMB, mMachineP.TCJDMB, mMachineP.TCBJDis2MB, mMachineP.LJCYNMB, mMachineP.MBCYNMB, 1);
			inFill2.SetValueTOF(mMachineP.TCBJDB, mMachineP.TCBJDisDB, mMachineP.TCJDDB, mMachineP.TCBJDis2DB, mMachineP.LJCYNDB, mMachineP.MBCYNDB, 2);
			bool flag = mMachineP.InfillType == 0;
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (flag)
					{
						num = 15;
						continue;
					}
					flag3 = mMachineP.InfillType == 1;
					num = 18;
					continue;
				case 19:
					mMachineP.TCBJMB = inFill2.infillBJ;
					mMachineP.TCBJDisMB = inFill2.infillJJ;
					mMachineP.TCBJDis2MB = inFill2.infillJJ2;
					mMachineP.TCJDMB = inFill2.infillJD;
					mMachineP.LJCYNMB = inFill2.LJNCY;
					mMachineP.MBCYNMB = inFill2.MBNCY;
					num = 20;
					continue;
				case 3:
					flag6 = inFill2.ninfillT == 0;
					num = 7;
					continue;
				case 7:
					if (flag6)
					{
						num = 0;
						continue;
					}
					flag7 = inFill2.ninfillT == 1;
					num = 13;
					continue;
				case 2:
					inFill2.SetPara(mMachineP.TCBJMB, mMachineP.TCBJDisMB, mMachineP.TCJDMB, mMachineP.TCBJDis2MB, mMachineP.LJCYNMB, mMachineP.MBCYNMB, mMachineP.InfillType);
					num = 14;
					continue;
				case 9:
					mMachineP.TCBJDB = inFill2.infillBJ;
					mMachineP.TCBJDisDB = inFill2.infillJJ;
					mMachineP.TCBJDis2DB = inFill2.infillJJ2;
					mMachineP.TCJDDB = inFill2.infillJD;
					mMachineP.LJCYNDB = inFill2.LJNCY;
					mMachineP.MBCYNDB = inFill2.MBNCY;
					if (true)
					{
					}
					num = 11;
					continue;
				case 18:
					if (flag3)
					{
						num = 2;
						continue;
					}
					flag4 = mMachineP.InfillType == 2;
					num = 16;
					continue;
				case 13:
					if (flag7)
					{
						num = 19;
						continue;
					}
					flag2 = inFill2.ninfillT == 2;
					num = 12;
					continue;
				case 10:
				case 11:
				case 20:
					mMachineP.InfillType = inFill2.ninfillT;
					SavePara(mMachineP);
					documentForm.presenter._1717(inFill2.infillJJ, inFill2.infillBJ, inFill2.infillJD, 0, mMachineP.LJCYN, mMachineP.MBCYN);
					documentForm.presenter._1717(inFill2.infillJJ2, inFill2.infillBJ, inFill2.infillJD, 1, mMachineP.LJCYN, mMachineP.MBCYN);
					num = 5;
					continue;
				case 5:
					return;
				case 1:
				case 6:
				case 14:
					flag5 = inFill2.ShowDialog() == DialogResult.OK;
					num = 17;
					continue;
				case 17:
					if (flag5)
					{
						num = 3;
						continue;
					}
					return;
				case 16:
					if (flag4)
					{
						num = 8;
						continue;
					}
					goto case 1;
				case 12:
					if (flag2)
					{
						num = 9;
						continue;
					}
					goto case 10;
				case 0:
					mMachineP.TCBJ = inFill2.infillBJ;
					mMachineP.TCBJDis = inFill2.infillJJ;
					mMachineP.TCBJDis2 = inFill2.infillJJ2;
					mMachineP.TCJD = inFill2.infillJD;
					mMachineP.LJCYN = inFill2.LJNCY;
					mMachineP.MBCYN = inFill2.MBNCY;
					num = 10;
					continue;
				case 15:
					inFill2.SetPara(mMachineP.TCBJ, mMachineP.TCBJDis, mMachineP.TCJD, mMachineP.TCBJDis2, mMachineP.LJCYN, mMachineP.MBCYN, mMachineP.InfillType);
					num = 1;
					continue;
				case 8:
					inFill2.SetPara(mMachineP.TCBJDB, mMachineP.TCBJDisDB, mMachineP.TCJDDB, mMachineP.TCBJDis2DB, mMachineP.LJCYNDB, mMachineP.MBCYNDB, mMachineP.InfillType);
					num = 6;
					continue;
				}
				break;
			}
		}
	}

	private void ᜦ(object A_0, EventArgs A_1)
	{
	}

	private void ᜥ(object A_0, EventArgs A_1)
	{
	}

	private void ᜤ(object A_0, EventArgs A_1)
	{
	}

	public void SetControlDK(string mval)
	{
		this.m_ᜈ.Text = mval;
	}

	public void SetControl(string mval)
	{
		this.m_ᜊ.Text = mval;
	}

	public void SetControl2(string mval)
	{
		this.m_ᜮ.Text = mval;
	}

	public void SetControl3(string mval)
	{
		this.m_ᜯ.Text = mval;
	}

	public void SetMBControl(string mval)
	{
		this.m_ᜫ.Text = mval;
	}

	private void ᜣ(object A_0, EventArgs A_1)
	{
		if (true)
		{
		}
		bool A_2 = false;
		DocumentForm documentForm = ActiveMdiChild as DocumentForm;
		documentForm.presenter._171B(SetControl);
		documentForm.presenter._171A(ref A_2);
	}

	private void ᜢ(object A_0, EventArgs A_1)
	{
		int a_ = 6;
		bool flag2 = default;
		bool flag = default;
		while (true)
		{
			bool visible = this.m_ᜃ.Visible;
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (true)
					{
					}
					if (visible)
					{
						num = 9;
						continue;
					}
					this.m_ᜃ.Visible = true;
					flag2 = mMachineP.mLanguage == 0;
					num = 4;
					continue;
				case 11:
					this.m_ᜏ.Text = Selections.b("ﯨ逸ﳽꇨ", a_);
					num = 5;
					continue;
				case 4:
					if (flag2)
					{
						num = 11;
						continue;
					}
					this.m_ᜏ.Text = Selections.b("ݧὩᡫṭկٱ味ṵᅷṹ", a_);
					num = 10;
					continue;
				case 0:
					this.m_ᜏ.Text = Selections.b("ﯨ逸㼉渲", a_);
					num = 7;
					continue;
				case 5:
				case 10:
					num = 2;
					continue;
				case 2:
					return;
				case 9:
					this.m_ᜃ.Visible = false;
					flag = mMachineP.mLanguage == 0;
					num = 8;
					continue;
				case 8:
					if (flag)
					{
						num = 0;
						continue;
					}
					this.m_ᜏ.Text = Selections.b("ݧὩᡫṭկٱ味\u1975ࡷόቻ", a_);
					num = 6;
					continue;
				case 6:
				case 7:
					num = 3;
					continue;
				case 3:
					return;
				}
				break;
			}
		}
	}

	private void ᜡ(object A_0, EventArgs A_1)
	{
		int a_ = 5;
		bool flag2 = default;
		bool flag = default;
		while (true)
		{
			bool visible = this.m_ᜃ.Visible;
			int num = 9;
			while (true)
			{
				switch (num)
				{
				case 9:
					if (visible)
					{
						num = 4;
						continue;
					}
					this.m_ᜃ.Visible = true;
					flag2 = mMachineP.mLanguage == 0;
					num = 1;
					continue;
				case 8:
					this.m_ᜏ.Text = Selections.b("\uf4e9錹ﯼꋩ", a_);
					num = 6;
					continue;
				case 1:
					if (flag2)
					{
						num = 8;
						continue;
					}
					this.m_ᜏ.Text = Selections.b("ࡦᱨὪᵬ\u1a6eհ卲ᵴṶᵸ", a_);
					num = 3;
					continue;
				case 10:
					this.m_ᜏ.Text = Selections.b("\uf4e9錹㠈洳", a_);
					num = 11;
					continue;
				case 3:
				case 6:
					if (true)
					{
					}
					num = 5;
					continue;
				case 5:
					return;
				case 4:
					this.m_ᜃ.Visible = false;
					flag = mMachineP.mLanguage == 0;
					num = 0;
					continue;
				case 0:
					if (flag)
					{
						num = 10;
						continue;
					}
					this.m_ᜏ.Text = Selections.b("ࡦᱨὪᵬ\u1a6eհ卲\u1a74ݶᱸᕺ", a_);
					num = 2;
					continue;
				case 2:
				case 11:
					num = 7;
					continue;
				case 7:
					return;
				}
				break;
			}
		}
	}

	private void ᜠ(object A_0, EventArgs A_1)
	{
		int a_ = 6;
		bool flag2 = default;
		bool flag = default;
		while (true)
		{
			bool visible = this.m_ᜃ.Visible;
			int num = 6;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (visible)
					{
						num = 11;
						continue;
					}
					this.m_ᜃ.Visible = true;
					flag2 = mMachineP.mLanguage == 0;
					num = 2;
					continue;
				case 3:
					this.m_ᜏ.Text = Selections.b("ﯨ逸ﳽꇨ", a_);
					num = 5;
					continue;
				case 2:
					if (flag2)
					{
						num = 3;
						continue;
					}
					this.m_ᜏ.Text = Selections.b("ݧὩᡫṭկٱ味ṵᅷṹ", a_);
					num = 1;
					continue;
				case 8:
					this.m_ᜏ.Text = Selections.b("ﯨ逸㼉渲", a_);
					num = 9;
					continue;
				case 1:
				case 5:
					num = 10;
					continue;
				case 10:
					if (1 == 0)
					{
					}
					return;
				case 11:
					this.m_ᜃ.Visible = false;
					flag = mMachineP.mLanguage == 0;
					num = 7;
					continue;
				case 7:
					if (flag)
					{
						num = 8;
						continue;
					}
					this.m_ᜏ.Text = Selections.b("ݧὩᡫṭկٱ味\u1975ࡷόቻ", a_);
					num = 4;
					continue;
				case 4:
				case 9:
					num = 0;
					continue;
				case 0:
					return;
				}
				break;
			}
		}
	}

	private void ᜟ(object A_0, EventArgs A_1)
	{
		int a_ = 19;
		bool flag2 = default;
		bool flag = default;
		while (true)
		{
			bool visible = this.m_ᜃ.Visible;
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (visible)
					{
						num = 7;
						continue;
					}
					this.m_ᜃ.Visible = true;
					flag2 = mMachineP.mLanguage == 0;
					num = 3;
					continue;
				case 5:
					this.m_ᜏ.Text = Selections.b("\ue6fb货\ue9ee듿", a_);
					num = 1;
					continue;
				case 3:
					if (flag2)
					{
						num = 5;
						continue;
					}
					this.m_ᜏ.Text = Selections.b("\u1a74ɶ൸\u0b7aࡼ\u0b7eꆀ\ueb82\uec84\ue386", a_);
					num = 10;
					continue;
				case 9:
					this.m_ᜏ.Text = Selections.b("\ue6fb货⨚笥", a_);
					num = 11;
					continue;
				case 1:
				case 10:
					num = 6;
					continue;
				case 6:
					return;
				case 7:
					if (true)
					{
					}
					this.m_ᜃ.Visible = false;
					flag = mMachineP.mLanguage == 0;
					num = 2;
					continue;
				case 2:
					if (flag)
					{
						num = 9;
						continue;
					}
					this.m_ᜏ.Text = Selections.b("\u1a74ɶ൸\u0b7aࡼ\u0b7eꆀ\uec82\uf584\ue286\ue788", a_);
					num = 0;
					continue;
				case 0:
				case 11:
					num = 8;
					continue;
				case 8:
					return;
				}
				break;
			}
		}
	}

	private void _171E(object A_0, EventArgs A_1)
	{
		DocumentForm documentForm = ActiveMdiChild as DocumentForm;
		documentForm.presenter.ᜩ();
	}

	private void _171D(object A_0, EventArgs A_1)
	{
		if (true)
		{
		}
		DocumentForm documentForm = ActiveMdiChild as DocumentForm;
		ᝌ cmd = new ᝌ();
		documentForm.presenter.ᜬ();
		documentForm.presenter.OnCommand(cmd);
	}

	private void _171C(object A_0, EventArgs A_1)
	{
		if (true)
		{
		}
		DocumentForm documentForm = ActiveMdiChild as DocumentForm;
		_1756 cmd = new _1756();
		documentForm.presenter.ᜬ();
		documentForm.presenter.OnCommand(cmd);
	}

	private void _171B(object A_0, EventArgs A_1)
	{
		if (true)
		{
		}
		DocumentForm documentForm = ActiveMdiChild as DocumentForm;
		ᜇ cmd = new ᜇ();
		documentForm.presenter.ᜬ();
		documentForm.presenter.OnCommand(cmd);
	}

	private void _171A(object A_0, EventArgs A_1)
	{
		if (true)
		{
		}
		DocumentForm documentForm = ActiveMdiChild as DocumentForm;
		_1715 cmd = new _1715();
		documentForm.presenter.ᜬ();
		documentForm.presenter.OnCommand(cmd);
	}

	private void _1719(object A_0, EventArgs A_1)
	{
		OnFileSaveF();
	}

	private void _1718(object A_0, EventArgs A_1)
	{
		int a_ = 5;
		while (true)
		{
			OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.Filter = Selections.b("⍦ࡨὪ౬\ue80b蜾孲彴奶ᵸ\u1a7aॼṾ몀\ua982ꮄ\ue386\uf188\ued8aꒌ\uf38e뮐붒\uf194\uf696\ued98漢ꚜ떞辠잢\udda4솦", a_);
			openFileDialog.ValidateNames = true;
			openFileDialog.CheckPathExists = true;
			openFileDialog.CheckFileExists = true;
			bool flag = openFileDialog.ShowDialog() == DialogResult.OK;
			if (true)
			{
			}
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
				{
					string fileName = openFileDialog.FileName;
					mOutK.readGcodePara();
					mOutK.TextComponentSet();
					ᜀ(fileName, 1);
					num = 2;
					continue;
				}
				case 2:
					return;
				}
				break;
			}
		}
	}

	public void SetControlLanguage(int nLanguage)
	{
		int a_ = 3;
		switch (0)
		{
		}
		try
		{
			bool flag3 = default;
			bool flag2 = default;
			StreamReader streamReader = default;
			bool flag9 = default;
			bool flag6 = default;
			string[] array2 = default;
			bool flag7 = default;
			int num2 = default;
			Control[] array = default;
			bool flag8 = default;
			string text = default;
			Control[] array3 = default;
			bool flag5 = default;
			bool flag4 = default;
			while (true)
			{
				IL_005b:
				string path = "";
				bool flag = nLanguage == 0;
				int num = 8;
				while (true)
				{
					switch (num)
					{
					case 8:
						if (flag)
						{
							num = 4;
							continue;
						}
						flag3 = nLanguage == 1;
						num = 10;
						continue;
					case 2:
						path = Application.StartupPath + Selections.b("㥤⭦ࡨժ੬\u1a6eၰᑲ\u1074Ѷ╸㹺፼\u187e\ued80\uea82\uf684\uef86얈ꖊ歷\uf78e\ue590", a_);
						num = 0;
						continue;
					case 10:
						if (flag3)
						{
							num = 2;
							continue;
						}
						flag2 = nLanguage == 2;
						num = 12;
						continue;
					case 13:
					{
						List<string> list = new List<string>();
						List<string> list2 = new List<string>();
						streamReader = new StreamReader(path);
						num = 11;
						continue;
					}
					case 6:
						path = Application.StartupPath + Selections.b("㥤⭦ࡨժ੬\u1a6eၰᑲ\u1074Ѷ╸≺㍼♾춀궂\uf184ﾆﶈ", a_);
						num = 9;
						continue;
					case 4:
						path = Application.StartupPath + Selections.b("㥤⭦ࡨժ੬\u1a6eၰᑲ\u1074Ѷ╸㡺ᕼᙾ\uef80\ue682즄ꦆﶈ\uf38a歷", a_);
						num = 3;
						continue;
					case 11:
						try
						{
							while (true)
							{
								IL_01b2:
								num = 9;
								while (true)
								{
									switch (num)
									{
									case 12:
										if (flag9)
										{
											num = 7;
											continue;
										}
										flag6 = array2[0] == Selections.b("㙤ቦᥨ\u0e6aὬ㭮ၰᅲ㱴Ͷᱸᙺ", a_);
										num = 6;
										continue;
									case 10:
									case 14:
										flag7 = num2 < array.Length;
										num = 3;
										continue;
									case 3:
										if (flag7)
										{
											array[num2].Text = array2[2];
											num2++;
											num = 10;
										}
										else
										{
											num = 8;
										}
										continue;
									case 8:
										num = 15;
										continue;
									case 2:
									case 9:
										flag8 = (text = streamReader.ReadLine()) != null;
										num = 16;
										continue;
									case 16:
										if (flag8)
										{
											array2 = text.Split('=');
											flag9 = array2[0] == Selections.b("♤ࡦݨὪὬnᵰr", a_);
											num = 12;
										}
										else
										{
											num = 11;
										}
										continue;
									case 13:
										num = 5;
										continue;
									case 6:
										if (flag6)
										{
											num = 17;
											continue;
										}
										goto case 5;
									case 17:
										array3 = Controls.Find(array2[1], searchAllChildren: true);
										flag5 = array3.Length != 0;
										num = 1;
										continue;
									case 1:
										if (flag5)
										{
											num = 4;
											continue;
										}
										goto case 13;
									case 4:
										array3[0].Text = array2[1];
										num = 13;
										continue;
									case 7:
										array = Controls.Find(array2[1], searchAllChildren: true);
										num2 = 0;
										num = 14;
										continue;
									case 5:
									case 15:
										num = 2;
										continue;
									case 11:
										num = 0;
										continue;
									case 0:
										goto end_IL_0163;
									}
									goto IL_01b2;
									continue;
									end_IL_0163:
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
									if (streamReader != null)
									{
										num = 0;
										continue;
									}
									break;
								case 0:
									((IDisposable)streamReader).Dispose();
									num = 1;
									continue;
								case 1:
									break;
								}
								break;
							}
						}
						num = 7;
						continue;
					case 0:
					case 3:
					case 9:
						flag4 = File.Exists(path);
						num = 5;
						continue;
					case 5:
						if (flag4)
						{
							num = 13;
							continue;
						}
						goto case 7;
					case 12:
						if (flag2)
						{
							num = 6;
							continue;
						}
						goto case 0;
					case 7:
						num = 1;
						continue;
					case 1:
						goto end_IL_001c;
					}
					goto IL_005b;
					continue;
					end_IL_001c:
					break;
				}
				break;
			}
		}
		catch
		{
		}
		if (1 == 0)
		{
		}
	}

	private void _1717(object A_0, EventArgs A_1)
	{
		int a_ = 11;
		bool flag2 = default;
		while (true)
		{
			Language language = new Language();
			language.SetLanguageControl(mMachineP.mLanguage);
			bool flag = language.ShowDialog() == DialogResult.OK;
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (flag)
					{
						num = 5;
						continue;
					}
					return;
				case 6:
					if (true)
					{
					}
					this.m_ᜩ.TabPages[0].Text = Selections.b("\uea09餠", a_);
					this.m_ᜩ.TabPages[1].Text = Selections.b("／砼", a_);
					this.m_ᜩ.TabPages[2].Text = Selections.b("\uea09㠵", a_);
					this.m_ᜩ.TabPages[3].Text = Selections.b("딒鄸朏\ue2fd", a_);
					this.m_ᜃ.Text = Selections.b("ﻣ锿", a_);
					mOutK.setEnglishText();
					num = 3;
					continue;
				case 5:
					mMachineP.mLanguage = language.mLanguage;
					SavePara(mMachineP);
					SetControlLanguage(mMachineP.mLanguage);
					flag2 = mMachineP.mLanguage == 0;
					num = 1;
					continue;
				case 1:
					if (!flag2)
					{
						this.m_ᜩ.TabPages[0].Text = Selections.b("⭬ٮᵰᙲ", a_);
						this.m_ᜩ.TabPages[1].Text = Selections.b("౬ᵮͰቲ᭴ၶᱸ", a_);
						this.m_ᜩ.TabPages[2].Text = Selections.b("\u0e6cݮၰŲᑴᑶ൸Ṻ\u0f7c౾", a_);
						this.m_ᜩ.TabPages[3].Text = Selections.b("⥬ᵮၰѲᱴ\u1976Ṹ孺㡼᭾\ue880\uf782\uec84\ue986\uee88", a_);
						this.m_ᜃ.Text = Selections.b("ɬ\u1a6eհͲtͶ", a_);
						mOutK.setEnglishText(1);
						num = 0;
					}
					else
					{
						num = 6;
					}
					continue;
				case 0:
				case 3:
					num = 4;
					continue;
				case 4:
					return;
				}
				break;
			}
		}
	}

	private void _1716(object A_0, EventArgs A_1)
	{
		if (true)
		{
		}
		bool A_2 = false;
		DocumentForm documentForm = ActiveMdiChild as DocumentForm;
		documentForm.presenter._1717((_1757.ᜀ)SetControlDK);
		documentForm.presenter._1719(ref A_2);
	}

	private void _1715(object A_0, EventArgs A_1)
	{
		if (true)
		{
		}
		FileSaveDxf();
		mOutK.TextComponentGet();
		mOutK.getCurLayerNum();
		mOutK.writeGcodePara();
	}

	private void _1714(object A_0, EventArgs A_1)
	{
		double num = 0.0;
		DocumentForm documentForm = ActiveMdiChild as DocumentForm;
		documentForm.presenter._1717(mMachineP.MBOffset, 1, mMachineP.MBWKNS);
		if (1 == 0)
		{
		}
	}

	private void _1713(object A_0, EventArgs A_1)
	{
		while (true)
		{
			AutoGenDB autoGenDB = new AutoGenDB(mMachineP.mLanguage);
			autoGenDB.SetPara(mMachineP.DBChoose, mMachineP.DBWKNS, mMachineP.MBChoose, mMachineP.MBWKNS, mMachineP.MBOffset, mMachineP.DBOffset);
			bool flag = autoGenDB.ShowDialog() == DialogResult.OK;
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (true)
					{
					}
					if (flag)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					mMachineP.MBOffset = autoGenDB.MBmoffset;
					mMachineP.DBOffset = autoGenDB.DBmoffset;
					mMachineP.MBChoose = autoGenDB.MBChoose;
					mMachineP.DBChoose = autoGenDB.DBChoose;
					mMachineP.MBWKNS = autoGenDB.MBWKNS;
					mMachineP.DBWKNS = autoGenDB.DBWKNS;
					SavePara(mMachineP);
					num = 1;
					continue;
				case 1:
					return;
				}
				break;
			}
		}
	}

	private void _1712(object A_0, EventArgs A_1)
	{
	}

	private void ᜑ(object A_0, EventArgs A_1)
	{
		if (true)
		{
		}
		DocumentForm documentForm = ActiveMdiChild as DocumentForm;
		documentForm.presenter.ᜬ();
		documentForm.presenter._1719(1);
	}

	private void ᜐ(object A_0, EventArgs A_1)
	{
		if (true)
		{
		}
		DocumentForm documentForm = ActiveMdiChild as DocumentForm;
		documentForm.presenter.ᜬ();
		documentForm.presenter._1719(1);
	}

	private void ᜏ(object A_0, EventArgs A_1)
	{
		if (true)
		{
		}
		DocumentForm documentForm = ActiveMdiChild as DocumentForm;
		documentForm.presenter.ᜬ();
		documentForm.presenter._1718(2);
	}

	private void ᜎ(object A_0, EventArgs A_1)
	{
		if (true)
		{
		}
		DocumentForm documentForm = ActiveMdiChild as DocumentForm;
		documentForm.presenter.ᜬ();
		documentForm.presenter._1718(2);
	}

	private void ᜍ(object A_0, EventArgs A_1)
	{
		if (true)
		{
		}
		DocumentForm documentForm = ActiveMdiChild as DocumentForm;
		documentForm.presenter.ᜬ();
		documentForm.presenter._1718(1);
	}

	private void ᜌ(object A_0, EventArgs A_1)
	{
		if (true)
		{
		}
		DocumentForm documentForm = ActiveMdiChild as DocumentForm;
		documentForm.presenter.ᜬ();
		documentForm.presenter._1718(1);
	}

	private void ᜋ(object A_0, EventArgs A_1)
	{
		switch (0)
		{
		}
		bool flag2 = default;
		while (true)
		{
			bool flag = string.IsNullOrEmpty(this.m__1716.Text);
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (flag)
					{
						num = 1;
						continue;
					}
					flag2 = string.IsNullOrEmpty(this.m__1715.Text);
					num = 2;
					continue;
				case 5:
					num = 0;
					continue;
				case 0:
					return;
				case 2:
				{
					if (flag2)
					{
						num = 5;
						continue;
					}
					int num2 = Convert.ToInt32(this.m__1716.Text);
					int num3 = Convert.ToInt32(this.m__1715.Text);
					DocumentForm documentForm = ActiveMdiChild as DocumentForm;
					documentForm.presenter._1717(num2, num3);
					mMachineP.MachineSizeX = num2;
					mMachineP.MachineSizeY = num3;
					SavePara(mMachineP);
					num = 3;
					continue;
				}
				case 1:
					num = 6;
					continue;
				case 6:
					if (1 == 0)
					{
					}
					return;
				case 3:
					return;
				}
				break;
			}
		}
	}

	private void ᜊ(object A_0, EventArgs A_1)
	{
		switch (0)
		{
		}
		bool flag2 = default;
		while (true)
		{
			bool flag = string.IsNullOrEmpty(this.m__1716.Text);
			int num = 2;
			while (true)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 2:
					if (flag)
					{
						num = 5;
						continue;
					}
					flag2 = string.IsNullOrEmpty(this.m__1715.Text);
					num = 4;
					continue;
				case 6:
					num = 3;
					continue;
				case 3:
					return;
				case 4:
				{
					if (flag2)
					{
						num = 6;
						continue;
					}
					int num2 = Convert.ToInt32(this.m__1716.Text);
					int num3 = Convert.ToInt32(this.m__1715.Text);
					DocumentForm documentForm = ActiveMdiChild as DocumentForm;
					documentForm.presenter._1717(num2, num3);
					mMachineP.MachineSizeX = num2;
					mMachineP.MachineSizeY = num3;
					SavePara(mMachineP);
					num = 0;
					continue;
				}
				case 5:
					num = 1;
					continue;
				case 1:
					return;
				case 0:
					return;
				}
				break;
			}
		}
	}

	private void ᜉ(object A_0, EventArgs A_1)
	{
	}

	public void threeView()
	{
		int a_ = 8;
		while (true)
		{
			string processName = Selections.b("甞㰌惲贲㭱㩳㕵", a_);
			bool flag = Process.GetProcessesByName(processName).Length > 1;
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (flag)
					{
						num = 0;
						continue;
					}
					Process.Start(Selections.b("甞㰌惲贲㭱㩳㕵噷όѻ᭽", a_));
					num = 1;
					continue;
				case 1:
					return;
				case 0:
					if (true)
					{
					}
					MessageBox.Show(Selections.b("愓\ue335挣路ꋾ㣻䑵夜箆", a_), Selections.b("鄕댕矸鿤", a_), MessageBoxButtons.OK, MessageBoxIcon.Hand);
					num = 3;
					continue;
				case 3:
					return;
				}
				break;
			}
		}
	}

	private void ᜈ(object A_0, EventArgs A_1)
	{
		if (true)
		{
		}
		bool A_2 = false;
		DocumentForm documentForm = ActiveMdiChild as DocumentForm;
		documentForm.presenter._1718((_1757.ᜃ)SetMBControl);
		documentForm.presenter._171B(ref A_2);
	}

	private void ᜇ(object A_0, EventArgs A_1)
	{
		threeView();
	}

	private void ᜆ(object A_0, EventArgs A_1)
	{
	}

	private void ᜅ(object A_0, EventArgs A_1)
	{
		int a_ = 4;
		bool flag2 = default;
		while (true)
		{
			Language language = new Language();
			language.SetLanguageControl(mMachineP.mLanguage);
			bool flag = language.ShowDialog() == DialogResult.OK;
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
					return;
				case 4:
					this.m_ᜩ.TabPages[0].Text = Selections.b("\ue100鸩", a_);
					this.m_ᜃ.Text = Selections.b("\uf5ea鈶", a_);
					mOutK.setEnglishText();
					num = 0;
					continue;
				case 2:
					mMachineP.mLanguage = language.mLanguage;
					SavePara(mMachineP);
					SetControlLanguage(mMachineP.mLanguage);
					flag2 = mMachineP.mLanguage == 0;
					num = 5;
					continue;
				case 5:
					if (!flag2)
					{
						this.m_ᜩ.TabPages[0].Text = Selections.b("\u2065ŧ٩५", a_);
						this.m_ᜃ.Text = Selections.b("॥ᵧṩᱫ\u1b6dѯ", a_);
						mOutK.setEnglishText(1);
						num = 3;
					}
					else
					{
						num = 4;
					}
					continue;
				case 0:
				case 3:
					num = 6;
					continue;
				case 6:
					return;
				}
				break;
			}
		}
	}

	private void ᜄ(object A_0, EventArgs A_1)
	{
		int a_ = 7;
		switch (0)
		{
		}
		bool flag = default;
		bool flag2 = default;
		while (true)
		{
			Process[] processes = Process.GetProcesses();
			string text = Selections.b("㍨\u036a\u086cŮ㉰ቲᱴ", a_);
			int num = 0;
			int num2 = 3;
			while (true)
			{
				switch (num2)
				{
				case 3:
				case 4:
					flag = num < processes.Length;
					num2 = 7;
					continue;
				case 7:
					if (!flag)
					{
						num2 = 1;
						continue;
					}
					flag2 = processes[num].ProcessName == text;
					num2 = 6;
					continue;
				case 6:
					if (!flag2)
					{
						num++;
						num2 = 4;
					}
					else
					{
						num2 = 5;
					}
					continue;
				case 1:
				{
					if (true)
					{
					}
					string fileName = Application.StartupPath + Selections.b("㕨ㅪլ੮ὰひᑴṶ╸ⅺᕼ\u1a7e\uef80삂\ue484\uee86ꞈ\uee8a\uf58c\uea8e", a_);
					Process.Start(fileName);
					num2 = 0;
					continue;
				}
				case 0:
					return;
				case 5:
					MessageBox.Show(Selections.b("戒\ue434怢鋮ꇿ㿺䝴嘝碇", a_), Selections.b("鈔됔瓹胥", a_), MessageBoxButtons.OK, MessageBoxIcon.Hand);
					num2 = 2;
					continue;
				case 2:
					return;
				}
				break;
			}
		}
	}

	private void ᜃ(object A_0, EventArgs A_1)
	{
	}

	private void ᜂ(object A_0, EventArgs A_1)
	{
		try
		{
			double a_ = Convert.ToDouble(this.m_ᜬ.Text);
			DocumentForm documentForm = ActiveMdiChild as DocumentForm;
			documentForm.presenter._1719(a_);
		}
		catch
		{
		}
		if (1 == 0)
		{
		}
	}

	private void ᜁ(object A_0, EventArgs A_1)
	{
		if (true)
		{
		}
		bool A_2 = false;
		DocumentForm documentForm = ActiveMdiChild as DocumentForm;
		documentForm.presenter._1719(SetControl2);
		documentForm.presenter._1718(ref A_2);
	}

	private void ᜀ(object A_0, EventArgs A_1)
	{
		if (true)
		{
		}
		bool A_2 = false;
		DocumentForm documentForm = ActiveMdiChild as DocumentForm;
		documentForm.presenter._171A(SetControl3);
		documentForm.presenter._1717(ref A_2);
	}

	protected override void Dispose(bool disposing)
	{
		bool flag = default;
		while (true)
		{
			int num = 2;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 2:
					num = (disposing ? 4 : 0);
					continue;
				case 4:
					num = 6;
					continue;
				case 6:
					num2 = ((this.m_ᜂ != null) ? 1 : 0);
					goto IL_0065;
				case 3:
					this.m_ᜂ.Dispose();
					num = 5;
					continue;
				case 1:
					if (flag)
					{
						if (true)
						{
						}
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
					num = 1;
					continue;
				}
				break;
			}
		}
	}

	private void ᜀ()
	{
		int a_ = 10;
		if (true)
		{
		}
		ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(MainWin));
		this.m_ᜃ = new GroupBox();
		this.m_ᜄ = new GroupBox();
		this.m_ᜅ = new TabPage();
		this.m_ᜆ = new Button();
		this.m_ᜇ = new GroupBox();
		this.m_ᜯ = new Button();
		this.m_ᜮ = new Button();
		this.m_ᜫ = new Button();
		this.m_ᜪ = new Button();
		this.m_ᜈ = new Button();
		this.m_ᜉ = new Button();
		this.m_ᜊ = new Button();
		this.m_ᜋ = new Button();
		this.m_ᜌ = new Button();
		this.m_ᜍ = new Button();
		this.m_ᜎ = new PictureBox();
		this.m_ᜏ = new Button();
		this.m_ᜐ = new GroupBox();
		this.m_ᜑ = new Button();
		this.m_ᜢ = new Button();
		this.m__1712 = new Button();
		this.m_ᜤ = new Button();
		this.m__1713 = new GroupBox();
		this.m__1714 = new Button();
		this.m__1715 = new TextBox();
		this.m__1716 = new TextBox();
		this.m__1717 = new Label();
		this.m__1718 = new Label();
		this.m__1719 = new Label();
		this.m__171A = new Label();
		this.m__171B = new Button();
		this.m__171C = new GroupBox();
		this.m_ᜬ = new TextBox();
		this.m_ᜭ = new Button();
		this.m__171D = new Button();
		this.m__171E = new Button();
		this.m_ᜟ = new Button();
		this.m_ᜠ = new GroupBox();
		this.m_ᜡ = new Button();
		this.m_ᜣ = new Button();
		this.m_ᜥ = new Button();
		this.m_ᜦ = new Button();
		this.m_ᜧ = new Button();
		this.m_ᜨ = new Button();
		this.m_ᜩ = new TabControl();
		this.m_ᜅ.SuspendLayout();
		this.m_ᜇ.SuspendLayout();
		((ISupportInitialize)this.m_ᜎ).BeginInit();
		this.m_ᜐ.SuspendLayout();
		this.m__1713.SuspendLayout();
		this.m__171C.SuspendLayout();
		this.m_ᜠ.SuspendLayout();
		this.m_ᜩ.SuspendLayout();
		SuspendLayout();
		this.m_ᜃ.Dock = DockStyle.Right;
		this.m_ᜃ.Location = new System.Drawing.Point(886, 184);
		this.m_ᜃ.Name = Selections.b("୫ᱭὯݱѳ㑵\u1777ɹ䵻䥽", a_);
		this.m_ᜃ.Size = new Size(705, 706);
		this.m_ᜃ.TabIndex = 4;
		this.m_ᜃ.TabStop = false;
		this.m_ᜃ.Text = Selections.b("￤鐼", a_);
		this.m_ᜄ.Dock = DockStyle.Left;
		this.m_ᜄ.Location = new System.Drawing.Point(0, 184);
		this.m_ᜄ.Name = Selections.b("୫ᱭὯݱѳ㑵\u1777ɹ䵻䙽", a_);
		this.m_ᜄ.Size = new Size(74, 706);
		this.m_ᜄ.TabIndex = 8;
		this.m_ᜄ.TabStop = false;
		this.m_ᜅ.Controls.Add(this.m_ᜆ);
		this.m_ᜅ.Controls.Add(this.m_ᜇ);
		this.m_ᜅ.Controls.Add(this.m_ᜎ);
		this.m_ᜅ.Controls.Add(this.m_ᜏ);
		this.m_ᜅ.Controls.Add(this.m_ᜐ);
		this.m_ᜅ.Controls.Add(this.m__1713);
		this.m_ᜅ.Controls.Add(this.m__171C);
		this.m_ᜅ.Controls.Add(this.m_ᜠ);
		this.m_ᜅ.Location = new System.Drawing.Point(4, 25);
		this.m_ᜅ.Name = Selections.b("ᡫ\u0f6dቯ≱ᕳᅵᵷ䭹", a_);
		this.m_ᜅ.Padding = new Padding(3);
		this.m_ᜅ.Size = new Size(1583, 155);
		this.m_ᜅ.TabIndex = 0;
		this.m_ᜅ.Text = Selections.b("\ueb0e頣", a_);
		this.m_ᜅ.UseVisualStyleBackColor = true;
		this.m_ᜆ.Location = new System.Drawing.Point(1415, 24);
		this.m_ᜆ.Name = Selections.b("\u0e6b\u1b6dѯٱ\u1b73ᡵ䥷䭹", a_);
		this.m_ᜆ.Size = new Size(80, 37);
		this.m_ᜆ.TabIndex = 17;
		this.m_ᜆ.Text = Selections.b("㭫❭㙯㭱吼\ue5fa", a_);
		this.m_ᜆ.UseVisualStyleBackColor = true;
		this.m_ᜆ.Click += ᜄ;
		this.m_ᜇ.Controls.Add(this.m_ᜯ);
		this.m_ᜇ.Controls.Add(this.m_ᜮ);
		this.m_ᜇ.Controls.Add(this.m_ᜫ);
		this.m_ᜇ.Controls.Add(this.m_ᜪ);
		this.m_ᜇ.Controls.Add(this.m_ᜈ);
		this.m_ᜇ.Controls.Add(this.m_ᜉ);
		this.m_ᜇ.Controls.Add(this.m_ᜊ);
		this.m_ᜇ.Controls.Add(this.m_ᜋ);
		this.m_ᜇ.Controls.Add(this.m_ᜌ);
		this.m_ᜇ.Controls.Add(this.m_ᜍ);
		this.m_ᜇ.Dock = DockStyle.Left;
		this.m_ᜇ.Location = new System.Drawing.Point(913, 3);
		this.m_ᜇ.Name = Selections.b("୫ᱭὯݱѳ㑵\u1777ɹ䵻䡽", a_);
		this.m_ᜇ.Size = new Size(481, 149);
		this.m_ᜇ.TabIndex = 13;
		this.m_ᜇ.TabStop = false;
		this.m_ᜯ.Location = new System.Drawing.Point(401, 79);
		this.m_ᜯ.Name = Selections.b("\u0e6b\u1b6dѯٱ\u1b73ᡵ䥷佹", a_);
		this.m_ᜯ.Size = new Size(74, 50);
		this.m_ᜯ.TabIndex = 18;
		this.m_ᜯ.Text = Selections.b("彫餾", a_);
		this.m_ᜯ.TextImageRelation = TextImageRelation.TextBeforeImage;
		this.m_ᜯ.UseVisualStyleBackColor = true;
		this.m_ᜯ.Click += ᜀ;
		this.m_ᜮ.Location = new System.Drawing.Point(401, 24);
		this.m_ᜮ.Name = Selections.b("\u0e6b\u1b6dѯٱ\u1b73ᡵ䥷乹", a_);
		this.m_ᜮ.Size = new Size(74, 50);
		this.m_ᜮ.TabIndex = 17;
		this.m_ᜮ.Text = Selections.b("幫餾", a_);
		this.m_ᜮ.TextImageRelation = TextImageRelation.TextBeforeImage;
		this.m_ᜮ.UseVisualStyleBackColor = true;
		this.m_ᜮ.Click += ᜁ;
		this.m_ᜫ.Location = new System.Drawing.Point(307, 78);
		this.m_ᜫ.Name = Selections.b("\u0e6b\u1b6dѯٱ\u1b73ᡵ䥷䥹", a_);
		this.m_ᜫ.Size = new Size(88, 53);
		this.m_ᜫ.TabIndex = 16;
		this.m_ᜫ.Text = Selections.b("\u0efcᄊ秿鬓", a_);
		this.m_ᜫ.TextImageRelation = TextImageRelation.ImageBeforeText;
		this.m_ᜫ.UseVisualStyleBackColor = true;
		this.m_ᜫ.Click += ᜈ;
		this.m_ᜪ.Location = new System.Drawing.Point(307, 21);
		this.m_ᜪ.Name = Selections.b("\u0e6b\u1b6dѯٱ\u1b73ᡵ䥷", a_);
		this.m_ᜪ.Size = new Size(88, 53);
		this.m_ᜪ.TabIndex = 15;
		this.m_ᜪ.Text = Selections.b("蛪옿漚戓\ue12dऒ", a_);
		this.m_ᜪ.TextImageRelation = TextImageRelation.ImageBeforeText;
		this.m_ᜪ.UseVisualStyleBackColor = true;
		this.m_ᜪ.Click += _1713;
		this.m_ᜈ.Location = new System.Drawing.Point(110, 21);
		this.m_ᜈ.Name = Selections.b("\u0e6b\u1b6dѯٱ\u1b73ᡵ乷䩹", a_);
		this.m_ᜈ.Size = new Size(88, 53);
		this.m_ᜈ.TabIndex = 14;
		this.m_ᜈ.Text = Selections.b("蘆㨶", a_);
		this.m_ᜈ.TextImageRelation = TextImageRelation.TextBeforeImage;
		this.m_ᜈ.UseVisualStyleBackColor = true;
		this.m_ᜈ.Click += _1716;
		this.m_ᜉ.Image = (System.Drawing.Image)componentResourceManager.GetObject(Selections.b("\u0e6b\u1b6dѯٱ\u1b73ᡵ䵷䵹剻㝽\ued7f\ue381\ue383\ue385", a_));
		this.m_ᜉ.Location = new System.Drawing.Point(210, 79);
		this.m_ᜉ.Name = Selections.b("\u0e6b\u1b6dѯٱ\u1b73ᡵ䵷䵹", a_);
		this.m_ᜉ.Size = new Size(88, 53);
		this.m_ᜉ.TabIndex = 13;
		this.m_ᜉ.Text = Selections.b("㼉Ḿ\u0af7ﴯ戌\ue7fa", a_);
		this.m_ᜉ.TextImageRelation = TextImageRelation.TextBeforeImage;
		this.m_ᜉ.UseVisualStyleBackColor = true;
		this.m_ᜉ.Click += _171E;
		this.m_ᜊ.Location = new System.Drawing.Point(208, 21);
		this.m_ᜊ.Name = Selections.b("\u0e6b\u1b6dѯٱ\u1b73ᡵ䵷䡹", a_);
		this.m_ᜊ.Size = new Size(88, 53);
		this.m_ᜊ.TabIndex = 12;
		this.m_ᜊ.Text = Selections.b("다㇤\ua63c靖", a_);
		this.m_ᜊ.TextImageRelation = TextImageRelation.ImageBeforeText;
		this.m_ᜊ.UseVisualStyleBackColor = true;
		this.m_ᜊ.Click += ᜣ;
		this.m_ᜋ.Location = new System.Drawing.Point(13, 79);
		this.m_ᜋ.Name = Selections.b("\u0e6b\u1b6dѯٱ\u1b73ᡵ䵷䭹", a_);
		this.m_ᜋ.Size = new Size(88, 53);
		this.m_ᜋ.TabIndex = 11;
		this.m_ᜋ.Text = Selections.b("\u0733⬼", a_);
		this.m_ᜋ.TextImageRelation = TextImageRelation.TextBeforeImage;
		this.m_ᜋ.UseVisualStyleBackColor = true;
		this.m_ᜋ.Click += ᜧ;
		this.m_ᜌ.Location = new System.Drawing.Point(13, 21);
		this.m_ᜌ.Name = Selections.b("\u0e6b\u1b6dѯٱ\u1b73ᡵ䵷䩹", a_);
		this.m_ᜌ.Size = new Size(88, 53);
		this.m_ᜌ.TabIndex = 10;
		this.m_ᜌ.Text = Selections.b("\ufe08☟", a_);
		this.m_ᜌ.TextImageRelation = TextImageRelation.ImageBeforeText;
		this.m_ᜌ.UseVisualStyleBackColor = true;
		this.m_ᜌ.Click += ᜨ;
		this.m_ᜍ.Image = (System.Drawing.Image)componentResourceManager.GetObject(Selections.b("\u0e6b\u1b6dѯٱ\u1b73ᡵ䭷䉹剻㝽\ued7f\ue381\ue383\ue385", a_));
		this.m_ᜍ.Location = new System.Drawing.Point(111, 79);
		this.m_ᜍ.Name = Selections.b("\u0e6b\u1b6dѯٱ\u1b73ᡵ䭷䉹", a_);
		this.m_ᜍ.Size = new Size(88, 53);
		this.m_ᜍ.TabIndex = 5;
		this.m_ᜍ.Text = Selections.b("\u1be6ꔴ줟搎\ue5fc", a_);
		this.m_ᜍ.TextImageRelation = TextImageRelation.TextBeforeImage;
		this.m_ᜍ.UseVisualStyleBackColor = true;
		this.m_ᜍ.Click += _173C;
		this.m_ᜎ.Dock = DockStyle.Right;
		this.m_ᜎ.Location = new System.Drawing.Point(1504, 3);
		this.m_ᜎ.Name = Selections.b("ᱫݭ፯ٱųѵᵷ㡹፻ٽ녿", a_);
		this.m_ᜎ.Size = new Size(76, 149);
		this.m_ᜎ.TabIndex = 12;
		this.m_ᜎ.TabStop = false;
		this.m_ᜏ.Location = new System.Drawing.Point(1415, 82);
		this.m_ᜏ.Name = Selections.b("\u0e6b\u1b6dѯٱ\u1b73ᡵ䵷䥹", a_);
		this.m_ᜏ.Size = new Size(80, 37);
		this.m_ᜏ.TabIndex = 11;
		this.m_ᜏ.Text = Selections.b("냨㬾\ue0f9뷴", a_);
		this.m_ᜏ.UseVisualStyleBackColor = true;
		this.m_ᜏ.Click += ᜢ;
		this.m_ᜐ.Controls.Add(this.m_ᜑ);
		this.m_ᜐ.Controls.Add(this.m_ᜢ);
		this.m_ᜐ.Controls.Add(this.m__1712);
		this.m_ᜐ.Controls.Add(this.m_ᜤ);
		this.m_ᜐ.Dock = DockStyle.Left;
		this.m_ᜐ.Location = new System.Drawing.Point(713, 3);
		this.m_ᜐ.Name = Selections.b("୫ᱭὯݱѳ㑵\u1777ɹ䥻", a_);
		this.m_ᜐ.Size = new Size(200, 149);
		this.m_ᜐ.TabIndex = 4;
		this.m_ᜐ.TabStop = false;
		this.m_ᜑ.Location = new System.Drawing.Point(106, 90);
		this.m_ᜑ.Name = Selections.b("\u0e6b\u1b6dѯٱ\u1b73ᡵ䁷", a_);
		this.m_ᜑ.Size = new Size(88, 53);
		this.m_ᜑ.TabIndex = 2;
		this.m_ᜑ.Text = Selections.b("臠滧", a_);
		this.m_ᜑ.UseVisualStyleBackColor = true;
		this.m_ᜑ.Click += ᜅ;
		this.m_ᜢ.Image = (System.Drawing.Image)componentResourceManager.GetObject(Selections.b("\u0e6b\u1b6dѯٱ\u1b73ᡵ乷䡹剻㝽\ued7f\ue381\ue383\ue385", a_));
		this.m_ᜢ.Location = new System.Drawing.Point(12, 21);
		this.m_ᜢ.Name = Selections.b("\u0e6b\u1b6dѯٱ\u1b73ᡵ乷䡹", a_);
		this.m_ᜢ.Size = new Size(88, 53);
		this.m_ᜢ.TabIndex = 6;
		this.m_ᜢ.Text = Selections.b("᧳\u0cfa崡넮", a_);
		this.m_ᜢ.TextImageRelation = TextImageRelation.TextBeforeImage;
		this.m_ᜢ.UseVisualStyleBackColor = true;
		this.m_ᜢ.Click += ᜑ;
		this.m__1712.Image = (System.Drawing.Image)componentResourceManager.GetObject(Selections.b("\u0e6b\u1b6dѯٱ\u1b73ᡵ䥷䩹剻㝽\ued7f\ue381\ue383\ue385", a_));
		this.m__1712.Location = new System.Drawing.Point(106, 21);
		this.m__1712.Name = Selections.b("\u0e6b\u1b6dѯٱ\u1b73ᡵ䥷䩹", a_);
		this.m__1712.Size = new Size(88, 53);
		this.m__1712.TabIndex = 1;
		this.m__1712.Text = Selections.b("堇ᴳ⳺봡", a_);
		this.m__1712.TextImageRelation = TextImageRelation.TextBeforeImage;
		this.m__1712.UseVisualStyleBackColor = true;
		this.m__1712.Click += ᜎ;
		this.m_ᜤ.Image = (System.Drawing.Image)componentResourceManager.GetObject(Selections.b("\u0e6b\u1b6dѯٱ\u1b73ᡵ䥷䡹剻㝽\ued7f\ue381\ue383\ue385", a_));
		this.m_ᜤ.Location = new System.Drawing.Point(12, 90);
		this.m_ᜤ.Name = Selections.b("\u0e6b\u1b6dѯٱ\u1b73ᡵ䥷䡹", a_);
		this.m_ᜤ.Size = new Size(88, 53);
		this.m_ᜤ.TabIndex = 5;
		this.m_ᜤ.Text = Selections.b("攥験\uf4f7뫸", a_);
		this.m_ᜤ.TextImageRelation = TextImageRelation.TextBeforeImage;
		this.m_ᜤ.UseVisualStyleBackColor = true;
		this.m_ᜤ.Click += ᜇ;
		this.m__1713.Controls.Add(this.m__1714);
		this.m__1713.Controls.Add(this.m__1715);
		this.m__1713.Controls.Add(this.m__1716);
		this.m__1713.Controls.Add(this.m__1717);
		this.m__1713.Controls.Add(this.m__1718);
		this.m__1713.Controls.Add(this.m__1719);
		this.m__1713.Controls.Add(this.m__171A);
		this.m__1713.Controls.Add(this.m__171B);
		this.m__1713.Dock = DockStyle.Left;
		this.m__1713.Location = new System.Drawing.Point(495, 3);
		this.m__1713.Name = Selections.b("୫ᱭὯݱѳ㑵\u1777ɹ䡻", a_);
		this.m__1713.Size = new Size(218, 149);
		this.m__1713.TabIndex = 3;
		this.m__1713.TabStop = false;
		this.m__1714.Location = new System.Drawing.Point(143, 67);
		this.m__1714.Name = Selections.b("\u0e6b\u1b6dѯٱ\u1b73ᡵ䱷䍹", a_);
		this.m__1714.Size = new Size(70, 62);
		this.m__1714.TabIndex = 7;
		this.m__1714.Text = Selections.b("ȓ\uf436", a_);
		this.m__1714.UseVisualStyleBackColor = true;
		this.m__1714.Click += _173F;
		this.m__1715.Location = new System.Drawing.Point(47, 100);
		this.m__1715.Name = Selections.b("Ⅻ\u0f6d፯\u1a71ᵳᡵᵷ\u2d79", a_);
		this.m__1715.Size = new Size(61, 25);
		this.m__1715.TabIndex = 6;
		this.m__1715.Text = Selections.b("呫幭䁯", a_);
		this.m__1716.Location = new System.Drawing.Point(47, 64);
		this.m__1716.Name = Selections.b("Ⅻ\u0f6d፯\u1a71ᵳᡵᵷ㙹", a_);
		this.m__1716.Size = new Size(61, 25);
		this.m__1716.TabIndex = 5;
		this.m__1716.Text = Selections.b("呫幭䁯", a_);
		this.m__1717.AutoSize = true;
		this.m__1717.Location = new System.Drawing.Point(114, 97);
		this.m__1717.Name = Selections.b("k\u0f6dቯ\u1771ᡳ䕵", a_);
		this.m__1717.Size = new Size(23, 15);
		this.m__1717.TabIndex = 4;
		this.m__1717.Text = Selections.b("ū\u036d", a_);
		this.m__1718.AutoSize = true;
		this.m__1718.Location = new System.Drawing.Point(114, 67);
		this.m__1718.Name = Selections.b("k\u0f6dቯ\u1771ᡳ䉵", a_);
		this.m__1718.Size = new Size(23, 15);
		this.m__1718.TabIndex = 3;
		this.m__1718.Text = Selections.b("ū\u036d", a_);
		this.m__1719.AutoSize = true;
		this.m__1719.Location = new System.Drawing.Point(16, 100);
		this.m__1719.Name = Selections.b("k\u0f6dቯ\u1771ᡳ䑵", a_);
		this.m__1719.Size = new Size(22, 15);
		this.m__1719.TabIndex = 2;
		this.m__1719.Text = Selections.b("등", a_);
		this.m__171A.AutoSize = true;
		this.m__171A.Location = new System.Drawing.Point(16, 70);
		this.m__171A.Name = Selections.b("k\u0f6dቯ\u1771ᡳ䝵", a_);
		this.m__171A.Size = new Size(22, 15);
		this.m__171A.TabIndex = 1;
		this.m__171A.Text = Selections.b("터", a_);
		this.m__171B.Dock = DockStyle.Top;
		this.m__171B.Location = new System.Drawing.Point(3, 21);
		this.m__171B.Name = Selections.b("\u0e6b\u1b6dѯٱ\u1b73ᡵ䅷", a_);
		this.m__171B.Size = new Size(212, 32);
		this.m__171B.TabIndex = 0;
		this.m__171B.Text = Selections.b("嘌ػ㠝ღ丯踮", a_);
		this.m__171B.UseVisualStyleBackColor = true;
		this.m__171C.Controls.Add(this.m_ᜬ);
		this.m__171C.Controls.Add(this.m_ᜭ);
		this.m__171C.Controls.Add(this.m__171D);
		this.m__171C.Controls.Add(this.m__171E);
		this.m__171C.Controls.Add(this.m_ᜟ);
		this.m__171C.Dock = DockStyle.Left;
		this.m__171C.Location = new System.Drawing.Point(288, 3);
		this.m__171C.Name = Selections.b("୫ᱭὯݱѳ㑵\u1777ɹ佻", a_);
		this.m__171C.Size = new Size(207, 149);
		this.m__171C.TabIndex = 2;
		this.m__171C.TabStop = false;
		this.m_ᜬ.Location = new System.Drawing.Point(107, 108);
		this.m_ᜬ.Name = Selections.b("ᡫ୭\u086fٱ㙳\u1975w䭹", a_);
		this.m_ᜬ.Size = new Size(83, 25);
		this.m_ᜬ.TabIndex = 10;
		this.m_ᜬ.Text = Selections.b("幫幭", a_);
		this.m_ᜭ.Image = (System.Drawing.Image)componentResourceManager.GetObject(Selections.b("\u0e6b\u1b6dѯٱ\u1b73ᡵ䥷䭹䡻偽쥿\uef81\ue583\ue185\ued87", a_));
		this.m_ᜭ.Location = new System.Drawing.Point(107, 64);
		this.m_ᜭ.Name = Selections.b("\u0e6b\u1b6dѯٱ\u1b73ᡵ䥷䭹䡻", a_);
		this.m_ᜭ.Size = new Size(83, 36);
		this.m_ᜭ.TabIndex = 9;
		this.m_ᜭ.Text = Selections.b("\ua70eˢ", a_);
		this.m_ᜭ.TextImageRelation = TextImageRelation.TextBeforeImage;
		this.m_ᜭ.UseVisualStyleBackColor = true;
		this.m_ᜭ.Click += ᜂ;
		this.m__171D.Image = (System.Drawing.Image)componentResourceManager.GetObject(Selections.b("\u0e6b\u1b6dѯٱ\u1b73ᡵ乷䭹剻㝽\ued7f\ue381\ue383\ue385", a_));
		this.m__171D.Location = new System.Drawing.Point(107, 19);
		this.m__171D.Name = Selections.b("\u0e6b\u1b6dѯٱ\u1b73ᡵ乷䭹", a_);
		this.m__171D.Size = new Size(83, 36);
		this.m__171D.TabIndex = 8;
		this.m__171D.Text = Selections.b("\u0efcᄊ", a_);
		this.m__171D.TextImageRelation = TextImageRelation.TextBeforeImage;
		this.m__171D.UseVisualStyleBackColor = true;
		this.m__171D.Click += _1714;
		this.m__171E.Image = (System.Drawing.Image)componentResourceManager.GetObject(Selections.b("\u0e6b\u1b6dѯٱ\u1b73ᡵ乷呹㕻\u137d\ue17f\ue581\ue183", a_));
		this.m__171E.Location = new System.Drawing.Point(18, 63);
		this.m__171E.Name = Selections.b("\u0e6b\u1b6dѯٱ\u1b73ᡵ乷", a_);
		this.m__171E.Size = new Size(73, 41);
		this.m__171E.TabIndex = 1;
		this.m__171E.Text = Selections.b("尹\u1bf5ዸ", a_);
		this.m__171E.TextImageRelation = TextImageRelation.TextBeforeImage;
		this.m__171E.UseVisualStyleBackColor = true;
		this.m__171E.Click += ᝄ;
		this.m_ᜟ.Image = (System.Drawing.Image)componentResourceManager.GetObject(Selections.b("\u0e6b\u1b6dѯٱ\u1b73ᡵ佷呹㕻\u137d\ue17f\ue581\ue183", a_));
		this.m_ᜟ.Location = new System.Drawing.Point(18, 21);
		this.m_ᜟ.Name = Selections.b("\u0e6b\u1b6dѯٱ\u1b73ᡵ佷", a_);
		this.m_ᜟ.Size = new Size(67, 36);
		this.m_ᜟ.TabIndex = 0;
		this.m_ᜟ.Text = Selections.b("蘆ᄊ", a_);
		this.m_ᜟ.TextImageRelation = TextImageRelation.TextBeforeImage;
		this.m_ᜟ.UseVisualStyleBackColor = true;
		this.m_ᜟ.Click += ᝅ;
		this.m_ᜠ.Controls.Add(this.m_ᜡ);
		this.m_ᜠ.Controls.Add(this.m_ᜣ);
		this.m_ᜠ.Controls.Add(this.m_ᜥ);
		this.m_ᜠ.Controls.Add(this.m_ᜦ);
		this.m_ᜠ.Controls.Add(this.m_ᜧ);
		this.m_ᜠ.Controls.Add(this.m_ᜨ);
		this.m_ᜠ.Dock = DockStyle.Left;
		this.m_ᜠ.Location = new System.Drawing.Point(3, 3);
		this.m_ᜠ.Name = Selections.b("୫ᱭὯݱѳ㑵\u1777ɹ䵻", a_);
		this.m_ᜠ.Size = new Size(285, 149);
		this.m_ᜠ.TabIndex = 0;
		this.m_ᜠ.TabStop = false;
		this.m_ᜡ.Image = (System.Drawing.Image)componentResourceManager.GetObject(Selections.b("\u0e6b\u1b6dѯٱ\u1b73ᡵ䵷呹㕻\u137d\ue17f\ue581\ue183", a_));
		this.m_ᜡ.Location = new System.Drawing.Point(194, 88);
		this.m_ᜡ.Name = Selections.b("\u0e6b\u1b6dѯٱ\u1b73ᡵ䵷", a_);
		this.m_ᜡ.Size = new Size(88, 53);
		this.m_ᜡ.TabIndex = 1;
		this.m_ᜡ.Text = Selections.b("㼉ഈ", a_);
		this.m_ᜡ.TextImageRelation = TextImageRelation.TextBeforeImage;
		this.m_ᜡ.UseVisualStyleBackColor = true;
		this.m_ᜡ.Click += ᝆ;
		this.m_ᜣ.Image = (System.Drawing.Image)componentResourceManager.GetObject(Selections.b("\u0e6b\u1b6dѯٱ\u1b73ᡵ䱷呹㕻\u137d\ue17f\ue581\ue183", a_));
		this.m_ᜣ.Location = new System.Drawing.Point(194, 19);
		this.m_ᜣ.Name = Selections.b("\u0e6b\u1b6dѯٱ\u1b73ᡵ䱷", a_);
		this.m_ᜣ.Size = new Size(88, 53);
		this.m_ᜣ.TabIndex = 0;
		this.m_ᜣ.Text = Selections.b("뼕昹", a_);
		this.m_ᜣ.TextImageRelation = TextImageRelation.TextBeforeImage;
		this.m_ᜣ.UseVisualStyleBackColor = true;
		this.m_ᜣ.Click += ᝇ;
		this.m_ᜥ.Image = (System.Drawing.Image)componentResourceManager.GetObject(Selections.b("\u0e6b\u1b6dѯٱ\u1b73ᡵ䵷䍹剻㝽\ued7f\ue381\ue383\ue385", a_));
		this.m_ᜥ.Location = new System.Drawing.Point(6, 88);
		this.m_ᜥ.Name = Selections.b("\u0e6b\u1b6dѯٱ\u1b73ᡵ䵷䍹", a_);
		this.m_ᜥ.Size = new Size(88, 53);
		this.m_ᜥ.TabIndex = 4;
		this.m_ᜥ.Text = Selections.b("네㘶", a_);
		this.m_ᜥ.TextImageRelation = TextImageRelation.TextBeforeImage;
		this.m_ᜥ.UseVisualStyleBackColor = true;
		this.m_ᜥ.Click += _1719;
		this.m_ᜦ.Image = (System.Drawing.Image)componentResourceManager.GetObject(Selections.b("\u0e6b\u1b6dѯٱ\u1b73ᡵ䵷䉹剻㝽\ued7f\ue381\ue383\ue385", a_));
		this.m_ᜦ.Location = new System.Drawing.Point(6, 19);
		this.m_ᜦ.Name = Selections.b("\u0e6b\u1b6dѯٱ\u1b73ᡵ䵷䉹", a_);
		this.m_ᜦ.Size = new Size(88, 53);
		this.m_ᜦ.TabIndex = 3;
		this.m_ᜦ.Text = Selections.b("㼉渲", a_);
		this.m_ᜦ.TextImageRelation = TextImageRelation.TextBeforeImage;
		this.m_ᜦ.UseVisualStyleBackColor = true;
		this.m_ᜦ.Click += _1718;
		this.m_ᜧ.Image = (System.Drawing.Image)componentResourceManager.GetObject(Selections.b("\u0e6b\u1b6dѯٱ\u1b73ᡵ䭷呹㕻\u137d\ue17f\ue581\ue183", a_));
		this.m_ᜧ.Location = new System.Drawing.Point(100, 88);
		this.m_ᜧ.Name = Selections.b("\u0e6b\u1b6dѯٱ\u1b73ᡵ䭷", a_);
		this.m_ᜧ.Size = new Size(88, 53);
		this.m_ᜧ.TabIndex = 2;
		this.m_ᜧ.Text = Selections.b("逰鐼", a_);
		this.m_ᜧ.TextImageRelation = TextImageRelation.TextBeforeImage;
		this.m_ᜧ.UseVisualStyleBackColor = true;
		this.m_ᜧ.Click += _1715;
		this.m_ᜨ.Image = (System.Drawing.Image)componentResourceManager.GetObject(Selections.b("\u0e6b\u1b6dѯٱ\u1b73ᡵ䩷呹㕻\u137d\ue17f\ue581\ue183", a_));
		this.m_ᜨ.Location = new System.Drawing.Point(100, 19);
		this.m_ᜨ.Name = Selections.b("\u0e6b\u1b6dѯٱ\u1b73ᡵ䩷", a_);
		this.m_ᜨ.Size = new Size(88, 53);
		this.m_ᜨ.TabIndex = 1;
		this.m_ᜨ.Text = Selections.b("逰\u0b3c", a_);
		this.m_ᜨ.TextImageRelation = TextImageRelation.TextBeforeImage;
		this.m_ᜨ.UseVisualStyleBackColor = true;
		this.m_ᜨ.Click += ᝈ;
		this.m_ᜩ.Controls.Add(this.m_ᜅ);
		this.m_ᜩ.Dock = DockStyle.Top;
		this.m_ᜩ.Location = new System.Drawing.Point(0, 0);
		this.m_ᜩ.Name = Selections.b("ᡫ\u0f6dቯㅱ\u1b73ᡵ౷ࡹ፻ች녿", a_);
		this.m_ᜩ.SelectedIndex = 0;
		this.m_ᜩ.Size = new Size(1591, 184);
		this.m_ᜩ.TabIndex = 2;
		AutoScaleDimensions = new SizeF(8f, 15f);
		AutoScaleMode = AutoScaleMode.Font;
		ClientSize = new Size(1591, 890);
		Controls.Add(this.m_ᜄ);
		Controls.Add(this.m_ᜃ);
		Controls.Add(this.m_ᜩ);
		Icon = (Icon)componentResourceManager.GetObject(Selections.b("䡫\u1a6dᡯ\u1b71ݳ塵ㅷ\u1979፻ၽ", a_));
		IsMdiContainer = true;
		Name = Selections.b("Ⅻ\u0f6d\u196fᱱ⍳ήᙷ", a_);
		Text = Selections.b("㙫\u2d6d㍯㍱び", a_);
		WindowState = FormWindowState.Maximized;
		Load += ᝉ;
		this.m_ᜅ.ResumeLayout(performLayout: false);
		this.m_ᜇ.ResumeLayout(performLayout: false);
		((ISupportInitialize)this.m_ᜎ).EndInit();
		this.m_ᜐ.ResumeLayout(performLayout: false);
		this.m__1713.ResumeLayout(performLayout: false);
		this.m__1713.PerformLayout();
		this.m__171C.ResumeLayout(performLayout: false);
		this.m__171C.PerformLayout();
		this.m_ᜠ.ResumeLayout(performLayout: false);
		this.m_ᜩ.ResumeLayout(performLayout: false);
		ResumeLayout(performLayout: false);
	}
}
