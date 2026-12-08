using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using ParaMeter;

namespace OutPutG;

public class FormFileOutput : Form
{
	public WorkData m_file_data = new WorkData();

	private string strTemppath = Environment.CurrentDirectory + "\\temp.gcode";

	private string strParapath = Environment.CurrentDirectory + "\\123.ini";

	private bool m_mathine_para = false;

	private bool bEngLanguage = false;

	private IContainer components = null;

	private CheckBox checkBox1;

	private GroupBox groupBox19;

	private Label label205;

	private Label label204;

	private Label label203;

	private Label label202;

	private Label label201;

	private Button button49;

	private Button button50;

	private TextBox textBox33;

	private TextBox textBox34;

	private TextBox textBox36;

	private Label label54;

	private Label label59;

	private Label label57;

	private TextBox textBox39;

	private Label label60;

	private Label label63;

	private TextBox textBox42;

	private TextBox textBox43;

	private Label label72;

	private GroupBox groupBox20;

	private Label label109;

	private Label label218;

	private Label label219;

	private TextBox textBox130;

	private Label label220;

	private Label label221;

	private TextBox textBox131;

	private Label label222;

	private Label label223;

	private TextBox textBox132;

	private Label label208;

	private Label label209;

	private TextBox textBox125;

	private Label label210;

	private Label label211;

	private TextBox textBox126;

	private Label label216;

	private Label label217;

	private TextBox textBox127;

	private Label label146;

	private Label label148;

	private TextBox textBox35;

	private TextBox textBox84;

	private Label label77;

	private TextBox textBox37;

	private Label label69;

	private TextBox textBox46;

	private Label label78;

	private Label label76;

	private Label label80;

	private Label label73;

	private TextBox textBox48;

	private TextBox textBox41;

	private Label label56;

	private TextBox textBox45;

	private Label label83;

	private TextBox textBox44;

	private TextBox textBox49;

	private Label label68;

	private TextBox textBox50;

	private Label label84;

	private Label label85;

	private Label label65;

	private Label label86;

	private Label label87;

	private TextBox textBox51;

	private Label label71;

	private TextBox textBox52;

	private Label label88;

	private Label label89;

	private Label label75;

	private Label label90;

	private Label label91;

	private TextBox textBox53;

	private TextBox textBox54;

	private Label label95;

	private Button button1;

	private TextBox textBox1;

	private Label label1;

	private Label label2;

	private Label label3;

	private ComboBox comboBox2;

	private Label label4;

	private TextBox textBox2;

	private Label label5;

	private Button button3;

	private Button button2;

	private Label label6;

	private TextBox textBox3;

	private TextBox textBox4;

	private Label label7;

	private Label label8;

	private CheckBox checkBox2;

	private TextBox textBox5;

	private Label label9;

	private Label label10;

	public FormFileOutput()
	{
		InitializeComponent();
		setColorCompensate();
		groupBox20.Visible = false;
	}

	private void Form1_FormClosed(object sender, FormClosedEventArgs e)
	{
		groupBox20.Visible = false;
		m_mathine_para = false;
		if (!bEngLanguage)
		{
			button1.Text = "显示机械参数";
		}
	}

	private void Form1_FormClosing(object sender, FormClosingEventArgs e)
	{
		switch (MessageBox.Show("是否退出?", "提示:", MessageBoxButtons.OKCancel, MessageBoxIcon.Asterisk))
		{
		case DialogResult.OK:
			e.Cancel = false;
			break;
		case DialogResult.Cancel:
			e.Cancel = true;
			break;
		}
	}

	public void setEnglishText(int type = 0)
	{
		switch (type)
		{
		case 0:
			bEngLanguage = false;
			button1.Text = "显示机械参数";
			button2.Text = "保存模板";
			button3.Text = "读取模板";
			Text = "文件输出";
			button49.Text = "确定";
			button50.Text = "另存为";
			label54.Text = "喷头2温度";
			label59.Text = "文件名:";
			label57.Text = "喷头1温度";
			label60.Text = "空程速度";
			label63.Text = "打印速度";
			label72.Text = "首层打印速度";
			groupBox19.Text = "加工参数";
			label148.Text = "mm";
			label77.Text = "抬头回抽";
			label69.Text = "Z轴抬落速度";
			label78.Text = "材料直径";
			label76.Text = "抬头回抽速度";
			label80.Text = "mm";
			label73.Text = "抬头挤出速度";
			label56.Text = "结束喷头位置";
			label83.Text = "mm";
			label68.Text = "清洗喷头";
			label85.Text = "mm";
			label7.Text = "mm";
			label9.Text = "空走抬头高度1";
			label65.Text = "空走抬头高度2";
			label86.Text = "mm";
			label87.Text = "换料补偿";
			label71.Text = "mm";
			label1.Text = "空走最长距离";
			label2.Text = "mm";
			label3.Text = "机台类型";
			label4.Text = "mm";
			label5.Text = "提前关胶距离";
			label8.Text = "消除邻近点间隔";
			label89.Text = "mm";
			label75.Text = "mm";
			label90.Text = "mm";
			label91.Text = "换料回抽";
			label109.Text = "mm";
			label95.Text = "换色速度";
			label6.Text = "换色回抽速度";
			groupBox20.Text = "机械参数";
			label84.Text = "1号近距缺料补偿";
			label88.Text = "1号远距缺料补偿";
			label146.Text = "1号远近距分界线";
			label210.Text = "2号近距缺料补偿";
			label216.Text = "2号远距缺料补偿";
			label208.Text = "2号远近距分界线";
			label220.Text = "3号近距缺料补偿";
			label222.Text = "3号远距缺料补偿";
			label218.Text = "3号远近距分界线";
			checkBox1.Text = "头尾交替打印";
			checkBox2.Text = "结束完成不回抽";
			break;
		case 1:
			bEngLanguage = true;
			button1.Text = "mathine parameter";
			button2.Text = "save parameter";
			button3.Text = "read parameter";
			Text = "file output";
			button49.Text = "OK ?";
			button50.Text = "save as";
			label54.Text = "temperature2";
			label59.Text = "file name";
			label57.Text = "temperature1";
			label60.Text = "move speed";
			label63.Text = "printf speed";
			label72.Text = "first speed";
			groupBox19.Text = "work parameter";
			label148.Text = "mm";
			label77.Text = "back distance";
			label69.Text = "Z axis speed";
			label78.Text = "diameter";
			label76.Text = "back speed";
			label80.Text = "mm";
			label73.Text = "extrusion speed";
			label56.Text = "end position";
			label83.Text = "mm";
			label68.Text = "extruder clear";
			label85.Text = "mm";
			label7.Text = "mm";
			label9.Text = "hold up high1";
			label65.Text = "hold up high2";
			label86.Text = "mm";
			label1.Text = "idle distance";
			label2.Text = "mm";
			label3.Text = "machine type";
			label4.Text = "mm";
			label5.Text = "early close";
			label87.Text = "switch compensate";
			label8.Text = "point gap";
			label71.Text = "mm";
			label89.Text = "mm";
			label75.Text = "mm";
			label90.Text = "mm";
			label91.Text = "switch distance";
			label109.Text = "mm";
			label95.Text = "switch speed";
			label6.Text = "switch back speed";
			groupBox20.Text = "mechanical parameter";
			label84.Text = "E1 near shortage";
			label88.Text = "E1 far shortage";
			label146.Text = "E1 boundary";
			label210.Text = "E2 near shortage";
			label216.Text = "E2 far shortage";
			label208.Text = "E2 boundary";
			label220.Text = "E3 near shortage";
			label222.Text = "E3 far shortage";
			label218.Text = "E3 boundary";
			checkBox1.Text = "printf by S-shaped";
			checkBox2.Text = "non pullback";
			break;
		}
	}

	public void getPara(WorkData wd)
	{
		TextComponentSet(wd);
		copyPara(wd, m_file_data);
	}

	public void setPara(ref WorkData wd)
	{
		copyPara(m_file_data, wd);
		TextComponentGet(ref wd);
	}

	public void TextComponentSet(WorkData wd)
	{
		comboBox2.Items.Clear();
		comboBox2.Items.Insert(0, "ZC-60");
		comboBox2.Items.Insert(1, "ZC-80");
		comboBox2.Items.Insert(2, "ZC-120");
		comboBox2.SelectedIndex = wd.pri.pri.iMachineSel;
		textBox39.Text = wd.pri.pri.strCurFilePath;
		textBox42.Text = ((double)wd.pri.pri.iSpeedWork / 60.0).ToString();
		textBox44.Text = ((double)wd.pri.pri.iSpeedZ / 60.0).ToString();
		textBox46.Text = ((double)wd.pri.pri.iSpeedGlueAhead / 60.0).ToString();
		textBox45.Text = ((double)wd.pri.pri.iSpeedGlueBack / 60.0).ToString();
		textBox43.Text = ((double)wd.pri.pri.iSpeedFirstLayer / 60.0).ToString();
		textBox41.Text = wd.pri.pri.dbDisClear.ToString();
		textBox33.Text = ((double)wd.pri.pri.iSpeedIdle / 60.0).ToString();
		textBox5.Text = wd.pri.pri.dbHeightIdleSta.ToString();
		textBox35.Text = wd.pri.pri.dbHeightIdle.ToString();
		textBox1.Text = wd.pri.pri.dbDisIdle.ToString();
		textBox37.Text = wd.pri.pri.dbEndPosGluePoint.ToString();
		textBox36.Text = wd.pri.pri.iT0.ToString();
		textBox34.Text = wd.pri.pri.iT1.ToString();
		checkBox1.Checked = wd.pri.pri.bHeadTear;
		checkBox2.Checked = wd.pri.pri.bNonPullback;
		textBox2.Text = wd.pri.pri.dbDisEarlyOff.ToString();
		textBox48.Text = wd.pri.glu.dbStuffWidth.ToString();
		textBox49.Text = wd.pri.glu.dbDisGlueBack.ToString();
		textBox51.Text = wd.pri.glu.dbCompensateNear[0].ToString();
		textBox53.Text = wd.pri.glu.dbCompensateFar[0].ToString();
		textBox84.Text = wd.pri.glu.dbCompensateDis[0].ToString();
		textBox126.Text = wd.pri.glu.dbCompensateNear[1].ToString();
		textBox127.Text = wd.pri.glu.dbCompensateFar[1].ToString();
		textBox125.Text = wd.pri.glu.dbCompensateDis[1].ToString();
		textBox131.Text = wd.pri.glu.dbCompensateNear[2].ToString();
		textBox132.Text = wd.pri.glu.dbCompensateFar[2].ToString();
		textBox130.Text = wd.pri.glu.dbCompensateDis[2].ToString();
		textBox54.Text = ((double)wd.pri.glu.iSpeedColorSwitch / 60.0).ToString();
		textBox3.Text = ((double)wd.pri.glu.iSpeedColorBack / 60.0).ToString();
		textBox52.Text = wd.pri.glu.dbDisColorBack.ToString();
		textBox50.Text = wd.pri.glu.dbCompensateColor.ToString();
		textBox4.Text = wd.pri.glu.dbPointGap.ToString();
	}

	public void TextComponentGet(ref WorkData wd)
	{
		wd.pri.pri.iMachineSel = comboBox2.SelectedIndex;
		wd.pri.pri.strCurFilePath = textBox39.Text;
		wd.pri.pri.iSpeedWork = (int)(double.Parse(textBox42.Text) * 60.0);
		wd.pri.pri.iSpeedZ = (int)(double.Parse(textBox44.Text) * 60.0);
		wd.pri.pri.iSpeedGlueAhead = (int)(double.Parse(textBox46.Text) * 60.0);
		wd.pri.pri.iSpeedGlueBack = (int)(double.Parse(textBox45.Text) * 60.0);
		wd.pri.pri.iSpeedFirstLayer = (int)(double.Parse(textBox43.Text) * 60.0);
		wd.pri.pri.dbDisClear = double.Parse(textBox41.Text);
		wd.pri.pri.iSpeedIdle = (int)(double.Parse(textBox33.Text) * 60.0);
		wd.pri.pri.dbHeightIdleSta = double.Parse(textBox5.Text);
		wd.pri.pri.dbHeightIdle = double.Parse(textBox35.Text);
		wd.pri.pri.dbDisIdle = double.Parse(textBox1.Text);
		wd.pri.pri.dbEndPosGluePoint = double.Parse(textBox37.Text);
		wd.pri.pri.iT0 = int.Parse(textBox36.Text);
		wd.pri.pri.iT1 = int.Parse(textBox34.Text);
		wd.pri.pri.bHeadTear = checkBox1.Checked;
		wd.pri.pri.bNonPullback = checkBox2.Checked;
		wd.pri.pri.dbDisEarlyOff = double.Parse(textBox2.Text);
		wd.pri.glu.dbStuffWidth = double.Parse(textBox48.Text);
		wd.pri.glu.dbDisGlueBack = double.Parse(textBox49.Text);
		wd.pri.glu.dbCompensateNear[0] = double.Parse(textBox51.Text);
		wd.pri.glu.dbCompensateFar[0] = double.Parse(textBox53.Text);
		wd.pri.glu.dbCompensateDis[0] = double.Parse(textBox84.Text);
		wd.pri.glu.dbCompensateNear[1] = double.Parse(textBox126.Text);
		wd.pri.glu.dbCompensateFar[1] = double.Parse(textBox127.Text);
		wd.pri.glu.dbCompensateDis[1] = double.Parse(textBox125.Text);
		wd.pri.glu.dbCompensateNear[2] = double.Parse(textBox131.Text);
		wd.pri.glu.dbCompensateFar[2] = double.Parse(textBox132.Text);
		wd.pri.glu.dbCompensateDis[2] = double.Parse(textBox130.Text);
		wd.pri.glu.iSpeedColorSwitch = (int)(double.Parse(textBox54.Text) * 60.0);
		wd.pri.glu.iSpeedColorBack = (int)(double.Parse(textBox3.Text) * 60.0);
		wd.pri.glu.dbDisColorBack = double.Parse(textBox52.Text);
		wd.pri.glu.dbCompensateColor = double.Parse(textBox50.Text);
		wd.pri.glu.dbPointGap = double.Parse(textBox4.Text);
	}

	private void button50_Click(object sender, EventArgs e)
	{
		SaveFileDialog saveFileDialog = new SaveFileDialog();
		saveFileDialog.CheckFileExists = false;
		saveFileDialog.Title = "G代码文件选择";
		saveFileDialog.Filter = "GCode Files|*.gcode|ALL Files|*.*";
		saveFileDialog.FilterIndex = 1;
		saveFileDialog.RestoreDirectory = false;
		saveFileDialog.FileName = "*.gcode";
		if (saveFileDialog.ShowDialog() == DialogResult.OK)
		{
			textBox39.Text = saveFileDialog.FileName;
		}
	}

	private void button49_Click(object sender, EventArgs e)
	{
		if (!File.Exists(strTemppath))
		{
			File.Create(strTemppath).Close();
		}
		File.Copy(strTemppath, textBox39.Text, overwrite: true);
		Close();
	}

	private void setColorCompensate()
	{
		label84.ForeColor = Color.DodgerBlue;
		label88.ForeColor = Color.DodgerBlue;
		label146.ForeColor = Color.DodgerBlue;
		label210.ForeColor = Color.Violet;
		label216.ForeColor = Color.Violet;
		label208.ForeColor = Color.Violet;
		label220.ForeColor = Color.Orange;
		label222.ForeColor = Color.Orange;
		label218.ForeColor = Color.Orange;
	}

	private void button1_Click(object sender, EventArgs e)
	{
		if (!m_mathine_para)
		{
			groupBox20.Visible = true;
			m_mathine_para = true;
			if (!bEngLanguage)
			{
				button1.Text = "隐藏机械参数";
			}
		}
		else
		{
			groupBox20.Visible = false;
			m_mathine_para = false;
			if (!bEngLanguage)
			{
				button1.Text = "显示机械参数";
			}
		}
	}

	private void button2_Click(object sender, EventArgs e)
	{
		SaveFileDialog saveFileDialog = new SaveFileDialog();
		saveFileDialog.CheckFileExists = false;
		saveFileDialog.Title = "字框参数文件选择";
		saveFileDialog.Filter = "patameter Files|*.ini|ALL Files|*.*";
		saveFileDialog.FilterIndex = 1;
		saveFileDialog.RestoreDirectory = false;
		saveFileDialog.FileName = "*.ini";
		if (saveFileDialog.ShowDialog() == DialogResult.OK)
		{
			setPara(ref m_file_data);
			writePara(saveFileDialog.FileName, m_file_data);
		}
	}

	private void button3_Click(object sender, EventArgs e)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.CheckFileExists = true;
		openFileDialog.Multiselect = false;
		openFileDialog.Title = "字框参数文件选择";
		openFileDialog.Filter = "patameter Files|*.ini|ALL Files|*.*";
		openFileDialog.FilterIndex = 1;
		openFileDialog.RestoreDirectory = true;
		if (openFileDialog.ShowDialog() == DialogResult.OK && File.Exists(openFileDialog.FileName))
		{
			readPara(openFileDialog.FileName, ref m_file_data);
			getPara(m_file_data);
			m_file_data.cur.bUpdatePara = true;
		}
	}

	public void writePara(string filename, WorkData wd)
	{
		IniFile iniFile = null;
		iniFile = new IniFile(filename);
		iniFile.writeIni("letterShell", "iSideLineSel", wd.cal.let.iSideLineSel.ToString());
		iniFile.writeIni("letterShell", "bPrintDir", wd.cal.let.bPrintDir.ToString());
		iniFile.writeIni("letterShell", "dbHeightShell", wd.cal.let.dbHeightShell.ToString());
		iniFile.writeIni("letterShell", "dbWidthSide", wd.cal.let.dbWidthSide.ToString());
		iniFile.writeIni("letterShell", "dbHeightTop", wd.cal.let.dbHeightTop.ToString());
		iniFile.writeIni("letterShell", "dbHeightLow", wd.cal.let.dbHeightLow.ToString());
		iniFile.writeIni("letterShell", "dbHeightLayer", wd.cal.let.dbHeightLayer.ToString());
		iniFile.writeIni("letterShell", "dbOffsetPreSide", wd.cal.let.dbOffsetPreSide.ToString());
		iniFile.writeIni("letterShell", "iNumPreSide", wd.cal.let.iNumPreSide.ToString());
		iniFile.writeIni("letterShell", "dbWidthKnife", wd.cal.let.dbWidthKnife.ToString());
		iniFile.writeIni("letterShell", "dbThicknessOrigin", wd.cal.let.dbThicknessOrigin.ToString());
		iniFile.writeIni("letterShell", "dbThicknessCompensate", wd.cal.let.dbThicknessCompensate.ToString());
		iniFile.writeIni("letterShell", "iThichnessCount", wd.cal.let.iThichnessCount.ToString());
		iniFile.writeIni("letterShell", "dbThichnessHeight", wd.cal.let.dbThichnessHeight.ToString());
		iniFile.writeIni("letterShell", "dbThichnessOffset", wd.cal.let.dbThichnessOffset.ToString());
		iniFile.writeIni("letterShell", "dbHeightPin", wd.cal.let.dbHeightPin.ToString());
		iniFile.writeIni("letterShell", "dbWidthSidePin", wd.cal.let.dbWidthSidePin.ToString());
		iniFile.writeIni("letterShell", "sCurFileName", wd.cal.let.sCurFileName);
		iniFile.writeIni("colorControl", "iLayerNum", wd.cal.col.iLayerNum.ToString());
		iniFile.writeIni("colorControl", "dbLayerOffset", wd.cal.col.dbLayerOffset.ToString());
		iniFile.writeIni("colorControl", "dbLayerHeight[0]", wd.cal.col.dbLayerHeight[0].ToString());
		iniFile.writeIni("colorControl", "dbLayerHeight[1]", wd.cal.col.dbLayerHeight[1].ToString());
		iniFile.writeIni("colorControl", "dbLayerHeight[2]", wd.cal.col.dbLayerHeight[2].ToString());
		iniFile.writeIni("colorControl", "dbLayerHeight[3]", wd.cal.col.dbLayerHeight[3].ToString());
		iniFile.writeIni("colorControl", "dbLayerHeight[4]", wd.cal.col.dbLayerHeight[4].ToString());
		iniFile.writeIni("colorControl", "dbLayerHeight[5]", wd.cal.col.dbLayerHeight[5].ToString());
		iniFile.writeIni("colorControl", "dbLayerHeight[6]", wd.cal.col.dbLayerHeight[6].ToString());
		iniFile.writeIni("colorControl", "iLayerGlueNo[0]", wd.cal.col.iLayerGlueNo[0].ToString());
		iniFile.writeIni("colorControl", "iLayerGlueNo[1]", wd.cal.col.iLayerGlueNo[1].ToString());
		iniFile.writeIni("colorControl", "iLayerGlueNo[2]", wd.cal.col.iLayerGlueNo[2].ToString());
		iniFile.writeIni("colorControl", "iLayerGlueNo[3]", wd.cal.col.iLayerGlueNo[3].ToString());
		iniFile.writeIni("colorControl", "iLayerGlueNo[4]", wd.cal.col.iLayerGlueNo[4].ToString());
		iniFile.writeIni("colorControl", "iLayerGlueNo[5]", wd.cal.col.iLayerGlueNo[5].ToString());
		iniFile.writeIni("colorControl", "iLayerGlueNo[6]", wd.cal.col.iLayerGlueNo[6].ToString());
		iniFile.writeIni("colorControl", "bNozzleUsed", wd.cal.col.bNozzleUsed.ToString());
		iniFile.writeIni("colorControl", "dbNozzleOffset", wd.cal.col.dbNozzleOffset.ToString());
		iniFile.writeIni("colorControl", "iNozzleCount", wd.cal.col.iNozzleCount.ToString());
		iniFile.writeIni("colorControl", "iSpeed", wd.cal.col.iSpeed.ToString());
		iniFile.writeIni("colorControl", "dbGlueWidth", wd.cal.col.dbGlueWidth.ToString());
		iniFile.writeIni("footStep", "bUsed[0]", wd.cal.foo.bUsed[0].ToString());
		iniFile.writeIni("footStep", "bUsed[1]", wd.cal.foo.bUsed[1].ToString());
		iniFile.writeIni("footStep", "bUsed[2]", wd.cal.foo.bUsed[2].ToString());
		iniFile.writeIni("footStep", "bUsed[3]", wd.cal.foo.bUsed[3].ToString());
		iniFile.writeIni("footStep", "bUsed[4]", wd.cal.foo.bUsed[4].ToString());
		iniFile.writeIni("footStep", "bUsed[5]", wd.cal.foo.bUsed[5].ToString());
		iniFile.writeIni("footStep", "bUsed[6]", wd.cal.foo.bUsed[6].ToString());
		iniFile.writeIni("footStep", "dbPos[0]", wd.cal.foo.dbPos[0].ToString());
		iniFile.writeIni("footStep", "dbPos[1]", wd.cal.foo.dbPos[1].ToString());
		iniFile.writeIni("footStep", "dbPos[2]", wd.cal.foo.dbPos[2].ToString());
		iniFile.writeIni("footStep", "dbPos[3]", wd.cal.foo.dbPos[3].ToString());
		iniFile.writeIni("footStep", "dbPos[4]", wd.cal.foo.dbPos[4].ToString());
		iniFile.writeIni("footStep", "dbPos[5]", wd.cal.foo.dbPos[5].ToString());
		iniFile.writeIni("footStep", "dbPos[6]", wd.cal.foo.dbPos[6].ToString());
		iniFile.writeIni("footStep", "dbHeight[0]", wd.cal.foo.dbHeight[0].ToString());
		iniFile.writeIni("footStep", "dbHeight[1]", wd.cal.foo.dbHeight[1].ToString());
		iniFile.writeIni("footStep", "dbHeight[2]", wd.cal.foo.dbHeight[2].ToString());
		iniFile.writeIni("footStep", "dbHeight[3]", wd.cal.foo.dbHeight[3].ToString());
		iniFile.writeIni("footStep", "dbHeight[4]", wd.cal.foo.dbHeight[4].ToString());
		iniFile.writeIni("footStep", "dbHeight[5]", wd.cal.foo.dbHeight[5].ToString());
		iniFile.writeIni("footStep", "dbHeight[6]", wd.cal.foo.dbHeight[6].ToString());
		iniFile.writeIni("footStep", "dbWidth[0]", wd.cal.foo.dbWidth[0].ToString());
		iniFile.writeIni("footStep", "dbWidth[1]", wd.cal.foo.dbWidth[1].ToString());
		iniFile.writeIni("footStep", "dbWidth[2]", wd.cal.foo.dbWidth[2].ToString());
		iniFile.writeIni("footStep", "dbWidth[3]", wd.cal.foo.dbWidth[3].ToString());
		iniFile.writeIni("footStep", "dbWidth[4]", wd.cal.foo.dbWidth[4].ToString());
		iniFile.writeIni("footStep", "dbWidth[5]", wd.cal.foo.dbWidth[5].ToString());
		iniFile.writeIni("footStep", "dbWidth[6]", wd.cal.foo.dbWidth[6].ToString());
		iniFile.writeIni("footStep", "iSpeed", wd.cal.foo.iSpeed.ToString());
		iniFile.writeIni("footStep", "dbGlueOffsetXY", wd.cal.foo.dbGlueOffsetXY.ToString());
		iniFile.writeIni("footStep", "dbGlueWidth", wd.cal.foo.dbGlueWidth.ToString());
		iniFile.writeIni("footStep", "dbGlueThickness", wd.cal.foo.dbGlueThickness.ToString());
		iniFile.writeIni("preventCurl", "dbCurlWidth", wd.cal.pre.dbCurlWidth.ToString());
		iniFile.writeIni("preventCurl", "dbCurlPressureWidth", wd.cal.pre.dbCurlPressureWidth.ToString());
		iniFile.writeIni("preventCurl", "dbCurlGlueWidth", wd.cal.pre.dbCurlGlueWidth.ToString());
		iniFile.writeIni("preventCurl", "iSpeed", wd.cal.pre.iSpeed.ToString());
		iniFile.writeIni("preventCurl", "dbCurlHeight", wd.cal.pre.dbCurlHeight.ToString());
		iniFile.writeIni("preventCurl", "bCurlUsedOut", wd.cal.pre.bCurlUsedOut.ToString());
		iniFile.writeIni("preventCurl", "bCurlUsedIn", wd.cal.pre.bCurlUsedIn.ToString());
		iniFile.writeIni("preventCurl", "dbCurlLong", wd.cal.pre.dbCurlLong.ToString());
		iniFile.writeIni("preventCurl", "dbCurlGap", wd.cal.pre.dbCurlGap.ToString());
		iniFile.writeIni("surroundSide", "bUsedFlat", wd.cal.sur.bUsedFlat.ToString());
		iniFile.writeIni("surroundSide", "bUsedSharp", wd.cal.sur.bUsedSharp.ToString());
		iniFile.writeIni("surroundSide", "bOutside", wd.cal.sur.bOutside.ToString());
		iniFile.writeIni("surroundSide", "dbHeight1", wd.cal.sur.dbHeight1.ToString());
		iniFile.writeIni("surroundSide", "dbHeight2", wd.cal.sur.dbHeight2.ToString());
		iniFile.writeIni("surroundSide", "dbWidth", wd.cal.sur.dbWidth.ToString());
		iniFile.writeIni("surroundSide", "dbWtop", wd.cal.sur.dbWtop.ToString());
		iniFile.writeIni("surroundSide", "dbWbottom", wd.cal.sur.dbWbottom.ToString());
		iniFile.writeIni("surroundSide", "iSpeed", wd.cal.sur.iSpeed.ToString());
		iniFile.writeIni("surroundSide", "dbOffsetFlat", wd.cal.sur.dbOffsetFlat.ToString());
		iniFile.writeIni("surroundSide", "dbOffsetSharp", wd.cal.sur.dbOffsetSharp.ToString());
		iniFile.writeIni("surroundSide", "dbGlueWidth", wd.cal.sur.dbGlueWidth.ToString());
		iniFile.writeIni("surroundSide", "bUsedBoard", wd.cal.sur.bUsedBoard.ToString());
		iniFile.writeIni("surroundSide", "dbBoardPosX", wd.cal.sur.dbBoardPosX.ToString());
		iniFile.writeIni("surroundSide", "dbBoardPosY", wd.cal.sur.dbBoardPosY.ToString());
		iniFile.writeIni("surroundSide", "dbBoardHeight", wd.cal.sur.dbBoardHeight.ToString());
		iniFile.writeIni("bottomFill", "bUsed", wd.cal.bot.bUsed.ToString());
		iniFile.writeIni("bottomFill", "bBottUsed", wd.cal.bot.bBottUsed.ToString());
		iniFile.writeIni("bottomFill", "bGridUsed", wd.cal.bot.bGridUsed.ToString());
		iniFile.writeIni("bottomFill", "dbHeight", wd.cal.bot.dbHeight.ToString());
		iniFile.writeIni("bottomFill", "dbDistance", wd.cal.bot.dbDistance.ToString());
		iniFile.writeIni("bottomFill", "iType", wd.cal.bot.iType.ToString());
		iniFile.writeIni("bottomFill", "dbGlueWidth", wd.cal.bot.dbGlueWidth.ToString());
		iniFile.writeIni("bottomFill", "iSpeed", wd.cal.bot.iSpeed.ToString());
		iniFile.writeIni("bottomFill", "iExtruder", wd.cal.bot.iExtruder.ToString());
		iniFile.writeIni("bottomFill", "dbInWidth", wd.cal.bot.dbInWidth.ToString());
		iniFile.writeIni("bottomFill", "dbHeight2", wd.cal.bot.dbHeight2.ToString());
		iniFile.writeIni("bottomFill", "dbDistance2", wd.cal.bot.dbDistance2.ToString());
		iniFile.writeIni("bottomFill", "iType2", wd.cal.bot.iType2.ToString());
		iniFile.writeIni("bottomFill", "dbGlueWidth2", wd.cal.bot.dbGlueWidth2.ToString());
		iniFile.writeIni("bottomFill", "iSpeed2", wd.cal.bot.iSpeed2.ToString());
		iniFile.writeIni("bottomFill", "iExtruder2", wd.cal.bot.iExtruder2.ToString());
		iniFile.writeIni("bottomFill", "dbInWidth2", wd.cal.bot.dbInWidth2.ToString());
		iniFile.writeIni("panelFill", "bUsedFlower", wd.cal.pan.bUsedFlower.ToString());
		iniFile.writeIni("panelFill", "bUsedFill", wd.cal.pan.bUsedFill.ToString());
		iniFile.writeIni("panelFill", "bLineSide", wd.cal.pan.bLineSide.ToString());
		iniFile.writeIni("panelFill", "dbHeight", wd.cal.pan.dbHeight.ToString());
		iniFile.writeIni("panelFill", "dbWidth", wd.cal.pan.dbWidth.ToString());
		iniFile.writeIni("panelFill", "dbThickBot", wd.cal.pan.dbThickBot.ToString());
		iniFile.writeIni("panelFill", "iSpeed", wd.cal.pan.iSpeed.ToString());
		iniFile.writeIni("panelFill", "dbGlueWidth", wd.cal.pan.dbGlueWidth.ToString());
		iniFile.writeIni("panelFill", "iExtruder", wd.cal.pan.iExtruder.ToString());
		iniFile.writeIni("baseplateGet", "bUsed[0]", wd.cal.bas.bUsed[0].ToString());
		iniFile.writeIni("baseplateGet", "bOutside[0]", wd.cal.bas.bOutside[0].ToString());
		iniFile.writeIni("baseplateGet", "dbAlignment[0]", wd.cal.bas.dbAlignment[0].ToString());
		iniFile.writeIni("baseplateGet", "strCurPathBasplate[0]", wd.cal.bas.strCurPathBasplate[0].ToString());
		iniFile.writeIni("baseplateGet", "bUsed[1]", wd.cal.bas.bUsed[1].ToString());
		iniFile.writeIni("baseplateGet", "bOutside[1]", wd.cal.bas.bOutside[1].ToString());
		iniFile.writeIni("baseplateGet", "dbAlignment[1]", wd.cal.bas.dbAlignment[1].ToString());
		iniFile.writeIni("baseplateGet", "strCurPathBasplate[1]", wd.cal.bas.strCurPathBasplate[1].ToString());
		iniFile.writeIni("connectWord", "bUsed", wd.cal.con.bUsed.ToString());
		iniFile.writeIni("connectWord", "bType", wd.cal.con.bType.ToString());
		iniFile.writeIni("connectWord", "dbWidth", wd.cal.con.dbWidth.ToString());
		iniFile.writeIni("connectWord", "dbHeight", wd.cal.con.dbHeight.ToString());
		iniFile.writeIni("connectWord", "dbHeightLow", wd.cal.con.dbHeightLow.ToString());
		iniFile.writeIni("connectWord", "dbOffsetSupport", wd.cal.con.dbOffsetSupport.ToString());
		iniFile.writeIni("connectWord", "dbRow", wd.cal.con.dbRow.ToString());
		iniFile.writeIni("printf3D_base", "strCurFilePath", wd.pri.pri.strCurFilePath.ToString());
		iniFile.writeIni("printf3D_base", "iSpeedWork", wd.pri.pri.iSpeedWork.ToString());
		iniFile.writeIni("printf3D_base", "iSpeedZ", wd.pri.pri.iSpeedZ.ToString());
		iniFile.writeIni("printf3D_base", "iSpeedGlueAhead", wd.pri.pri.iSpeedGlueAhead.ToString());
		iniFile.writeIni("printf3D_base", "iSpeedGlueBack", wd.pri.pri.iSpeedGlueBack.ToString());
		iniFile.writeIni("printf3D_base", "iSpeedFirstLayer", wd.pri.pri.iSpeedFirstLayer.ToString());
		iniFile.writeIni("printf3D_base", "dbDisClear", wd.pri.pri.dbDisClear.ToString());
		iniFile.writeIni("printf3D_base", "iSpeedIdle", wd.pri.pri.iSpeedIdle.ToString());
		iniFile.writeIni("printf3D_base", "dbHeightIdle", wd.pri.pri.dbHeightIdle.ToString());
		iniFile.writeIni("printf3D_base", "dbHeightIdleSta", wd.pri.pri.dbHeightIdleSta.ToString());
		iniFile.writeIni("printf3D_base", "dbDisIdle", wd.pri.pri.dbDisIdle.ToString());
		iniFile.writeIni("printf3D_base", "dbEndPosGluePoint", wd.pri.pri.dbEndPosGluePoint.ToString());
		iniFile.writeIni("printf3D_base", "iT0", wd.pri.pri.iT0.ToString());
		iniFile.writeIni("printf3D_base", "iT1", wd.pri.pri.iT1.ToString());
		iniFile.writeIni("printf3D_base", "bHeadTear", wd.pri.pri.bHeadTear.ToString());
		iniFile.writeIni("printf3D_base", "bNonPullback", wd.pri.pri.bNonPullback.ToString());
		iniFile.writeIni("printf3D_base", "dbDisEarlyOff", wd.pri.pri.dbDisEarlyOff.ToString());
		iniFile.writeIni("printf3D_base", "iMachineSel", wd.pri.pri.iMachineSel.ToString());
		iniFile.writeIni("gluePara", "dbStuffWidth", wd.pri.glu.dbStuffWidth.ToString());
		iniFile.writeIni("gluePara", "dbDisGlueBack", wd.pri.glu.dbDisGlueBack.ToString());
		iniFile.writeIni("gluePara", "dbCompensateNear[0]", wd.pri.glu.dbCompensateNear[0].ToString());
		iniFile.writeIni("gluePara", "dbCompensateFar[0]", wd.pri.glu.dbCompensateFar[0].ToString());
		iniFile.writeIni("gluePara", "dbCompensateDis[0]", wd.pri.glu.dbCompensateDis[0].ToString());
		iniFile.writeIni("gluePara", "dbCompensateNear[1]", wd.pri.glu.dbCompensateNear[1].ToString());
		iniFile.writeIni("gluePara", "dbCompensateFar[1]", wd.pri.glu.dbCompensateFar[1].ToString());
		iniFile.writeIni("gluePara", "dbCompensateDis[1]", wd.pri.glu.dbCompensateDis[1].ToString());
		iniFile.writeIni("gluePara", "dbCompensateNear[2]", wd.pri.glu.dbCompensateNear[2].ToString());
		iniFile.writeIni("gluePara", "dbCompensateFar[2]", wd.pri.glu.dbCompensateFar[2].ToString());
		iniFile.writeIni("gluePara", "dbCompensateDis[2]", wd.pri.glu.dbCompensateDis[2].ToString());
		iniFile.writeIni("gluePara", "iSpeedColorSwitch", wd.pri.glu.iSpeedColorSwitch.ToString());
		iniFile.writeIni("gluePara", "iSpeedColorBack", wd.pri.glu.iSpeedColorBack.ToString());
		iniFile.writeIni("gluePara", "dbDisColorBack", wd.pri.glu.dbDisColorBack.ToString());
		iniFile.writeIni("gluePara", "dbCompensateColor", wd.pri.glu.dbCompensateColor.ToString());
		iniFile.writeIni("gluePara", "dbPointGap", wd.pri.glu.dbPointGap.ToString());
		iniFile.existINIFile();
	}

	public void readPara(string filename, ref WorkData wd)
	{
		try
		{
			if (!File.Exists(filename))
			{
				return;
			}
			IniFile iniFile = new IniFile(filename);
			wd.cal.let.iSideLineSel = Convert.ToInt32(iniFile.readIni("letterShell", "iSideLineSel"));
			wd.cal.let.bPrintDir = Convert.ToBoolean(iniFile.readIni("letterShell", "bPrintDir"));
			wd.cal.let.dbHeightShell = Convert.ToDouble(iniFile.readIni("letterShell", "dbHeightShell"));
			wd.cal.let.dbWidthSide = Convert.ToDouble(iniFile.readIni("letterShell", "dbWidthSide"));
			wd.cal.let.dbHeightTop = Convert.ToDouble(iniFile.readIni("letterShell", "dbHeightTop"));
			wd.cal.let.dbHeightLow = Convert.ToDouble(iniFile.readIni("letterShell", "dbHeightLow"));
			wd.cal.let.dbHeightLayer = Convert.ToDouble(iniFile.readIni("letterShell", "dbHeightLayer"));
			wd.cal.let.dbOffsetPreSide = Convert.ToDouble(iniFile.readIni("letterShell", "dbOffsetPreSide"));
			wd.cal.let.iNumPreSide = Convert.ToInt32(iniFile.readIni("letterShell", "iNumPreSide"));
			wd.cal.let.dbWidthKnife = Convert.ToDouble(iniFile.readIni("letterShell", "dbWidthKnife"));
			wd.cal.let.dbThicknessOrigin = Convert.ToDouble(iniFile.readIni("letterShell", "dbThicknessOrigin"));
			wd.cal.let.dbThicknessCompensate = Convert.ToDouble(iniFile.readIni("letterShell", "dbThicknessCompensate"));
			wd.cal.let.iThichnessCount = Convert.ToInt32(iniFile.readIni("letterShell", "iThichnessCount"));
			wd.cal.let.dbThichnessHeight = Convert.ToDouble(iniFile.readIni("letterShell", "dbThichnessHeight"));
			wd.cal.let.dbThichnessOffset = Convert.ToDouble(iniFile.readIni("letterShell", "dbThichnessOffset"));
			wd.cal.let.dbHeightPin = Convert.ToDouble(iniFile.readIni("letterShell", "dbHeightPin"));
			wd.cal.let.dbWidthSidePin = Convert.ToDouble(iniFile.readIni("letterShell", "dbWidthSidePin"));
			wd.cal.let.sCurFileName = Convert.ToString(iniFile.readIni("letterShell", "sCurFileName"));
			wd.cal.col.iLayerNum = Convert.ToInt32(iniFile.readIni("colorControl", "iLayerNum"));
			wd.cal.col.dbLayerOffset = Convert.ToDouble(iniFile.readIni("colorControl", "dbLayerOffset"));
			wd.cal.col.dbLayerHeight[0] = Convert.ToDouble(iniFile.readIni("colorControl", "dbLayerHeight[0]"));
			wd.cal.col.dbLayerHeight[1] = Convert.ToDouble(iniFile.readIni("colorControl", "dbLayerHeight[1]"));
			wd.cal.col.dbLayerHeight[2] = Convert.ToDouble(iniFile.readIni("colorControl", "dbLayerHeight[2]"));
			wd.cal.col.dbLayerHeight[3] = Convert.ToDouble(iniFile.readIni("colorControl", "dbLayerHeight[3]"));
			wd.cal.col.dbLayerHeight[4] = Convert.ToDouble(iniFile.readIni("colorControl", "dbLayerHeight[4]"));
			wd.cal.col.dbLayerHeight[5] = Convert.ToDouble(iniFile.readIni("colorControl", "dbLayerHeight[5]"));
			wd.cal.col.dbLayerHeight[6] = Convert.ToDouble(iniFile.readIni("colorControl", "dbLayerHeight[6]"));
			wd.cal.col.iLayerGlueNo[0] = Convert.ToInt32(iniFile.readIni("colorControl", "iLayerGlueNo[0]"));
			wd.cal.col.iLayerGlueNo[1] = Convert.ToInt32(iniFile.readIni("colorControl", "iLayerGlueNo[1]"));
			wd.cal.col.iLayerGlueNo[2] = Convert.ToInt32(iniFile.readIni("colorControl", "iLayerGlueNo[2]"));
			wd.cal.col.iLayerGlueNo[3] = Convert.ToInt32(iniFile.readIni("colorControl", "iLayerGlueNo[3]"));
			wd.cal.col.iLayerGlueNo[4] = Convert.ToInt32(iniFile.readIni("colorControl", "iLayerGlueNo[4]"));
			wd.cal.col.iLayerGlueNo[5] = Convert.ToInt32(iniFile.readIni("colorControl", "iLayerGlueNo[5]"));
			wd.cal.col.iLayerGlueNo[6] = Convert.ToInt32(iniFile.readIni("colorControl", "iLayerGlueNo[6]"));
			for (int i = 0; i < 7; i++)
			{
				if (wd.cal.col.iLayerGlueNo[i] < 1 || wd.cal.col.iLayerGlueNo[i] > 8)
				{
					wd.cal.col.iLayerGlueNo[i] = 1;
				}
			}
			wd.cal.col.bNozzleUsed = Convert.ToBoolean(iniFile.readIni("colorControl", "bNozzleUsed"));
			wd.cal.col.dbNozzleOffset = Convert.ToDouble(iniFile.readIni("colorControl", "dbNozzleOffset"));
			wd.cal.col.iNozzleCount = Convert.ToInt32(iniFile.readIni("colorControl", "iNozzleCount"));
			wd.cal.col.iSpeed = Convert.ToInt32(iniFile.readIni("colorControl", "iSpeed"));
			wd.cal.col.dbGlueWidth = Convert.ToDouble(iniFile.readIni("colorControl", "dbGlueWidth"));
			wd.cal.foo.bUsed[0] = Convert.ToBoolean(iniFile.readIni("footStep", "bUsed[0]"));
			wd.cal.foo.bUsed[1] = Convert.ToBoolean(iniFile.readIni("footStep", "bUsed[1]"));
			wd.cal.foo.bUsed[2] = Convert.ToBoolean(iniFile.readIni("footStep", "bUsed[2]"));
			wd.cal.foo.bUsed[3] = Convert.ToBoolean(iniFile.readIni("footStep", "bUsed[3]"));
			wd.cal.foo.bUsed[4] = Convert.ToBoolean(iniFile.readIni("footStep", "bUsed[4]"));
			wd.cal.foo.bUsed[5] = Convert.ToBoolean(iniFile.readIni("footStep", "bUsed[5]"));
			wd.cal.foo.bUsed[6] = Convert.ToBoolean(iniFile.readIni("footStep", "bUsed[6]"));
			wd.cal.foo.dbPos[0] = Convert.ToDouble(iniFile.readIni("footStep", "dbPos[0]"));
			wd.cal.foo.dbPos[1] = Convert.ToDouble(iniFile.readIni("footStep", "dbPos[1]"));
			wd.cal.foo.dbPos[2] = Convert.ToDouble(iniFile.readIni("footStep", "dbPos[2]"));
			wd.cal.foo.dbPos[3] = Convert.ToDouble(iniFile.readIni("footStep", "dbPos[3]"));
			wd.cal.foo.dbPos[4] = Convert.ToDouble(iniFile.readIni("footStep", "dbPos[4]"));
			wd.cal.foo.dbPos[5] = Convert.ToDouble(iniFile.readIni("footStep", "dbPos[5]"));
			wd.cal.foo.dbPos[6] = Convert.ToDouble(iniFile.readIni("footStep", "dbPos[6]"));
			wd.cal.foo.dbHeight[0] = Convert.ToDouble(iniFile.readIni("footStep", "dbHeight[0]"));
			wd.cal.foo.dbHeight[1] = Convert.ToDouble(iniFile.readIni("footStep", "dbHeight[1]"));
			wd.cal.foo.dbHeight[2] = Convert.ToDouble(iniFile.readIni("footStep", "dbHeight[2]"));
			wd.cal.foo.dbHeight[3] = Convert.ToDouble(iniFile.readIni("footStep", "dbHeight[3]"));
			wd.cal.foo.dbHeight[4] = Convert.ToDouble(iniFile.readIni("footStep", "dbHeight[4]"));
			wd.cal.foo.dbHeight[5] = Convert.ToDouble(iniFile.readIni("footStep", "dbHeight[5]"));
			wd.cal.foo.dbHeight[6] = Convert.ToDouble(iniFile.readIni("footStep", "dbHeight[6]"));
			wd.cal.foo.dbWidth[0] = Convert.ToDouble(iniFile.readIni("footStep", "dbWidth[0]"));
			wd.cal.foo.dbWidth[1] = Convert.ToDouble(iniFile.readIni("footStep", "dbWidth[1]"));
			wd.cal.foo.dbWidth[2] = Convert.ToDouble(iniFile.readIni("footStep", "dbWidth[2]"));
			wd.cal.foo.dbWidth[3] = Convert.ToDouble(iniFile.readIni("footStep", "dbWidth[3]"));
			wd.cal.foo.dbWidth[4] = Convert.ToDouble(iniFile.readIni("footStep", "dbWidth[4]"));
			wd.cal.foo.dbWidth[5] = Convert.ToDouble(iniFile.readIni("footStep", "dbWidth[5]"));
			wd.cal.foo.dbWidth[6] = Convert.ToDouble(iniFile.readIni("footStep", "dbWidth[6]"));
			wd.cal.foo.iSpeed = Convert.ToInt32(iniFile.readIni("footStep", "iSpeed"));
			wd.cal.foo.dbGlueOffsetXY = Convert.ToDouble(iniFile.readIni("footStep", "dbGlueOffsetXY"));
			wd.cal.foo.dbGlueWidth = Convert.ToDouble(iniFile.readIni("footStep", "dbGlueWidth"));
			wd.cal.foo.dbGlueThickness = Convert.ToDouble(iniFile.readIni("footStep", "dbGlueThickness"));
			wd.cal.pre.dbCurlWidth = Convert.ToDouble(iniFile.readIni("preventCurl", "dbCurlWidth"));
			wd.cal.pre.dbCurlPressureWidth = Convert.ToDouble(iniFile.readIni("preventCurl", "dbCurlPressureWidth"));
			wd.cal.pre.dbCurlGlueWidth = Convert.ToDouble(iniFile.readIni("preventCurl", "dbCurlGlueWidth"));
			wd.cal.pre.iSpeed = Convert.ToInt32(iniFile.readIni("preventCurl", "iSpeed"));
			wd.cal.pre.dbCurlHeight = Convert.ToDouble(iniFile.readIni("preventCurl", "dbCurlHeight"));
			wd.cal.pre.bCurlUsedOut = Convert.ToBoolean(iniFile.readIni("preventCurl", "bCurlUsedOut"));
			wd.cal.pre.bCurlUsedIn = Convert.ToBoolean(iniFile.readIni("preventCurl", "bCurlUsedIn"));
			wd.cal.pre.dbCurlLong = Convert.ToDouble(iniFile.readIni("preventCurl", "dbCurlLong"));
			wd.cal.pre.dbCurlGap = Convert.ToDouble(iniFile.readIni("preventCurl", "dbCurlGap"));
			wd.cal.sur.bUsedFlat = Convert.ToBoolean(iniFile.readIni("surroundSide", "bUsedFlat"));
			wd.cal.sur.bUsedSharp = Convert.ToBoolean(iniFile.readIni("surroundSide", "bUsedSharp"));
			wd.cal.sur.bOutside = Convert.ToBoolean(iniFile.readIni("surroundSide", "bOutside"));
			wd.cal.sur.dbHeight1 = Convert.ToDouble(iniFile.readIni("surroundSide", "dbHeight1"));
			wd.cal.sur.dbHeight2 = Convert.ToDouble(iniFile.readIni("surroundSide", "dbHeight2"));
			wd.cal.sur.dbWidth = Convert.ToDouble(iniFile.readIni("surroundSide", "dbWidth"));
			wd.cal.sur.dbWtop = Convert.ToDouble(iniFile.readIni("surroundSide", "dbWtop"));
			wd.cal.sur.dbWbottom = Convert.ToDouble(iniFile.readIni("surroundSide", "dbWbottom"));
			wd.cal.sur.iSpeed = Convert.ToInt32(iniFile.readIni("surroundSide", "iSpeed"));
			wd.cal.sur.dbOffsetFlat = Convert.ToDouble(iniFile.readIni("surroundSide", "dbOffsetFlat"));
			wd.cal.sur.dbOffsetSharp = Convert.ToDouble(iniFile.readIni("surroundSide", "dbOffsetSharp"));
			wd.cal.sur.dbGlueWidth = Convert.ToDouble(iniFile.readIni("surroundSide", "dbGlueWidth"));
			wd.cal.sur.bUsedBoard = Convert.ToBoolean(iniFile.readIni("surroundSide", "bUsedBoard"));
			wd.cal.sur.dbBoardPosX = Convert.ToDouble(iniFile.readIni("surroundSide", "dbBoardPosX"));
			wd.cal.sur.dbBoardPosY = Convert.ToDouble(iniFile.readIni("surroundSide", "dbBoardPosY"));
			wd.cal.sur.dbBoardHeight = Convert.ToDouble(iniFile.readIni("surroundSide", "dbBoardHeight"));
			wd.cal.bot.bUsed = Convert.ToBoolean(iniFile.readIni("bottomFill", "bUsed"));
			wd.cal.bot.bBottUsed = Convert.ToBoolean(iniFile.readIni("bottomFill", "bBottUsed"));
			wd.cal.bot.bGridUsed = Convert.ToBoolean(iniFile.readIni("bottomFill", "bGridUsed"));
			wd.cal.bot.dbHeight = Convert.ToDouble(iniFile.readIni("bottomFill", "dbHeight"));
			wd.cal.bot.dbDistance = Convert.ToDouble(iniFile.readIni("bottomFill", "dbDistance"));
			wd.cal.bot.iType = Convert.ToInt32(iniFile.readIni("bottomFill", "iType"));
			wd.cal.bot.dbGlueWidth = Convert.ToDouble(iniFile.readIni("bottomFill", "dbGlueWidth"));
			wd.cal.bot.iSpeed = Convert.ToInt32(iniFile.readIni("bottomFill", "iSpeed"));
			wd.cal.bot.iExtruder = Convert.ToInt32(iniFile.readIni("bottomFill", "iExtruder"));
			wd.cal.bot.dbInWidth = Convert.ToDouble(iniFile.readIni("bottomFill", "dbInWidth"));
			wd.cal.bot.dbHeight2 = Convert.ToDouble(iniFile.readIni("bottomFill", "dbHeight2"));
			wd.cal.bot.dbDistance2 = Convert.ToDouble(iniFile.readIni("bottomFill", "dbDistance2"));
			wd.cal.bot.iType2 = Convert.ToInt32(iniFile.readIni("bottomFill", "iType2"));
			wd.cal.bot.dbGlueWidth2 = Convert.ToDouble(iniFile.readIni("bottomFill", "dbGlueWidth2"));
			wd.cal.bot.iSpeed2 = Convert.ToInt32(iniFile.readIni("bottomFill", "iSpeed2"));
			wd.cal.bot.iExtruder2 = Convert.ToInt32(iniFile.readIni("bottomFill", "iExtruder2"));
			wd.cal.bot.dbInWidth2 = Convert.ToDouble(iniFile.readIni("bottomFill", "dbInWidth2"));
			wd.cal.pan.bUsedFlower = Convert.ToBoolean(iniFile.readIni("panelFill", "bUsedFlower"));
			wd.cal.pan.bUsedFill = Convert.ToBoolean(iniFile.readIni("panelFill", "bUsedFill"));
			wd.cal.pan.bLineSide = Convert.ToBoolean(iniFile.readIni("panelFill", "bLineSide"));
			wd.cal.pan.dbHeight = Convert.ToDouble(iniFile.readIni("panelFill", "dbHeight"));
			wd.cal.pan.dbWidth = Convert.ToDouble(iniFile.readIni("panelFill", "dbWidth"));
			wd.cal.pan.dbThickBot = Convert.ToDouble(iniFile.readIni("panelFill", "dbThickBot"));
			wd.cal.pan.iSpeed = Convert.ToInt32(iniFile.readIni("panelFill", "iSpeed"));
			wd.cal.pan.dbGlueWidth = Convert.ToDouble(iniFile.readIni("panelFill", "dbGlueWidth"));
			wd.cal.pan.iExtruder = Convert.ToInt32(iniFile.readIni("panelFill", "iExtruder"));
			wd.cal.bas.bUsed[0] = Convert.ToBoolean(iniFile.readIni("baseplateGet", "bUsed[0]"));
			wd.cal.bas.bOutside[0] = Convert.ToBoolean(iniFile.readIni("baseplateGet", "bOutside[0]"));
			wd.cal.bas.dbAlignment[0] = Convert.ToDouble(iniFile.readIni("baseplateGet", "dbAlignment[0]"));
			wd.cal.bas.strCurPathBasplate[0] = Convert.ToString(iniFile.readIni("baseplateGet", "strCurPathBasplate[0]"));
			wd.cal.bas.bUsed[1] = Convert.ToBoolean(iniFile.readIni("baseplateGet", "bUsed[1]"));
			wd.cal.bas.bOutside[1] = Convert.ToBoolean(iniFile.readIni("baseplateGet", "bOutside[1]"));
			wd.cal.bas.dbAlignment[1] = Convert.ToDouble(iniFile.readIni("baseplateGet", "dbAlignment[1]"));
			wd.cal.bas.strCurPathBasplate[1] = Convert.ToString(iniFile.readIni("baseplateGet", "strCurPathBasplate[1]"));
			wd.cal.con.bUsed = Convert.ToBoolean(iniFile.readIni("connectWord", "bUsed"));
			wd.cal.con.bType = Convert.ToBoolean(iniFile.readIni("connectWord", "bType"));
			wd.cal.con.dbWidth = Convert.ToDouble(iniFile.readIni("connectWord", "dbWidth"));
			wd.cal.con.dbHeight = Convert.ToDouble(iniFile.readIni("connectWord", "dbHeight"));
			wd.cal.con.dbHeightLow = Convert.ToDouble(iniFile.readIni("connectWord", "dbHeightLow"));
			wd.cal.con.dbOffsetSupport = Convert.ToDouble(iniFile.readIni("connectWord", "dbOffsetSupport"));
			wd.cal.con.dbRow = Convert.ToDouble(iniFile.readIni("connectWord", "dbRow"));
			wd.pri.pri.strCurFilePath = Convert.ToString(iniFile.readIni("printf3D_base", "strCurFilePath"));
			wd.pri.pri.iSpeedWork = Convert.ToInt32(iniFile.readIni("printf3D_base", "iSpeedWork"));
			wd.pri.pri.iSpeedZ = Convert.ToInt32(iniFile.readIni("printf3D_base", "iSpeedZ"));
			wd.pri.pri.iSpeedGlueAhead = Convert.ToInt32(iniFile.readIni("printf3D_base", "iSpeedGlueAhead"));
			wd.pri.pri.iSpeedGlueBack = Convert.ToInt32(iniFile.readIni("printf3D_base", "iSpeedGlueBack"));
			wd.pri.pri.iSpeedFirstLayer = Convert.ToInt32(iniFile.readIni("printf3D_base", "iSpeedFirstLayer"));
			wd.pri.pri.dbDisClear = Convert.ToDouble(iniFile.readIni("printf3D_base", "dbDisClear"));
			wd.pri.pri.iSpeedIdle = Convert.ToInt32(iniFile.readIni("printf3D_base", "iSpeedIdle"));
			wd.pri.pri.dbHeightIdle = Convert.ToDouble(iniFile.readIni("printf3D_base", "dbHeightIdle"));
			wd.pri.pri.dbHeightIdleSta = Convert.ToDouble(iniFile.readIni("printf3D_base", "dbHeightIdleSta"));
			wd.pri.pri.dbDisIdle = Convert.ToDouble(iniFile.readIni("printf3D_base", "dbDisIdle"));
			wd.pri.pri.dbEndPosGluePoint = Convert.ToDouble(iniFile.readIni("printf3D_base", "dbEndPosGluePoint"));
			wd.pri.pri.iT0 = Convert.ToInt32(iniFile.readIni("printf3D_base", "iT0"));
			wd.pri.pri.iT1 = Convert.ToInt32(iniFile.readIni("printf3D_base", "iT1"));
			wd.pri.pri.bHeadTear = Convert.ToBoolean(iniFile.readIni("printf3D_base", "bHeadTear"));
			wd.pri.pri.bNonPullback = Convert.ToBoolean(iniFile.readIni("printf3D_base", "bNonPullback"));
			wd.pri.pri.dbDisEarlyOff = Convert.ToDouble(iniFile.readIni("printf3D_base", "dbDisEarlyOff"));
			wd.pri.pri.iMachineSel = Convert.ToInt32(iniFile.readIni("printf3D_base", "iMachineSel"));
			wd.pri.glu.dbStuffWidth = Convert.ToDouble(iniFile.readIni("gluePara", "dbStuffWidth"));
			wd.pri.glu.dbDisGlueBack = Convert.ToDouble(iniFile.readIni("gluePara", "dbDisGlueBack"));
			wd.pri.glu.dbCompensateNear[0] = Convert.ToDouble(iniFile.readIni("gluePara", "dbCompensateNear[0]"));
			wd.pri.glu.dbCompensateFar[0] = Convert.ToDouble(iniFile.readIni("gluePara", "dbCompensateFar[0]"));
			wd.pri.glu.dbCompensateDis[0] = Convert.ToDouble(iniFile.readIni("gluePara", "dbCompensateDis[0]"));
			wd.pri.glu.dbCompensateNear[1] = Convert.ToDouble(iniFile.readIni("gluePara", "dbCompensateNear[1]"));
			wd.pri.glu.dbCompensateFar[1] = Convert.ToDouble(iniFile.readIni("gluePara", "dbCompensateFar[1]"));
			wd.pri.glu.dbCompensateDis[1] = Convert.ToDouble(iniFile.readIni("gluePara", "dbCompensateDis[1]"));
			wd.pri.glu.dbCompensateNear[2] = Convert.ToDouble(iniFile.readIni("gluePara", "dbCompensateNear[2]"));
			wd.pri.glu.dbCompensateFar[2] = Convert.ToDouble(iniFile.readIni("gluePara", "dbCompensateFar[2]"));
			wd.pri.glu.dbCompensateDis[2] = Convert.ToDouble(iniFile.readIni("gluePara", "dbCompensateDis[2]"));
			wd.pri.glu.iSpeedColorSwitch = Convert.ToInt32(iniFile.readIni("gluePara", "iSpeedColorSwitch"));
			wd.pri.glu.iSpeedColorBack = Convert.ToInt32(iniFile.readIni("gluePara", "iSpeedColorBack"));
			wd.pri.glu.dbDisColorBack = Convert.ToDouble(iniFile.readIni("gluePara", "dbDisColorBack"));
			wd.pri.glu.dbCompensateColor = Convert.ToDouble(iniFile.readIni("gluePara", "dbCompensateColor"));
			wd.pri.glu.dbPointGap = Convert.ToDouble(iniFile.readIni("gluePara", "dbPointGap"));
		}
		catch (Exception)
		{
		}
	}

	public void copyPara(WorkData wd_src, WorkData wd_des)
	{
		wd_des.cal.let.iSideLineSel = wd_src.cal.let.iSideLineSel;
		wd_des.cal.let.bPrintDir = wd_src.cal.let.bPrintDir;
		wd_des.cal.let.dbHeightShell = wd_src.cal.let.dbHeightShell;
		wd_des.cal.let.dbWidthSide = wd_src.cal.let.dbWidthSide;
		wd_des.cal.let.dbHeightTop = wd_src.cal.let.dbHeightTop;
		wd_des.cal.let.dbHeightLow = wd_src.cal.let.dbHeightLow;
		wd_des.cal.let.dbHeightLayer = wd_src.cal.let.dbHeightLayer;
		wd_des.cal.let.dbOffsetPreSide = wd_src.cal.let.dbOffsetPreSide;
		wd_des.cal.let.iNumPreSide = wd_src.cal.let.iNumPreSide;
		wd_des.cal.let.dbWidthKnife = wd_src.cal.let.dbWidthKnife;
		wd_des.cal.let.dbThicknessOrigin = wd_src.cal.let.dbThicknessOrigin;
		wd_des.cal.let.dbThicknessCompensate = wd_src.cal.let.dbThicknessCompensate;
		wd_des.cal.let.iThichnessCount = wd_src.cal.let.iThichnessCount;
		wd_des.cal.let.dbThichnessHeight = wd_src.cal.let.dbThichnessHeight;
		wd_des.cal.let.dbThichnessOffset = wd_src.cal.let.dbThichnessOffset;
		wd_des.cal.let.dbHeightPin = wd_src.cal.let.dbHeightPin;
		wd_des.cal.let.dbWidthSidePin = wd_src.cal.let.dbWidthSidePin;
		wd_des.cal.let.sCurFileName = wd_src.cal.let.sCurFileName;
		wd_des.cal.col.iLayerNum = wd_src.cal.col.iLayerNum;
		wd_des.cal.col.dbLayerOffset = wd_src.cal.col.dbLayerOffset;
		wd_des.cal.col.dbLayerHeight[0] = wd_src.cal.col.dbLayerHeight[0];
		wd_des.cal.col.dbLayerHeight[1] = wd_src.cal.col.dbLayerHeight[1];
		wd_des.cal.col.dbLayerHeight[2] = wd_src.cal.col.dbLayerHeight[2];
		wd_des.cal.col.dbLayerHeight[3] = wd_src.cal.col.dbLayerHeight[3];
		wd_des.cal.col.dbLayerHeight[4] = wd_src.cal.col.dbLayerHeight[4];
		wd_des.cal.col.dbLayerHeight[5] = wd_src.cal.col.dbLayerHeight[5];
		wd_des.cal.col.dbLayerHeight[6] = wd_src.cal.col.dbLayerHeight[6];
		wd_des.cal.col.iLayerGlueNo[0] = wd_src.cal.col.iLayerGlueNo[0];
		wd_des.cal.col.iLayerGlueNo[1] = wd_src.cal.col.iLayerGlueNo[1];
		wd_des.cal.col.iLayerGlueNo[2] = wd_src.cal.col.iLayerGlueNo[2];
		wd_des.cal.col.iLayerGlueNo[3] = wd_src.cal.col.iLayerGlueNo[3];
		wd_des.cal.col.iLayerGlueNo[4] = wd_src.cal.col.iLayerGlueNo[4];
		wd_des.cal.col.iLayerGlueNo[5] = wd_src.cal.col.iLayerGlueNo[5];
		wd_des.cal.col.iLayerGlueNo[6] = wd_src.cal.col.iLayerGlueNo[6];
		wd_des.cal.col.bNozzleUsed = wd_src.cal.col.bNozzleUsed;
		wd_des.cal.col.dbNozzleOffset = wd_src.cal.col.dbNozzleOffset;
		wd_des.cal.col.iNozzleCount = wd_src.cal.col.iNozzleCount;
		wd_des.cal.col.iSpeed = wd_src.cal.col.iSpeed;
		wd_des.cal.col.dbGlueWidth = wd_src.cal.col.dbGlueWidth;
		for (int i = 0; i < 7; i++)
		{
			wd_des.cal.foo.bUsed[i] = wd_src.cal.foo.bUsed[i];
			wd_des.cal.foo.dbPos[i] = wd_src.cal.foo.dbPos[i];
			wd_des.cal.foo.dbHeight[i] = wd_src.cal.foo.dbHeight[i];
			wd_des.cal.foo.dbWidth[i] = wd_src.cal.foo.dbWidth[i];
		}
		wd_des.cal.foo.iSpeed = wd_src.cal.foo.iSpeed;
		wd_des.cal.foo.dbGlueOffsetXY = wd_src.cal.foo.dbGlueOffsetXY;
		wd_des.cal.foo.dbGlueWidth = wd_src.cal.foo.dbGlueWidth;
		wd_des.cal.foo.dbGlueThickness = wd_src.cal.foo.dbGlueThickness;
		wd_des.cal.pre.dbCurlWidth = wd_src.cal.pre.dbCurlWidth;
		wd_des.cal.pre.dbCurlPressureWidth = wd_src.cal.pre.dbCurlPressureWidth;
		wd_des.cal.pre.dbCurlGlueWidth = wd_src.cal.pre.dbCurlGlueWidth;
		wd_des.cal.pre.iSpeed = wd_src.cal.pre.iSpeed;
		wd_des.cal.pre.dbCurlHeight = wd_src.cal.pre.dbCurlHeight;
		wd_des.cal.pre.bCurlUsedOut = wd_src.cal.pre.bCurlUsedOut;
		wd_des.cal.pre.bCurlUsedIn = wd_src.cal.pre.bCurlUsedIn;
		wd_des.cal.pre.dbCurlLong = wd_src.cal.pre.dbCurlLong;
		wd_des.cal.pre.dbCurlGap = wd_src.cal.pre.dbCurlGap;
		wd_des.cal.sur.bUsedFlat = wd_src.cal.sur.bUsedFlat;
		wd_des.cal.sur.bUsedSharp = wd_src.cal.sur.bUsedSharp;
		wd_des.cal.sur.bOutside = wd_src.cal.sur.bOutside;
		wd_des.cal.sur.dbHeight1 = wd_src.cal.sur.dbHeight1;
		wd_des.cal.sur.dbHeight2 = wd_src.cal.sur.dbHeight2;
		wd_des.cal.sur.dbWidth = wd_src.cal.sur.dbWidth;
		wd_des.cal.sur.dbWtop = wd_src.cal.sur.dbWtop;
		wd_des.cal.sur.dbWbottom = wd_src.cal.sur.dbWbottom;
		wd_des.cal.sur.iSpeed = wd_src.cal.sur.iSpeed;
		wd_des.cal.sur.dbOffsetFlat = wd_src.cal.sur.dbOffsetFlat;
		wd_des.cal.sur.dbOffsetSharp = wd_src.cal.sur.dbOffsetSharp;
		wd_des.cal.sur.dbGlueWidth = wd_src.cal.sur.dbGlueWidth;
		wd_des.cal.sur.bUsedBoard = wd_src.cal.sur.bUsedBoard;
		wd_des.cal.sur.dbBoardPosX = wd_src.cal.sur.dbBoardPosX;
		wd_des.cal.sur.dbBoardPosY = wd_src.cal.sur.dbBoardPosY;
		wd_des.cal.sur.dbBoardHeight = wd_src.cal.sur.dbBoardHeight;
		wd_des.cal.bot.bUsed = wd_src.cal.bot.bUsed;
		wd_des.cal.bot.bBottUsed = wd_src.cal.bot.bBottUsed;
		wd_des.cal.bot.bGridUsed = wd_src.cal.bot.bGridUsed;
		wd_des.cal.bot.dbHeight = wd_src.cal.bot.dbHeight;
		wd_des.cal.bot.dbDistance = wd_src.cal.bot.dbDistance;
		wd_des.cal.bot.iType = wd_src.cal.bot.iType;
		wd_des.cal.bot.dbGlueWidth = wd_src.cal.bot.dbGlueWidth;
		wd_des.cal.bot.iSpeed = wd_src.cal.bot.iSpeed;
		wd_des.cal.bot.iExtruder = wd_src.cal.bot.iExtruder;
		wd_des.cal.bot.dbInWidth = wd_src.cal.bot.dbInWidth;
		wd_des.cal.bot.dbHeight2 = wd_src.cal.bot.dbHeight2;
		wd_des.cal.bot.dbDistance2 = wd_src.cal.bot.dbDistance2;
		wd_des.cal.bot.iType2 = wd_src.cal.bot.iType2;
		wd_des.cal.bot.dbGlueWidth2 = wd_src.cal.bot.dbGlueWidth2;
		wd_des.cal.bot.iSpeed2 = wd_src.cal.bot.iSpeed2;
		wd_des.cal.bot.iExtruder2 = wd_src.cal.bot.iExtruder2;
		wd_des.cal.bot.dbInWidth2 = wd_src.cal.bot.dbInWidth2;
		wd_des.cal.pan.bUsedFlower = wd_src.cal.pan.bUsedFlower;
		wd_des.cal.pan.bUsedFill = wd_src.cal.pan.bUsedFill;
		wd_des.cal.pan.bLineSide = wd_src.cal.pan.bLineSide;
		wd_des.cal.pan.dbHeight = wd_src.cal.pan.dbHeight;
		wd_des.cal.pan.dbWidth = wd_src.cal.pan.dbWidth;
		wd_des.cal.pan.dbThickBot = wd_src.cal.pan.dbThickBot;
		wd_des.cal.pan.iSpeed = wd_src.cal.pan.iSpeed;
		wd_des.cal.pan.dbGlueWidth = wd_src.cal.pan.dbGlueWidth;
		wd_des.cal.pan.iExtruder = wd_src.cal.pan.iExtruder;
		for (int i = 0; i < 2; i++)
		{
			wd_des.cal.bas.bUsed[i] = wd_src.cal.bas.bUsed[i];
			wd_des.cal.bas.bOutside[i] = wd_src.cal.bas.bOutside[i];
			wd_des.cal.bas.dbAlignment[i] = wd_src.cal.bas.dbAlignment[i];
			wd_des.cal.bas.strCurPathBasplate[i] = wd_src.cal.bas.strCurPathBasplate[i];
		}
		wd_des.cal.con.bUsed = wd_src.cal.con.bUsed;
		wd_des.cal.con.bType = wd_src.cal.con.bType;
		wd_des.cal.con.dbWidth = wd_src.cal.con.dbWidth;
		wd_des.cal.con.dbHeight = wd_src.cal.con.dbHeight;
		wd_des.cal.con.dbHeightLow = wd_src.cal.con.dbHeightLow;
		wd_des.cal.con.dbOffsetSupport = wd_src.cal.con.dbOffsetSupport;
		wd_des.cal.con.dbRow = wd_src.cal.con.dbRow;
		wd_des.pri.pri.strCurFilePath = wd_src.pri.pri.strCurFilePath;
		wd_des.pri.pri.iSpeedWork = wd_src.pri.pri.iSpeedWork;
		wd_des.pri.pri.iSpeedZ = wd_src.pri.pri.iSpeedZ;
		wd_des.pri.pri.iSpeedGlueAhead = wd_src.pri.pri.iSpeedGlueAhead;
		wd_des.pri.pri.iSpeedGlueBack = wd_src.pri.pri.iSpeedGlueBack;
		wd_des.pri.pri.iSpeedFirstLayer = wd_src.pri.pri.iSpeedFirstLayer;
		wd_des.pri.pri.dbDisClear = wd_src.pri.pri.dbDisClear;
		wd_des.pri.pri.iSpeedIdle = wd_src.pri.pri.iSpeedIdle;
		wd_des.pri.pri.dbHeightIdleSta = wd_src.pri.pri.dbHeightIdleSta;
		wd_des.pri.pri.dbHeightIdle = wd_src.pri.pri.dbHeightIdle;
		wd_des.pri.pri.dbDisIdle = wd_src.pri.pri.dbDisIdle;
		wd_des.pri.pri.dbEndPosGluePoint = wd_src.pri.pri.dbEndPosGluePoint;
		wd_des.pri.pri.iT0 = wd_src.pri.pri.iT0;
		wd_des.pri.pri.iT1 = wd_src.pri.pri.iT1;
		wd_des.pri.pri.bHeadTear = wd_src.pri.pri.bHeadTear;
		wd_des.pri.pri.bNonPullback = wd_src.pri.pri.bNonPullback;
		wd_des.pri.pri.dbDisEarlyOff = wd_src.pri.pri.dbDisEarlyOff;
		wd_des.pri.pri.iMachineSel = wd_src.pri.pri.iMachineSel;
		wd_des.pri.glu.dbStuffWidth = wd_src.pri.glu.dbStuffWidth;
		wd_des.pri.glu.dbDisGlueBack = wd_src.pri.glu.dbDisGlueBack;
		wd_des.pri.glu.dbCompensateNear[0] = wd_src.pri.glu.dbCompensateNear[0];
		wd_des.pri.glu.dbCompensateFar[0] = wd_src.pri.glu.dbCompensateFar[0];
		wd_des.pri.glu.dbCompensateDis[0] = wd_src.pri.glu.dbCompensateDis[0];
		wd_des.pri.glu.dbCompensateNear[1] = wd_src.pri.glu.dbCompensateNear[1];
		wd_des.pri.glu.dbCompensateFar[1] = wd_src.pri.glu.dbCompensateFar[1];
		wd_des.pri.glu.dbCompensateDis[1] = wd_src.pri.glu.dbCompensateDis[1];
		wd_des.pri.glu.dbCompensateNear[2] = wd_src.pri.glu.dbCompensateNear[2];
		wd_des.pri.glu.dbCompensateFar[2] = wd_src.pri.glu.dbCompensateFar[2];
		wd_des.pri.glu.dbCompensateDis[2] = wd_src.pri.glu.dbCompensateDis[2];
		wd_des.pri.glu.iSpeedColorSwitch = wd_src.pri.glu.iSpeedColorSwitch;
		wd_des.pri.glu.iSpeedColorBack = wd_src.pri.glu.iSpeedColorBack;
		wd_des.pri.glu.dbDisColorBack = wd_src.pri.glu.dbDisColorBack;
		wd_des.pri.glu.dbCompensateColor = wd_src.pri.glu.dbCompensateColor;
		wd_des.pri.glu.dbPointGap = wd_src.pri.glu.dbPointGap;
		wd_des.cur.bUpdatePara = wd_src.cur.bUpdatePara;
	}

	private void textBox39_TextChanged(object sender, EventArgs e)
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
		this.checkBox1 = new System.Windows.Forms.CheckBox();
		this.groupBox19 = new System.Windows.Forms.GroupBox();
		this.label205 = new System.Windows.Forms.Label();
		this.label204 = new System.Windows.Forms.Label();
		this.label203 = new System.Windows.Forms.Label();
		this.label3 = new System.Windows.Forms.Label();
		this.label202 = new System.Windows.Forms.Label();
		this.label201 = new System.Windows.Forms.Label();
		this.comboBox2 = new System.Windows.Forms.ComboBox();
		this.button49 = new System.Windows.Forms.Button();
		this.button50 = new System.Windows.Forms.Button();
		this.textBox33 = new System.Windows.Forms.TextBox();
		this.textBox34 = new System.Windows.Forms.TextBox();
		this.textBox36 = new System.Windows.Forms.TextBox();
		this.label54 = new System.Windows.Forms.Label();
		this.label59 = new System.Windows.Forms.Label();
		this.label57 = new System.Windows.Forms.Label();
		this.textBox39 = new System.Windows.Forms.TextBox();
		this.label60 = new System.Windows.Forms.Label();
		this.label63 = new System.Windows.Forms.Label();
		this.textBox42 = new System.Windows.Forms.TextBox();
		this.textBox43 = new System.Windows.Forms.TextBox();
		this.label72 = new System.Windows.Forms.Label();
		this.groupBox20 = new System.Windows.Forms.GroupBox();
		this.textBox4 = new System.Windows.Forms.TextBox();
		this.label7 = new System.Windows.Forms.Label();
		this.label8 = new System.Windows.Forms.Label();
		this.label6 = new System.Windows.Forms.Label();
		this.textBox3 = new System.Windows.Forms.TextBox();
		this.label4 = new System.Windows.Forms.Label();
		this.textBox2 = new System.Windows.Forms.TextBox();
		this.label5 = new System.Windows.Forms.Label();
		this.textBox1 = new System.Windows.Forms.TextBox();
		this.label1 = new System.Windows.Forms.Label();
		this.label2 = new System.Windows.Forms.Label();
		this.label109 = new System.Windows.Forms.Label();
		this.label218 = new System.Windows.Forms.Label();
		this.label219 = new System.Windows.Forms.Label();
		this.textBox130 = new System.Windows.Forms.TextBox();
		this.label220 = new System.Windows.Forms.Label();
		this.label221 = new System.Windows.Forms.Label();
		this.textBox131 = new System.Windows.Forms.TextBox();
		this.label222 = new System.Windows.Forms.Label();
		this.label223 = new System.Windows.Forms.Label();
		this.textBox132 = new System.Windows.Forms.TextBox();
		this.label208 = new System.Windows.Forms.Label();
		this.label209 = new System.Windows.Forms.Label();
		this.textBox125 = new System.Windows.Forms.TextBox();
		this.label210 = new System.Windows.Forms.Label();
		this.label211 = new System.Windows.Forms.Label();
		this.textBox126 = new System.Windows.Forms.TextBox();
		this.label216 = new System.Windows.Forms.Label();
		this.label217 = new System.Windows.Forms.Label();
		this.textBox127 = new System.Windows.Forms.TextBox();
		this.label146 = new System.Windows.Forms.Label();
		this.label148 = new System.Windows.Forms.Label();
		this.textBox35 = new System.Windows.Forms.TextBox();
		this.textBox84 = new System.Windows.Forms.TextBox();
		this.label77 = new System.Windows.Forms.Label();
		this.textBox37 = new System.Windows.Forms.TextBox();
		this.label69 = new System.Windows.Forms.Label();
		this.textBox46 = new System.Windows.Forms.TextBox();
		this.label78 = new System.Windows.Forms.Label();
		this.label76 = new System.Windows.Forms.Label();
		this.label80 = new System.Windows.Forms.Label();
		this.label73 = new System.Windows.Forms.Label();
		this.textBox48 = new System.Windows.Forms.TextBox();
		this.textBox41 = new System.Windows.Forms.TextBox();
		this.label56 = new System.Windows.Forms.Label();
		this.textBox45 = new System.Windows.Forms.TextBox();
		this.label83 = new System.Windows.Forms.Label();
		this.textBox44 = new System.Windows.Forms.TextBox();
		this.textBox49 = new System.Windows.Forms.TextBox();
		this.label68 = new System.Windows.Forms.Label();
		this.textBox50 = new System.Windows.Forms.TextBox();
		this.label84 = new System.Windows.Forms.Label();
		this.label85 = new System.Windows.Forms.Label();
		this.label65 = new System.Windows.Forms.Label();
		this.label86 = new System.Windows.Forms.Label();
		this.label87 = new System.Windows.Forms.Label();
		this.textBox51 = new System.Windows.Forms.TextBox();
		this.label71 = new System.Windows.Forms.Label();
		this.textBox52 = new System.Windows.Forms.TextBox();
		this.label88 = new System.Windows.Forms.Label();
		this.label89 = new System.Windows.Forms.Label();
		this.label75 = new System.Windows.Forms.Label();
		this.label90 = new System.Windows.Forms.Label();
		this.label91 = new System.Windows.Forms.Label();
		this.textBox53 = new System.Windows.Forms.TextBox();
		this.textBox54 = new System.Windows.Forms.TextBox();
		this.label95 = new System.Windows.Forms.Label();
		this.button1 = new System.Windows.Forms.Button();
		this.button3 = new System.Windows.Forms.Button();
		this.button2 = new System.Windows.Forms.Button();
		this.checkBox2 = new System.Windows.Forms.CheckBox();
		this.textBox5 = new System.Windows.Forms.TextBox();
		this.label9 = new System.Windows.Forms.Label();
		this.label10 = new System.Windows.Forms.Label();
		this.groupBox19.SuspendLayout();
		this.groupBox20.SuspendLayout();
		base.SuspendLayout();
		this.checkBox1.AutoSize = true;
		this.checkBox1.Location = new System.Drawing.Point(22, 651);
		this.checkBox1.Name = "checkBox1";
		this.checkBox1.Size = new System.Drawing.Size(119, 19);
		this.checkBox1.TabIndex = 41;
		this.checkBox1.Text = "头尾交替打印";
		this.checkBox1.UseVisualStyleBackColor = true;
		this.groupBox19.Controls.Add(this.label205);
		this.groupBox19.Controls.Add(this.label204);
		this.groupBox19.Controls.Add(this.label203);
		this.groupBox19.Controls.Add(this.label3);
		this.groupBox19.Controls.Add(this.label202);
		this.groupBox19.Controls.Add(this.label201);
		this.groupBox19.Controls.Add(this.comboBox2);
		this.groupBox19.Controls.Add(this.button49);
		this.groupBox19.Controls.Add(this.button50);
		this.groupBox19.Controls.Add(this.textBox33);
		this.groupBox19.Controls.Add(this.textBox34);
		this.groupBox19.Controls.Add(this.textBox36);
		this.groupBox19.Controls.Add(this.label54);
		this.groupBox19.Controls.Add(this.label59);
		this.groupBox19.Controls.Add(this.label57);
		this.groupBox19.Controls.Add(this.textBox39);
		this.groupBox19.Controls.Add(this.label60);
		this.groupBox19.Controls.Add(this.label63);
		this.groupBox19.Controls.Add(this.textBox42);
		this.groupBox19.Controls.Add(this.textBox43);
		this.groupBox19.Controls.Add(this.label72);
		this.groupBox19.Location = new System.Drawing.Point(19, 20);
		this.groupBox19.Name = "groupBox19";
		this.groupBox19.Size = new System.Drawing.Size(763, 213);
		this.groupBox19.TabIndex = 40;
		this.groupBox19.TabStop = false;
		this.groupBox19.Text = "加工参数";
		this.label205.AutoSize = true;
		this.label205.Location = new System.Drawing.Point(428, 171);
		this.label205.Name = "label205";
		this.label205.Size = new System.Drawing.Size(30, 15);
		this.label205.TabIndex = 51;
		this.label205.Text = "。C";
		this.label204.AutoSize = true;
		this.label204.Location = new System.Drawing.Point(180, 171);
		this.label204.Name = "label204";
		this.label204.Size = new System.Drawing.Size(30, 15);
		this.label204.TabIndex = 50;
		this.label204.Text = "。C";
		this.label203.AutoSize = true;
		this.label203.Location = new System.Drawing.Point(654, 114);
		this.label203.Name = "label203";
		this.label203.Size = new System.Drawing.Size(39, 15);
		this.label203.TabIndex = 49;
		this.label203.Text = "mm/s";
		this.label3.AutoSize = true;
		this.label3.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label3.Location = new System.Drawing.Point(489, 173);
		this.label3.Name = "label3";
		this.label3.Size = new System.Drawing.Size(67, 15);
		this.label3.TabIndex = 44;
		this.label3.Text = "机台类型";
		this.label202.AutoSize = true;
		this.label202.Location = new System.Drawing.Point(428, 112);
		this.label202.Name = "label202";
		this.label202.Size = new System.Drawing.Size(39, 15);
		this.label202.TabIndex = 48;
		this.label202.Text = "mm/s";
		this.label201.AutoSize = true;
		this.label201.Location = new System.Drawing.Point(180, 114);
		this.label201.Name = "label201";
		this.label201.Size = new System.Drawing.Size(39, 15);
		this.label201.TabIndex = 47;
		this.label201.Text = "mm/s";
		this.comboBox2.FormattingEnabled = true;
		this.comboBox2.Location = new System.Drawing.Point(589, 168);
		this.comboBox2.Name = "comboBox2";
		this.comboBox2.Size = new System.Drawing.Size(76, 23);
		this.comboBox2.TabIndex = 43;
		this.comboBox2.Text = "ZC-80";
		this.button49.Location = new System.Drawing.Point(569, 24);
		this.button49.Name = "button49";
		this.button49.Size = new System.Drawing.Size(107, 43);
		this.button49.TabIndex = 38;
		this.button49.Text = "确定";
		this.button49.UseVisualStyleBackColor = true;
		this.button49.Click += new System.EventHandler(this.button49_Click);
		this.button50.Location = new System.Drawing.Point(461, 41);
		this.button50.Name = "button50";
		this.button50.Size = new System.Drawing.Size(85, 25);
		this.button50.TabIndex = 46;
		this.button50.Text = "另存为";
		this.button50.UseVisualStyleBackColor = true;
		this.button50.Click += new System.EventHandler(this.button50_Click);
		this.textBox33.BackColor = System.Drawing.SystemColors.Window;
		this.textBox33.Location = new System.Drawing.Point(589, 109);
		this.textBox33.Name = "textBox33";
		this.textBox33.Size = new System.Drawing.Size(61, 25);
		this.textBox33.TabIndex = 41;
		this.textBox34.Location = new System.Drawing.Point(361, 168);
		this.textBox34.Name = "textBox34";
		this.textBox34.Size = new System.Drawing.Size(61, 25);
		this.textBox34.TabIndex = 45;
		this.textBox36.Location = new System.Drawing.Point(113, 168);
		this.textBox36.Name = "textBox36";
		this.textBox36.Size = new System.Drawing.Size(61, 25);
		this.textBox36.TabIndex = 44;
		this.label54.AutoSize = true;
		this.label54.Location = new System.Drawing.Point(245, 173);
		this.label54.Name = "label54";
		this.label54.Size = new System.Drawing.Size(75, 15);
		this.label54.TabIndex = 38;
		this.label54.Text = "喷头2温度";
		this.label59.AutoSize = true;
		this.label59.Location = new System.Drawing.Point(11, 47);
		this.label59.Name = "label59";
		this.label59.Size = new System.Drawing.Size(60, 15);
		this.label59.TabIndex = 6;
		this.label59.Text = "文件名:";
		this.label57.AutoSize = true;
		this.label57.Location = new System.Drawing.Point(10, 173);
		this.label57.Name = "label57";
		this.label57.Size = new System.Drawing.Size(75, 15);
		this.label57.TabIndex = 35;
		this.label57.Text = "喷头1温度";
		this.textBox39.Location = new System.Drawing.Point(91, 41);
		this.textBox39.Name = "textBox39";
		this.textBox39.Size = new System.Drawing.Size(367, 25);
		this.textBox39.TabIndex = 8;
		this.textBox39.TextChanged += new System.EventHandler(this.textBox39_TextChanged);
		this.label60.AutoSize = true;
		this.label60.Location = new System.Drawing.Point(489, 113);
		this.label60.Name = "label60";
		this.label60.Size = new System.Drawing.Size(67, 15);
		this.label60.TabIndex = 33;
		this.label60.Text = "空程速度";
		this.label63.AutoSize = true;
		this.label63.Location = new System.Drawing.Point(10, 113);
		this.label63.Name = "label63";
		this.label63.Size = new System.Drawing.Size(67, 15);
		this.label63.TabIndex = 31;
		this.label63.Text = "打印速度";
		this.textBox42.Location = new System.Drawing.Point(113, 109);
		this.textBox42.Name = "textBox42";
		this.textBox42.Size = new System.Drawing.Size(61, 25);
		this.textBox42.TabIndex = 14;
		this.textBox43.Location = new System.Drawing.Point(361, 109);
		this.textBox43.Name = "textBox43";
		this.textBox43.Size = new System.Drawing.Size(61, 25);
		this.textBox43.TabIndex = 26;
		this.label72.AutoSize = true;
		this.label72.Location = new System.Drawing.Point(245, 113);
		this.label72.Name = "label72";
		this.label72.Size = new System.Drawing.Size(97, 15);
		this.label72.TabIndex = 24;
		this.label72.Text = "首层打印速度";
		this.groupBox20.Controls.Add(this.textBox5);
		this.groupBox20.Controls.Add(this.label9);
		this.groupBox20.Controls.Add(this.label10);
		this.groupBox20.Controls.Add(this.textBox4);
		this.groupBox20.Controls.Add(this.label7);
		this.groupBox20.Controls.Add(this.label8);
		this.groupBox20.Controls.Add(this.label6);
		this.groupBox20.Controls.Add(this.textBox3);
		this.groupBox20.Controls.Add(this.label4);
		this.groupBox20.Controls.Add(this.textBox2);
		this.groupBox20.Controls.Add(this.label5);
		this.groupBox20.Controls.Add(this.textBox1);
		this.groupBox20.Controls.Add(this.label1);
		this.groupBox20.Controls.Add(this.label2);
		this.groupBox20.Controls.Add(this.label109);
		this.groupBox20.Controls.Add(this.label218);
		this.groupBox20.Controls.Add(this.label219);
		this.groupBox20.Controls.Add(this.textBox130);
		this.groupBox20.Controls.Add(this.label220);
		this.groupBox20.Controls.Add(this.label221);
		this.groupBox20.Controls.Add(this.textBox131);
		this.groupBox20.Controls.Add(this.label222);
		this.groupBox20.Controls.Add(this.label223);
		this.groupBox20.Controls.Add(this.textBox132);
		this.groupBox20.Controls.Add(this.label208);
		this.groupBox20.Controls.Add(this.label209);
		this.groupBox20.Controls.Add(this.textBox125);
		this.groupBox20.Controls.Add(this.label210);
		this.groupBox20.Controls.Add(this.label211);
		this.groupBox20.Controls.Add(this.textBox126);
		this.groupBox20.Controls.Add(this.label216);
		this.groupBox20.Controls.Add(this.label217);
		this.groupBox20.Controls.Add(this.textBox127);
		this.groupBox20.Controls.Add(this.label146);
		this.groupBox20.Controls.Add(this.label148);
		this.groupBox20.Controls.Add(this.textBox35);
		this.groupBox20.Controls.Add(this.textBox84);
		this.groupBox20.Controls.Add(this.label77);
		this.groupBox20.Controls.Add(this.textBox37);
		this.groupBox20.Controls.Add(this.label69);
		this.groupBox20.Controls.Add(this.textBox46);
		this.groupBox20.Controls.Add(this.label78);
		this.groupBox20.Controls.Add(this.label76);
		this.groupBox20.Controls.Add(this.label80);
		this.groupBox20.Controls.Add(this.label73);
		this.groupBox20.Controls.Add(this.textBox48);
		this.groupBox20.Controls.Add(this.textBox41);
		this.groupBox20.Controls.Add(this.label56);
		this.groupBox20.Controls.Add(this.textBox45);
		this.groupBox20.Controls.Add(this.label83);
		this.groupBox20.Controls.Add(this.textBox44);
		this.groupBox20.Controls.Add(this.textBox49);
		this.groupBox20.Controls.Add(this.label68);
		this.groupBox20.Controls.Add(this.textBox50);
		this.groupBox20.Controls.Add(this.label84);
		this.groupBox20.Controls.Add(this.label85);
		this.groupBox20.Controls.Add(this.label65);
		this.groupBox20.Controls.Add(this.label86);
		this.groupBox20.Controls.Add(this.label87);
		this.groupBox20.Controls.Add(this.textBox51);
		this.groupBox20.Controls.Add(this.label71);
		this.groupBox20.Controls.Add(this.textBox52);
		this.groupBox20.Controls.Add(this.label88);
		this.groupBox20.Controls.Add(this.label89);
		this.groupBox20.Controls.Add(this.label75);
		this.groupBox20.Controls.Add(this.label90);
		this.groupBox20.Controls.Add(this.label91);
		this.groupBox20.Controls.Add(this.textBox53);
		this.groupBox20.Controls.Add(this.textBox54);
		this.groupBox20.Controls.Add(this.label95);
		this.groupBox20.Location = new System.Drawing.Point(20, 243);
		this.groupBox20.Name = "groupBox20";
		this.groupBox20.Size = new System.Drawing.Size(763, 393);
		this.groupBox20.TabIndex = 39;
		this.groupBox20.TabStop = false;
		this.groupBox20.Text = "机械参数";
		this.textBox4.BackColor = System.Drawing.Color.Red;
		this.textBox4.Location = new System.Drawing.Point(142, 205);
		this.textBox4.Name = "textBox4";
		this.textBox4.Size = new System.Drawing.Size(51, 25);
		this.textBox4.TabIndex = 73;
		this.label7.AutoSize = true;
		this.label7.Location = new System.Drawing.Point(199, 209);
		this.label7.Name = "label7";
		this.label7.Size = new System.Drawing.Size(23, 15);
		this.label7.TabIndex = 72;
		this.label7.Text = "mm";
		this.label8.AutoSize = true;
		this.label8.Location = new System.Drawing.Point(16, 205);
		this.label8.Name = "label8";
		this.label8.Size = new System.Drawing.Size(112, 15);
		this.label8.TabIndex = 71;
		this.label8.Text = "消除邻近点间隔";
		this.label6.AutoSize = true;
		this.label6.Location = new System.Drawing.Point(471, 205);
		this.label6.Name = "label6";
		this.label6.Size = new System.Drawing.Size(97, 15);
		this.label6.TabIndex = 69;
		this.label6.Text = "换色回抽速度";
		this.textBox3.BackColor = System.Drawing.Color.Red;
		this.textBox3.Location = new System.Drawing.Point(609, 205);
		this.textBox3.Name = "textBox3";
		this.textBox3.Size = new System.Drawing.Size(61, 25);
		this.textBox3.TabIndex = 70;
		this.label4.AutoSize = true;
		this.label4.Location = new System.Drawing.Point(433, 248);
		this.label4.Name = "label4";
		this.label4.Size = new System.Drawing.Size(23, 15);
		this.label4.TabIndex = 68;
		this.label4.Text = "mm";
		this.textBox2.BackColor = System.Drawing.Color.Red;
		this.textBox2.Location = new System.Drawing.Point(367, 244);
		this.textBox2.Name = "textBox2";
		this.textBox2.Size = new System.Drawing.Size(61, 25);
		this.textBox2.TabIndex = 67;
		this.label5.AutoSize = true;
		this.label5.Location = new System.Drawing.Point(241, 244);
		this.label5.Name = "label5";
		this.label5.Size = new System.Drawing.Size(97, 15);
		this.label5.TabIndex = 66;
		this.label5.Text = "提前关胶距离";
		this.textBox1.BackColor = System.Drawing.Color.Red;
		this.textBox1.Location = new System.Drawing.Point(367, 118);
		this.textBox1.Name = "textBox1";
		this.textBox1.Size = new System.Drawing.Size(61, 25);
		this.textBox1.TabIndex = 65;
		this.label1.AutoSize = true;
		this.label1.Location = new System.Drawing.Point(241, 118);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(97, 15);
		this.label1.TabIndex = 63;
		this.label1.Text = "空走最长距离";
		this.label2.AutoSize = true;
		this.label2.Location = new System.Drawing.Point(434, 121);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(23, 15);
		this.label2.TabIndex = 64;
		this.label2.Text = "mm";
		this.label109.AutoSize = true;
		this.label109.Location = new System.Drawing.Point(434, 208);
		this.label109.Name = "label109";
		this.label109.Size = new System.Drawing.Size(23, 15);
		this.label109.TabIndex = 62;
		this.label109.Text = "mm";
		this.label218.AutoSize = true;
		this.label218.Location = new System.Drawing.Point(472, 353);
		this.label218.Name = "label218";
		this.label218.Size = new System.Drawing.Size(120, 15);
		this.label218.TabIndex = 59;
		this.label218.Text = "3号远近距分界线";
		this.label219.AutoSize = true;
		this.label219.Location = new System.Drawing.Point(666, 353);
		this.label219.Name = "label219";
		this.label219.Size = new System.Drawing.Size(23, 15);
		this.label219.TabIndex = 60;
		this.label219.Text = "mm";
		this.textBox130.Location = new System.Drawing.Point(609, 353);
		this.textBox130.Name = "textBox130";
		this.textBox130.Size = new System.Drawing.Size(51, 25);
		this.textBox130.TabIndex = 61;
		this.label220.AutoSize = true;
		this.label220.Location = new System.Drawing.Point(472, 287);
		this.label220.Name = "label220";
		this.label220.Size = new System.Drawing.Size(120, 15);
		this.label220.TabIndex = 53;
		this.label220.Text = "3号近距缺料补偿";
		this.label221.AutoSize = true;
		this.label221.Location = new System.Drawing.Point(666, 287);
		this.label221.Name = "label221";
		this.label221.Size = new System.Drawing.Size(23, 15);
		this.label221.TabIndex = 54;
		this.label221.Text = "mm";
		this.textBox131.Location = new System.Drawing.Point(609, 287);
		this.textBox131.Name = "textBox131";
		this.textBox131.Size = new System.Drawing.Size(51, 25);
		this.textBox131.TabIndex = 55;
		this.label222.AutoSize = true;
		this.label222.Location = new System.Drawing.Point(472, 318);
		this.label222.Name = "label222";
		this.label222.Size = new System.Drawing.Size(120, 15);
		this.label222.TabIndex = 56;
		this.label222.Text = "3号远距缺料补偿";
		this.label223.AutoSize = true;
		this.label223.Location = new System.Drawing.Point(666, 318);
		this.label223.Name = "label223";
		this.label223.Size = new System.Drawing.Size(23, 15);
		this.label223.TabIndex = 57;
		this.label223.Text = "mm";
		this.textBox132.Location = new System.Drawing.Point(609, 318);
		this.textBox132.Name = "textBox132";
		this.textBox132.Size = new System.Drawing.Size(51, 25);
		this.textBox132.TabIndex = 58;
		this.label208.AutoSize = true;
		this.label208.Location = new System.Drawing.Point(228, 353);
		this.label208.Name = "label208";
		this.label208.Size = new System.Drawing.Size(120, 15);
		this.label208.TabIndex = 50;
		this.label208.Text = "2号远近距分界线";
		this.label209.AutoSize = true;
		this.label209.Location = new System.Drawing.Point(422, 353);
		this.label209.Name = "label209";
		this.label209.Size = new System.Drawing.Size(23, 15);
		this.label209.TabIndex = 51;
		this.label209.Text = "mm";
		this.textBox125.Location = new System.Drawing.Point(365, 353);
		this.textBox125.Name = "textBox125";
		this.textBox125.Size = new System.Drawing.Size(51, 25);
		this.textBox125.TabIndex = 52;
		this.label210.AutoSize = true;
		this.label210.Location = new System.Drawing.Point(228, 287);
		this.label210.Name = "label210";
		this.label210.Size = new System.Drawing.Size(120, 15);
		this.label210.TabIndex = 44;
		this.label210.Text = "2号近距缺料补偿";
		this.label211.AutoSize = true;
		this.label211.Location = new System.Drawing.Point(422, 287);
		this.label211.Name = "label211";
		this.label211.Size = new System.Drawing.Size(23, 15);
		this.label211.TabIndex = 45;
		this.label211.Text = "mm";
		this.textBox126.Location = new System.Drawing.Point(365, 287);
		this.textBox126.Name = "textBox126";
		this.textBox126.Size = new System.Drawing.Size(51, 25);
		this.textBox126.TabIndex = 46;
		this.label216.AutoSize = true;
		this.label216.Location = new System.Drawing.Point(228, 318);
		this.label216.Name = "label216";
		this.label216.Size = new System.Drawing.Size(120, 15);
		this.label216.TabIndex = 47;
		this.label216.Text = "2号远距缺料补偿";
		this.label217.AutoSize = true;
		this.label217.Location = new System.Drawing.Point(422, 318);
		this.label217.Name = "label217";
		this.label217.Size = new System.Drawing.Size(23, 15);
		this.label217.TabIndex = 48;
		this.label217.Text = "mm";
		this.textBox127.Location = new System.Drawing.Point(365, 318);
		this.textBox127.Name = "textBox127";
		this.textBox127.Size = new System.Drawing.Size(51, 25);
		this.textBox127.TabIndex = 49;
		this.label146.AutoSize = true;
		this.label146.Location = new System.Drawing.Point(3, 353);
		this.label146.Name = "label146";
		this.label146.Size = new System.Drawing.Size(120, 15);
		this.label146.TabIndex = 30;
		this.label146.Text = "1号远近距分界线";
		this.label148.AutoSize = true;
		this.label148.Location = new System.Drawing.Point(197, 353);
		this.label148.Name = "label148";
		this.label148.Size = new System.Drawing.Size(23, 15);
		this.label148.TabIndex = 31;
		this.label148.Text = "mm";
		this.textBox35.BackColor = System.Drawing.Color.Red;
		this.textBox35.Location = new System.Drawing.Point(367, 73);
		this.textBox35.Name = "textBox35";
		this.textBox35.Size = new System.Drawing.Size(61, 25);
		this.textBox35.TabIndex = 42;
		this.textBox84.Location = new System.Drawing.Point(140, 353);
		this.textBox84.Name = "textBox84";
		this.textBox84.Size = new System.Drawing.Size(51, 25);
		this.textBox84.TabIndex = 32;
		this.label77.AutoSize = true;
		this.label77.Location = new System.Drawing.Point(16, 79);
		this.label77.Name = "label77";
		this.label77.Size = new System.Drawing.Size(67, 15);
		this.label77.TabIndex = 9;
		this.label77.Text = "抬头回抽";
		this.textBox37.BackColor = System.Drawing.Color.Red;
		this.textBox37.Location = new System.Drawing.Point(367, 160);
		this.textBox37.Name = "textBox37";
		this.textBox37.Size = new System.Drawing.Size(61, 25);
		this.textBox37.TabIndex = 43;
		this.label69.AutoSize = true;
		this.label69.Location = new System.Drawing.Point(471, 38);
		this.label69.Name = "label69";
		this.label69.Size = new System.Drawing.Size(90, 15);
		this.label69.TabIndex = 15;
		this.label69.Text = "Z轴抬落速度";
		this.textBox46.BackColor = System.Drawing.Color.Red;
		this.textBox46.Location = new System.Drawing.Point(611, 79);
		this.textBox46.Name = "textBox46";
		this.textBox46.Size = new System.Drawing.Size(61, 25);
		this.textBox46.TabIndex = 20;
		this.label78.AutoSize = true;
		this.label78.Location = new System.Drawing.Point(16, 38);
		this.label78.Name = "label78";
		this.label78.Size = new System.Drawing.Size(67, 15);
		this.label78.TabIndex = 6;
		this.label78.Text = "材料直径";
		this.label76.AutoSize = true;
		this.label76.Location = new System.Drawing.Point(471, 121);
		this.label76.Name = "label76";
		this.label76.Size = new System.Drawing.Size(97, 15);
		this.label76.TabIndex = 21;
		this.label76.Text = "抬头回抽速度";
		this.label80.AutoSize = true;
		this.label80.Location = new System.Drawing.Point(199, 38);
		this.label80.Name = "label80";
		this.label80.Size = new System.Drawing.Size(23, 15);
		this.label80.TabIndex = 7;
		this.label80.Text = "mm";
		this.label73.AutoSize = true;
		this.label73.Location = new System.Drawing.Point(471, 79);
		this.label73.Name = "label73";
		this.label73.Size = new System.Drawing.Size(97, 15);
		this.label73.TabIndex = 18;
		this.label73.Text = "抬头挤出速度";
		this.textBox48.BackColor = System.Drawing.Color.Red;
		this.textBox48.Location = new System.Drawing.Point(143, 38);
		this.textBox48.Name = "textBox48";
		this.textBox48.Size = new System.Drawing.Size(50, 25);
		this.textBox48.TabIndex = 8;
		this.textBox41.BackColor = System.Drawing.Color.Red;
		this.textBox41.Location = new System.Drawing.Point(367, 205);
		this.textBox41.Name = "textBox41";
		this.textBox41.Size = new System.Drawing.Size(61, 25);
		this.textBox41.TabIndex = 29;
		this.label56.AutoSize = true;
		this.label56.Location = new System.Drawing.Point(241, 160);
		this.label56.Name = "label56";
		this.label56.Size = new System.Drawing.Size(97, 15);
		this.label56.TabIndex = 36;
		this.label56.Text = "结束喷头位置";
		this.textBox45.BackColor = System.Drawing.Color.Red;
		this.textBox45.Location = new System.Drawing.Point(611, 121);
		this.textBox45.Name = "textBox45";
		this.textBox45.Size = new System.Drawing.Size(61, 25);
		this.textBox45.TabIndex = 23;
		this.label83.AutoSize = true;
		this.label83.Location = new System.Drawing.Point(199, 79);
		this.label83.Name = "label83";
		this.label83.Size = new System.Drawing.Size(23, 15);
		this.label83.TabIndex = 10;
		this.label83.Text = "mm";
		this.textBox44.BackColor = System.Drawing.Color.Red;
		this.textBox44.Location = new System.Drawing.Point(611, 38);
		this.textBox44.Name = "textBox44";
		this.textBox44.Size = new System.Drawing.Size(61, 25);
		this.textBox44.TabIndex = 17;
		this.textBox49.BackColor = System.Drawing.Color.Red;
		this.textBox49.Location = new System.Drawing.Point(143, 79);
		this.textBox49.Name = "textBox49";
		this.textBox49.Size = new System.Drawing.Size(50, 25);
		this.textBox49.TabIndex = 11;
		this.label68.AutoSize = true;
		this.label68.Location = new System.Drawing.Point(241, 205);
		this.label68.Name = "label68";
		this.label68.Size = new System.Drawing.Size(67, 15);
		this.label68.TabIndex = 27;
		this.label68.Text = "清洗喷头";
		this.textBox50.BackColor = System.Drawing.Color.Red;
		this.textBox50.Location = new System.Drawing.Point(142, 166);
		this.textBox50.Name = "textBox50";
		this.textBox50.Size = new System.Drawing.Size(51, 25);
		this.textBox50.TabIndex = 29;
		this.label84.AutoSize = true;
		this.label84.Location = new System.Drawing.Point(3, 287);
		this.label84.Name = "label84";
		this.label84.Size = new System.Drawing.Size(120, 15);
		this.label84.TabIndex = 12;
		this.label84.Text = "1号近距缺料补偿";
		this.label85.AutoSize = true;
		this.label85.Location = new System.Drawing.Point(199, 166);
		this.label85.Name = "label85";
		this.label85.Size = new System.Drawing.Size(23, 15);
		this.label85.TabIndex = 28;
		this.label85.Text = "mm";
		this.label65.AutoSize = true;
		this.label65.Location = new System.Drawing.Point(241, 80);
		this.label65.Name = "label65";
		this.label65.Size = new System.Drawing.Size(105, 15);
		this.label65.TabIndex = 12;
		this.label65.Text = "空走抬头高度2";
		this.label86.AutoSize = true;
		this.label86.Location = new System.Drawing.Point(197, 287);
		this.label86.Name = "label86";
		this.label86.Size = new System.Drawing.Size(23, 15);
		this.label86.TabIndex = 13;
		this.label86.Text = "mm";
		this.label87.AutoSize = true;
		this.label87.Location = new System.Drawing.Point(16, 166);
		this.label87.Name = "label87";
		this.label87.Size = new System.Drawing.Size(67, 15);
		this.label87.TabIndex = 27;
		this.label87.Text = "换料补偿";
		this.textBox51.Location = new System.Drawing.Point(140, 287);
		this.textBox51.Name = "textBox51";
		this.textBox51.Size = new System.Drawing.Size(51, 25);
		this.textBox51.TabIndex = 14;
		this.label71.AutoSize = true;
		this.label71.Location = new System.Drawing.Point(434, 77);
		this.label71.Name = "label71";
		this.label71.Size = new System.Drawing.Size(23, 15);
		this.label71.TabIndex = 16;
		this.label71.Text = "mm";
		this.textBox52.BackColor = System.Drawing.Color.Red;
		this.textBox52.Location = new System.Drawing.Point(142, 121);
		this.textBox52.Name = "textBox52";
		this.textBox52.Size = new System.Drawing.Size(51, 25);
		this.textBox52.TabIndex = 26;
		this.label88.AutoSize = true;
		this.label88.Location = new System.Drawing.Point(3, 318);
		this.label88.Name = "label88";
		this.label88.Size = new System.Drawing.Size(120, 15);
		this.label88.TabIndex = 15;
		this.label88.Text = "1号远距缺料补偿";
		this.label89.AutoSize = true;
		this.label89.Location = new System.Drawing.Point(199, 121);
		this.label89.Name = "label89";
		this.label89.Size = new System.Drawing.Size(23, 15);
		this.label89.TabIndex = 25;
		this.label89.Text = "mm";
		this.label75.AutoSize = true;
		this.label75.Location = new System.Drawing.Point(434, 164);
		this.label75.Name = "label75";
		this.label75.Size = new System.Drawing.Size(23, 15);
		this.label75.TabIndex = 19;
		this.label75.Text = "mm";
		this.label90.AutoSize = true;
		this.label90.Location = new System.Drawing.Point(197, 318);
		this.label90.Name = "label90";
		this.label90.Size = new System.Drawing.Size(23, 15);
		this.label90.TabIndex = 16;
		this.label90.Text = "mm";
		this.label91.AutoSize = true;
		this.label91.Location = new System.Drawing.Point(16, 121);
		this.label91.Name = "label91";
		this.label91.Size = new System.Drawing.Size(67, 15);
		this.label91.TabIndex = 24;
		this.label91.Text = "换料回抽";
		this.textBox53.Location = new System.Drawing.Point(140, 318);
		this.textBox53.Name = "textBox53";
		this.textBox53.Size = new System.Drawing.Size(51, 25);
		this.textBox53.TabIndex = 17;
		this.textBox54.BackColor = System.Drawing.Color.Red;
		this.textBox54.Location = new System.Drawing.Point(609, 166);
		this.textBox54.Name = "textBox54";
		this.textBox54.Size = new System.Drawing.Size(61, 25);
		this.textBox54.TabIndex = 23;
		this.label95.AutoSize = true;
		this.label95.Location = new System.Drawing.Point(471, 166);
		this.label95.Name = "label95";
		this.label95.Size = new System.Drawing.Size(67, 15);
		this.label95.TabIndex = 21;
		this.label95.Text = "换色速度";
		this.button1.BackColor = System.Drawing.Color.Aqua;
		this.button1.Location = new System.Drawing.Point(637, 642);
		this.button1.Name = "button1";
		this.button1.Size = new System.Drawing.Size(144, 48);
		this.button1.TabIndex = 42;
		this.button1.Text = "显示机械参数";
		this.button1.UseVisualStyleBackColor = false;
		this.button1.Click += new System.EventHandler(this.button1_Click);
		this.button3.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
		this.button3.Location = new System.Drawing.Point(437, 642);
		this.button3.Name = "button3";
		this.button3.Size = new System.Drawing.Size(120, 48);
		this.button3.TabIndex = 58;
		this.button3.Text = "读取模板";
		this.button3.UseVisualStyleBackColor = false;
		this.button3.Click += new System.EventHandler(this.button3_Click);
		this.button2.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
		this.button2.Location = new System.Drawing.Point(273, 642);
		this.button2.Name = "button2";
		this.button2.Size = new System.Drawing.Size(120, 48);
		this.button2.TabIndex = 57;
		this.button2.Text = "保存模板";
		this.button2.UseVisualStyleBackColor = false;
		this.button2.Click += new System.EventHandler(this.button2_Click);
		this.checkBox2.AutoSize = true;
		this.checkBox2.Location = new System.Drawing.Point(22, 684);
		this.checkBox2.Name = "checkBox2";
		this.checkBox2.Size = new System.Drawing.Size(134, 19);
		this.checkBox2.TabIndex = 59;
		this.checkBox2.Text = "结束完成不回抽";
		this.checkBox2.UseVisualStyleBackColor = true;
		this.textBox5.BackColor = System.Drawing.Color.Red;
		this.textBox5.Location = new System.Drawing.Point(367, 35);
		this.textBox5.Name = "textBox5";
		this.textBox5.Size = new System.Drawing.Size(61, 25);
		this.textBox5.TabIndex = 76;
		this.label9.AutoSize = true;
		this.label9.Location = new System.Drawing.Point(241, 41);
		this.label9.Name = "label9";
		this.label9.Size = new System.Drawing.Size(105, 15);
		this.label9.TabIndex = 74;
		this.label9.Text = "空走抬头高度1";
		this.label10.AutoSize = true;
		this.label10.Location = new System.Drawing.Point(434, 39);
		this.label10.Name = "label10";
		this.label10.Size = new System.Drawing.Size(23, 15);
		this.label10.TabIndex = 75;
		this.label10.Text = "mm";
		base.AutoScaleDimensions = new System.Drawing.SizeF(8f, 15f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(875, 713);
		base.Controls.Add(this.checkBox2);
		base.Controls.Add(this.button3);
		base.Controls.Add(this.button2);
		base.Controls.Add(this.button1);
		base.Controls.Add(this.checkBox1);
		base.Controls.Add(this.groupBox19);
		base.Controls.Add(this.groupBox20);
		base.Name = "FormFileOutput";
		this.Text = "文件输出";
		base.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Form1_FormClosed);
		this.groupBox19.ResumeLayout(false);
		this.groupBox19.PerformLayout();
		this.groupBox20.ResumeLayout(false);
		this.groupBox20.PerformLayout();
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
