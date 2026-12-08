using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;
using ClipperLib;
using DXFLib;
using DXFLibrary;
using LitMath;
using ParaMeter;

namespace OutPutG;

public class OutKF : UserControl
{
	public delegate void GetMarkAxisPos1(ref double posx);

	public delegate void SetYdxPos1();

	public delegate void GetMarkAxisPos(ref WorkData wd);

	public delegate void GetDYMode(ref int mode);

	public GetMarkAxisPos1 mGetMarkPos1;

	public GetMarkAxisPos mGetMarkPos;

	public SetYdxPos1 mSetYdxPos;

	public WorkData mWorkD = new WorkData();

	public WorkData mWorkDG = new WorkData();

	public WorkData mWorkDG_backup = new WorkData();

	public WorkData mWorkRect = new WorkData();

	public WorkData mWorkRectSupport = new WorkData();

	public WorkData mWorkPin = new WorkData();

	public WorkData mWorkFrame = new WorkData();

	public WorkData mWorkTC1 = new WorkData();

	public WorkData mWorkTC2 = new WorkData();

	public WorkData mWorkTC3 = new WorkData();

	public WorkData mWorkTC4 = new WorkData();

	public WorkData mWorkTC5 = new WorkData();

	public WorkData mWorkTC6 = new WorkData();

	public WorkData mWorkFootStep1 = new WorkData();

	public WorkData mWorkFootStep2 = new WorkData();

	public WorkData mWorkFootStep3 = new WorkData();

	public WorkData mWorkFootStep4 = new WorkData();

	public WorkData mWorkFootStep5 = new WorkData();

	public WorkData mWorkFootStep6 = new WorkData();

	public WorkData mWorkFootStep7 = new WorkData();

	public WorkData mWorkFootStep_sharp = new WorkData();

	public WorkData mWorkPreSide = new WorkData();

	public WorkData mWorkSpecial = new WorkData();

	private List<List<IntPoint>> subjects;

	private List<List<IntPoint>> clips;

	private List<List<IntPoint>> solution;

	private int scale = 10000;

	public bool update_page_shell = false;

	private System.Windows.Forms.Timer timer_draw = new System.Windows.Forms.Timer();

	public bool bProgressBar;

	public int iProgressBar;

	private string strJpgDirectory = Application.StartupPath + "\\special_shape";

	private string strTemppath = Environment.CurrentDirectory + "\\temp.gcode";

	public bool bFuncInCall = false;

	private Log mLog = null;

	public bool bEngLanguage = false;

	public bool bEngFunc = false;

	public int nDYSXMode = 0;

	public GetDYMode mGetDYMode;

	public FormView fv = new FormView();

	public FormFileOutput ff = new FormFileOutput();

	private IContainer components = null;

	private TabPage tabPage12;

	private GroupBox groupBox3;

	private CheckBox checkBox8;

	private CheckBox checkBox14;

	private Label label183;

	private Label label181;

	private Label label178;

	private Label label175;

	private Label label170;

	private Label label171;

	private TextBox textBox103;

	private TextBox textBox102;

	private TextBox textBox97;

	private Button button14;

	private ProgressBar progressBar8;

	private TextBox textBox60;

	private Button button15;

	private TabPage tabPage10;

	private GroupBox groupBox1;

	private CheckBox checkBox12;

	private Label label135;

	private Label label147;

	private Label label151;

	private Label label153;

	private Label label152;

	private RadioButton radioButton4;

	private Label label128;

	private RadioButton radioButton3;

	private Label label149;

	private Label label145;

	private Label label129;

	private TextBox textBox86;

	private Label label131;

	private TextBox textBox85;

	private Label label127;

	private TextBox textBox87;

	private TextBox textBox74;

	private TextBox textBox83;

	private TextBox textBox75;

	private Button button10;

	private ProgressBar progressBar6;

	private TextBox textBox32;

	private Button button11;

	private TabPage tabPage2;

	private Button button8;

	private ProgressBar progressBar5;

	private TextBox textBox5;

	private Button button9;

	private GroupBox groupBox27;

	private TextBox textBox55;

	private Label label8;

	private Label label92;

	private Label label9;

	private TextBox textBox115;

	private Label label6;

	private Label label7;

	private Label label162;

	private RadioButton radioButton8;

	private TextBox textBox92;

	private RadioButton radioButton7;

	private Label label160;

	private Label label159;

	private CheckBox checkBox18;

	private Label label158;

	private TextBox textBox90;

	private TextBox textBox91;

	private Label label102;

	private Label label157;

	private Label label150;

	private TabPage tabPage9;

	private Button button6;

	private ProgressBar progressBar4;

	private TextBox textBox4;

	private Button button7;

	private GroupBox groupBox25;

	private TextBox textBox76;

	private Label label133;

	private Label label130;

	private Label label134;

	private CheckBox checkBox11;

	private Label label143;

	private Label label132;

	private CheckBox checkBox9;

	private Label label144;

	private TextBox textBox77;

	private TextBox textBox82;

	private TextBox textBox63;

	private Label label106;

	private Label label107;

	private TextBox textBox67;

	private Label label114;

	private Label label115;

	private TextBox textBox68;

	private Label label116;

	private Label label117;

	private Label label118;

	private TextBox textBox69;

	private TabPage tabPage8;

	private Button button4;

	private ProgressBar progressBar3;

	private TextBox textBox3;

	private Button button5;

	private GroupBox groupBox24;

	private TextBox textBox64;

	private Label label108;

	private Label label110;

	private TextBox textBox65;

	private Label label111;

	private Label label112;

	private Label label113;

	private TextBox textBox66;

	private TextBox textBox117;

	private Label label58;

	private Label label180;

	private CheckBox checkBox6;

	private TextBox textBox59;

	private Label label98;

	private Label label99;

	private Label label101;

	private TextBox textBox61;

	private Label label103;

	private Label label104;

	private Label label105;

	private TextBox textBox62;

	private CheckBox checkBox5;

	private TextBox textBox7;

	private Label label12;

	private Label label55;

	private Label label61;

	private TextBox textBox40;

	private Label label66;

	private Label label70;

	private Label label97;

	private TextBox textBox56;

	private GroupBox groupBox21;

	private CheckBox checkBox4;

	private TextBox textBox38;

	private Label label64;

	private Label label67;

	private Label label79;

	private TextBox textBox57;

	private Label label82;

	private Label label93;

	private Label label96;

	private TextBox textBox58;

	private TabPage tabPage1;

	private GroupBox groupBox4;

	private TextBox textBox123;

	private Label label199;

	private Label label200;

	private TextBox textBox122;

	private Label label182;

	private TextBox textBox118;

	private Label label185;

	private CheckBox checkBox2;

	private TextBox textBox119;

	private Label label186;

	private Label label187;

	private Button button2;

	private ProgressBar progressBar2;

	private TextBox textBox2;

	private Button button3;

	private GroupBox groupBox18;

	private TextBox textBox25;

	private TextBox textBox26;

	private TextBox textBox27;

	private TextBox textBox28;

	private TextBox textBox29;

	private TextBox textBox30;

	private TextBox textBox31;

	private Label label53;

	private Label label51;

	private Label label52;

	private Label label49;

	private Label label50;

	private Label label30;

	private TextBox textBox16;

	private Label label31;

	private Label label32;

	private Label label33;

	private Label label34;

	private TextBox textBox17;

	private Label label35;

	private Label label36;

	private TextBox textBox18;

	private TextBox textBox19;

	private Label label37;

	private Label label38;

	private Label label39;

	private Label label40;

	private TextBox textBox20;

	private TextBox textBox21;

	private Label label41;

	private Label label42;

	private Label label43;

	private Label label44;

	private TextBox textBox22;

	private TextBox textBox23;

	private Label label45;

	private Label label46;

	private Label label47;

	private Label label48;

	private TextBox textBox24;

	private TabPage tabPage6;

	private Button button20;

	private Button button1;

	private ProgressBar progressBar1;

	private TextBox textBox98;

	private Button button48;

	private GroupBox groupBox17;

	private TextBox textBox114;

	private Label label4;

	private Label label5;

	private TextBox textBox113;

	private Label label2;

	private Label label3;

	private TextBox textBox110;

	private TextBox textBox1;

	private Label label81;

	private Label label1;

	private Label label100;

	private ComboBox comboBox2;

	private TextBox textBox112;

	private Label label62;

	private TextBox textBox78;

	private Label label74;

	private Label label136;

	private RadioButton radioButton2;

	private RadioButton radioButton1;

	private Label label14;

	private TextBox textBox15;

	private Label label11;

	private Label label28;

	private Label label10;

	private Label label29;

	private TextBox textBox6;

	private Label label27;

	private Label label13;

	private TextBox textBox8;

	private TextBox textBox11;

	private Label label18;

	private Label label19;

	private Label label17;

	private Label label20;

	private TextBox textBox10;

	private TextBox textBox12;

	private Label label16;

	private Label label21;

	private Label label15;

	private Label label22;

	private TextBox textBox9;

	private TextBox textBox13;

	private Label label26;

	private Label label23;

	private Label label25;

	private Label label24;

	private TextBox textBox14;

	private TabControl tabControl3;

	private GroupBox groupBox2;

	private Label label94;

	private Label label119;

	private Label label120;

	private Label label121;

	private Label label122;

	private Label label124;

	private TextBox textBox47;

	private TextBox textBox70;

	private TextBox textBox71;

	private Button button12;

	private Button button25;

	private Button button24;

	private Button button23;

	private Button button22;

	private Button button21;

	private Button button13;

	private GroupBox groupBox6;

	private GroupBox groupBox5;

	private TextBox textBox124;

	private Label label206;

	private Label label207;

	private CheckBox checkBox3;

	private Label label212;

	private TextBox textBox128;

	private Label label213;

	private Label label214;

	private Label label215;

	private TextBox textBox129;

	private GroupBox groupBox29;

	private Label label165;

	private TextBox textBox93;

	private Label label198;

	private Label label163;

	private RadioButton radioButton10;

	private TextBox textBox107;

	private Label label191;

	private Label label188;

	private TextBox textBox104;

	private Label label184;

	private CheckBox checkBox15;

	private RadioButton radioButton9;

	private TextBox textBox111;

	private Label label193;

	private CheckBox checkBox1;

	private Label label54;

	private ComboBox comboBox1;

	private ComboBox comboBox3;

	private Label label56;

	private Button button16;

	private Button button18;

	private Button button17;

	private CheckBox checkBox7;

	private GroupBox groupBox13;

	private PictureBox pictureBox1;

	private Label label57;

	private Label label59;

	private TextBox textBox33;

	private Label label60;

	private Label label63;

	private TextBox textBox34;

	private Label label65;

	private Label label68;

	private TextBox textBox35;

	private Label label69;

	private TextBox textBox36;

	private Label label71;

	private TextBox textBox49;

	private Label label125;

	private CheckBox checkBox17;

	private Label label126;

	private TextBox textBox50;

	private Label label137;

	private Label label138;

	private Label label139;

	private Label label140;

	private TextBox textBox51;

	private TextBox textBox37;

	private Label label72;

	private CheckBox checkBox10;

	private TextBox textBox39;

	private Label label73;

	private CheckBox checkBox13;

	private Label label75;

	private Label label76;

	private CheckBox checkBox16;

	private TextBox textBox41;

	private Label label77;

	private Label label78;

	private Label label80;

	private TextBox textBox42;

	private TextBox textBox43;

	private Label label83;

	private Label label84;

	private Label label85;

	private Label label86;

	private TextBox textBox44;

	private Label label87;

	private Label label88;

	private Label label89;

	private Label label90;

	private TextBox textBox45;

	private Label label91;

	private TextBox textBox46;

	private Label label95;

	private Label label109;

	private TextBox textBox48;

	private ComboBox comboBox4;

	private Label label141;

	private TabPage tabPage3;

	private RadioButton radioButton5;

	private Label label142;

	private TextBox textBox52;

	private Label label146;

	private CheckBox checkBox19;

	private RadioButton radioButton6;

	private Button button50;

	private TextBox textBox53;

	private Button button19;

	private TextBox textBox54;

	private RadioButton radioButton11;

	private Label label148;

	private TextBox textBox73;

	private Label label154;

	private CheckBox checkBox20;

	private RadioButton radioButton12;

	private GroupBox groupBox12;

	private GroupBox groupBox8;

	private Button button26;

	private Button button27;

	private ProgressBar progressBar7;

	private TextBox textBox79;

	private Button button28;

	private ComboBox comboBox5;

	private ComboBox comboBox6;

	public OutKF()
	{
		Control.CheckForIllegalCrossThreadCalls = false;
		InitializeComponent();
		readGcodePara();
		setEnglishText();
		bEngFunc = false;
		setColorLayerGlue();
		timer_draw.Tick += timer1_Tick;
		timer_draw.Enabled = true;
		timer_draw.Interval = 100;
		timer_draw.Stop();
		tabControl3.SelectedIndex = 0;
		timer_draw.Start();
		bProgressBar = false;
		iProgressBar = 0;
		if (!bFuncInCall)
		{
			button20.Enabled = false;
			button20.Visible = false;
		}
		string startupPath = Application.StartupPath;
		mLog = new Log(startupPath, "log");
		LoadSetting();
	}

	private static void LoadSetting()
	{
		SetDefaultCulture(CultureInfo.InvariantCulture);
	}

	private static void SetDefaultCulture(CultureInfo culture)
	{
		Type typeFromHandle = typeof(CultureInfo);
		try
		{
			typeFromHandle.InvokeMember("s_userDefaultCulture", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.SetField, null, culture, new object[1] { culture });
			typeFromHandle.InvokeMember("s_userDefaultUICulture", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.SetField, null, culture, new object[1] { culture });
		}
		catch
		{
		}
		try
		{
			typeFromHandle.InvokeMember("m_userDefaultCulture", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.SetField, null, culture, new object[1] { culture });
			typeFromHandle.InvokeMember("m_userDefaultUICulture", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.SetField, null, culture, new object[1] { culture });
		}
		catch
		{
		}
	}

	public WorkData getParaOutputG()
	{
		TextComponentGet();
		getCurLayerNum();
		return mWorkD;
	}

	public void FuncInCall()
	{
		bFuncInCall = true;
		button20.Enabled = true;
		button20.Visible = true;
	}

	public void setEnglishText(int type = 0)
	{
		bEngFunc = true;
		ff.setEnglishText(type);
		if (type == 0)
		{
			fv.Text = "预览字边类型";
		}
		else
		{
			fv.Text = "view";
		}
		switch (type)
		{
		case 0:
			bEngLanguage = false;
			tabControl3.Multiline = false;
			tabControl3.Padding = new Point(12, 4);
			tabPage6.Text = "字壳工艺";
			tabPage1.Text = "换色层数";
			tabPage8.Text = "台阶V 槽";
			tabPage9.Text = "防翘裙边";
			tabPage2.Text = "连襟字";
			tabPage10.Text = "包边勾边字";
			tabPage12.Text = "面板打印";
			tabPage3.Text = "生成底板";
			groupBox6.Text = " 异形边选择";
			label4.Text = "mm";
			label5.Text = "走线高度";
			label2.Text = "mm";
			label3.Text = "走线偏移";
			label81.Text = "mm";
			label1.Text = "字边类型";
			label100.Text = "字芯斜边宽度";
			comboBox2.Text = "直边";
			label62.Text = "mm";
			label74.Text = "字芯高度";
			label136.Text = "预打边线次数";
			radioButton2.Text = "正常打印";
			radioButton1.Text = "镜像打印";
			label14.Text = "斜边宽度";
			label11.Text = "字壳高度";
			label28.Text = "mm";
			label10.Text = "mm";
			label29.Text = "壁厚补偿";
			label27.Text = "走线次数";
			label13.Text = "mm";
			label18.Text = "面板厚度";
			label19.Text = "mm";
			label17.Text = "mm";
			label20.Text = "壁厚";
			label16.Text = "底板厚度";
			label21.Text = "mm";
			label15.Text = "mm";
			label22.Text = "雕刻刀刃宽";
			label26.Text = "层高";
			label23.Text = "mm";
			label25.Text = "mm";
			label24.Text = "预打边线偏移";
			groupBox17.Text = "字壳工艺";
			label53.Text = "挤出机";
			label51.Text = "挤出机";
			label52.Text = "挤出机";
			label49.Text = "挤出机";
			label50.Text = "挤出机";
			label30.Text = "第一层层高";
			label31.Text = "层数";
			label32.Text = "挤出机";
			label33.Text = "mm";
			label34.Text = "换色偏移";
			label35.Text = "第七层层高";
			label36.Text = "mm";
			label37.Text = "挤出机";
			label38.Text = "mm";
			label39.Text = "mm";
			label40.Text = "第二层层高";
			label41.Text = "第六层层高";
			label42.Text = "mm";
			label43.Text = "mm";
			label44.Text = "第三层层高";
			label45.Text = "第五层层高";
			label46.Text = "mm";
			label47.Text = "mm";
			label48.Text = "第四层层高";
			groupBox18.Text = "换色控制";
			checkBox2.Text = "启用喷头2";
			label200.Text = "吐丝宽度";
			label187.Text = "走线偏移";
			label185.Text = "走线次数";
			label182.Text = "走线速度";
			label199.Text = "mm";
			label186.Text = "mm";
			checkBox4.Text = "台阶1有效";
			label64.Text = "mm";
			label67.Text = "宽度";
			label79.Text = "mm";
			label82.Text = "位置";
			label93.Text = "mm";
			label96.Text = "高度";
			checkBox5.Text = "台阶2有效";
			label12.Text = "mm";
			label55.Text = "宽度";
			label61.Text = "mm";
			label66.Text = "位置";
			label70.Text = "mm";
			label97.Text = "高度";
			label58.Text = "mm";
			label180.Text = "台阶厚度";
			checkBox6.Text = "台阶3有效";
			label98.Text = "mm";
			label99.Text = "宽度";
			label101.Text = "mm";
			label103.Text = "位置";
			label104.Text = "mm";
			label105.Text = "高度";
			checkBox16.Text = "台阶4有效";
			label91.Text = "位置";
			label109.Text = "高度";
			label88.Text = "宽度";
			checkBox10.Text = "台阶5有效";
			label89.Text = "位置";
			label86.Text = "高度";
			label76.Text = "宽度";
			checkBox13.Text = "台阶6有效";
			label83.Text = "位置";
			label80.Text = "高度";
			label75.Text = "宽度";
			checkBox17.Text = "台阶7有效";
			label140.Text = "位置";
			label139.Text = "高度";
			label126.Text = "宽度";
			label108.Text = "mm";
			label110.Text = "喷头吐丝宽度";
			label111.Text = "台阶速度";
			label112.Text = "mm";
			label113.Text = "喷头水平偏移";
			label133.Text = "mm";
			label130.Text = "mm";
			label134.Text = "V型开口宽度";
			checkBox11.Text = "内防翘";
			label143.Text = "mm";
			label132.Text = "防翘长度";
			checkBox9.Text = "外防翘";
			label144.Text = "防翘宽度";
			label106.Text = "mm";
			label107.Text = "防翘高度";
			label114.Text = "mm";
			label115.Text = "防翘速度";
			label116.Text = "压线宽度";
			label117.Text = "mm";
			label118.Text = "吐丝宽度";
			groupBox25.Text = "防翘边";
			label8.Text = "mm";
			label6.Text = "mm";
			label7.Text = "连襟支撑偏移";
			label162.Text = "连襟类型";
			label160.Text = "连襟高度";
			label159.Text = "mm";
			checkBox18.Text = "连襟字有效";
			label158.Text = "连襟宽度";
			label102.Text = "mm";
			label157.Text = "mm";
			label150.Text = "连襟底座高度";
			label92.Text = "整板排序行距";
			checkBox12.Text = "包边有效";
			checkBox7.Text = "勾边有效";
			label135.Text = "勾包边宽度";
			label147.Text = "勾包边速度";
			label151.Text = "包边压线偏移";
			label65.Text = "勾边压线偏移";
			label153.Text = "吐丝宽度";
			label152.Text = "mm";
			label68.Text = "mm";
			label128.Text = "包边高度";
			label149.Text = "mm";
			label145.Text = "mm";
			label129.Text = "mm";
			label131.Text = "mm";
			label127.Text = "勾边高度";
			radioButton3.Text = "外部";
			radioButton4.Text = "内部";
			checkBox3.Text = "启用卡板暂停";
			label213.Text = "暂停位置X";
			label215.Text = "暂停位置Y";
			label207.Text = "卡板高度";
			label212.Text = "mm";
			label214.Text = "mm";
			label206.Text = "mm";
			checkBox14.Text = "底板";
			checkBox8.Text = "网络";
			label183.Text = "填充模式";
			label181.Text = "吐丝宽度";
			label178.Text = "填充速度";
			label175.Text = "mm";
			label170.Text = "mm";
			label171.Text = "填充高度";
			groupBox3.Text = "1类填充";
			label54.Text = "指定挤出机";
			label59.Text = "压线宽度";
			label94.Text = "填充模式";
			label119.Text = "吐丝宽度";
			label120.Text = "填充速度";
			label121.Text = "mm";
			label122.Text = "mm";
			label124.Text = "填充高度";
			groupBox2.Text = "2类填充";
			label56.Text = "指定挤出机";
			label63.Text = "压线宽度";
			label165.Text = "mm";
			label198.Text = "吐丝宽度";
			label163.Text = "打印速度";
			radioButton10.Text = "斜边";
			label191.Text = "打印高度";
			label188.Text = "mm";
			label184.Text = "mm";
			checkBox15.Text = "面板花纹打印";
			radioButton9.Text = "直边";
			label193.Text = "斜边宽度";
			checkBox1.Text = "面板";
			label69.Text = "mm";
			label71.Text = "底座厚度";
			label141.Text = "指定挤出机";
			checkBox19.Text = "生成底板";
			checkBox20.Text = "生成面板";
			radioButton5.Text = "内嵌";
			radioButton6.Text = "外扩";
			radioButton11.Text = "内嵌";
			radioButton12.Text = "外扩";
			label142.Text = "对齐补偿";
			label148.Text = "对齐补偿";
			button50.Text = "另存为";
			button19.Text = "另存为";
			button20.Text = "DXF";
			button1.Text = "预览字边类型";
			button48.Text = "计算路径";
			button2.Text = "预览字边类型";
			button3.Text = "计算路径";
			button4.Text = "预览字边类型";
			button5.Text = "计算路径";
			button6.Text = "预览字边类型";
			button7.Text = "计算路径";
			button8.Text = "预览字边类型";
			button9.Text = "计算路径";
			button10.Text = "预览字边类型";
			button11.Text = "计算路径";
			button14.Text = "预览字边类型";
			button15.Text = "计算路径";
			button27.Text = "预览字边类型";
			button28.Text = "计算路径";
			button26.Text = "文件输出";
			button25.Text = "文件输出";
			button24.Text = "文件输出";
			button23.Text = "文件输出";
			button22.Text = "文件输出";
			button21.Text = "文件输出";
			button13.Text = "文件输出";
			button12.Text = "文件输出";
			button16.Text = "添加";
			button17.Text = "选中";
			button18.Text = "删除";
			break;
		case 1:
			bEngLanguage = true;
			tabControl3.Multiline = true;
			tabControl3.Padding = new Point(20, 4);
			tabPage6.Text = "Letter Shell";
			tabPage1.Text = "Color Switch";
			tabPage8.Text = "Footstep";
			tabPage9.Text = "Prevent Curl";
			tabPage2.Text = "Connect Letter";
			tabPage10.Text = "Surround Side";
			tabPage12.Text = "Fill Panel";
			tabPage3.Text = "Baseplate";
			groupBox6.Text = "select special side";
			label4.Text = "mm";
			label5.Text = "line height";
			label2.Text = "mm";
			label3.Text = "line offset";
			label81.Text = "mm";
			label1.Text = "letter type";
			label100.Text = "";
			comboBox2.Text = "straight line";
			label62.Text = "mm";
			label74.Text = "inner height";
			label136.Text = "around count";
			radioButton2.Text = "regular printf";
			radioButton1.Text = "reverse printf ";
			label14.Text = "oblique width";
			label11.Text = "letter height";
			label28.Text = "mm";
			label10.Text = "mm";
			label29.Text = "wall compensate";
			label27.Text = "line count";
			label13.Text = "mm";
			label18.Text = "panel height";
			label19.Text = "mm";
			label17.Text = "mm";
			label20.Text = "wall thickness";
			label16.Text = "bottom height";
			label21.Text = "mm";
			label15.Text = "mm";
			label22.Text = "knife width";
			label26.Text = "layer height";
			label23.Text = "mm";
			label25.Text = "mm";
			label24.Text = "around offset";
			groupBox17.Text = "letter shell parameter";
			label53.Text = "extruder";
			label51.Text = "extruder";
			label52.Text = "extruder";
			label49.Text = "extruder";
			label50.Text = "extruder";
			label30.Text = "layer-1";
			label31.Text = "count";
			label32.Text = "extruder";
			label33.Text = "mm";
			label34.Text = "offset";
			label35.Text = "layer-7";
			label36.Text = "mm";
			label37.Text = "extruder";
			label38.Text = "mm";
			label39.Text = "mm";
			label40.Text = "layer-2";
			label41.Text = "layer-6";
			label42.Text = "mm";
			label43.Text = "mm";
			label44.Text = "layer-3";
			label45.Text = "layer-5";
			label46.Text = "mm";
			label47.Text = "mm";
			label48.Text = "layer-4";
			groupBox18.Text = "color switch control";
			checkBox2.Text = "nozzle-2 effective";
			label200.Text = "extruder width";
			label187.Text = "line offset";
			label185.Text = "line height";
			label182.Text = "speed";
			label199.Text = "mm";
			label186.Text = "mm";
			checkBox4.Text = "effective-1";
			label64.Text = "mm";
			label67.Text = "width";
			label79.Text = "mm";
			label82.Text = "pos";
			label93.Text = "mm";
			label96.Text = "height";
			checkBox5.Text = "effective-2";
			label12.Text = "mm";
			label55.Text = "width";
			label61.Text = "mm";
			label66.Text = "pos";
			label70.Text = "mm";
			label97.Text = "height";
			label58.Text = "mm";
			label180.Text = "thick";
			checkBox6.Text = "effective-3";
			label98.Text = "mm";
			label99.Text = "width";
			label101.Text = "mm";
			label103.Text = "pos";
			label104.Text = "mm";
			label105.Text = "height";
			checkBox16.Text = "effective-4";
			label91.Text = "pos";
			label109.Text = "height";
			label88.Text = "width";
			checkBox10.Text = "effective-5";
			label89.Text = "pos";
			label86.Text = "height";
			label76.Text = "width";
			checkBox13.Text = "effective-6";
			label83.Text = "pos";
			label80.Text = "height";
			label75.Text = "width";
			checkBox17.Text = "effective-7";
			label140.Text = "pos";
			label139.Text = "height";
			label126.Text = "width";
			label108.Text = "mm";
			label110.Text = "extruder width";
			label111.Text = "speed";
			label112.Text = "mm";
			label113.Text = "offset";
			label133.Text = "mm";
			label130.Text = "mm";
			label134.Text = "V-shaped width";
			checkBox11.Text = "inner";
			label143.Text = "mm";
			label132.Text = "length";
			checkBox9.Text = "outer";
			label144.Text = "width";
			label106.Text = "mm";
			label107.Text = "height";
			label114.Text = "mm";
			label115.Text = "speed";
			label116.Text = "press width";
			label117.Text = "mm";
			label118.Text = "extruder width";
			groupBox25.Text = "prevent curl";
			label8.Text = "mm";
			label6.Text = "mm";
			label7.Text = "support offset";
			label162.Text = "type";
			label160.Text = "height";
			label159.Text = "mm";
			checkBox18.Text = "effective";
			label158.Text = "width";
			label102.Text = "mm";
			label157.Text = "mm";
			label150.Text = "bottom width";
			label92.Text = "sort row";
			checkBox12.Text = "flat effective";
			checkBox7.Text = "sharp effective";
			label135.Text = "width";
			label147.Text = "speed";
			label151.Text = "flat offset";
			label65.Text = "sharp offset";
			label153.Text = "extruder width";
			label152.Text = "mm";
			label68.Text = "mm";
			label128.Text = "surround height";
			label149.Text = "mm";
			label145.Text = "mm";
			label129.Text = "mm";
			label131.Text = "mm";
			label127.Text = "sharp height";
			radioButton3.Text = "outer";
			radioButton4.Text = "inner";
			checkBox3.Text = "pause embed board";
			label213.Text = "standby pos x";
			label215.Text = "standby pos x";
			label207.Text = "board height";
			label212.Text = "mm";
			label214.Text = "mm";
			label206.Text = "mm";
			checkBox14.Text = "floor fill";
			checkBox8.Text = "grid support";
			label183.Text = "max interval";
			label181.Text = "extruder width";
			label178.Text = "speed";
			label175.Text = "mm";
			label170.Text = "mm";
			label171.Text = "height";
			groupBox3.Text = "fill type 1";
			label54.Text = "separate extruder";
			label59.Text = "inner width";
			label94.Text = "fill type";
			label119.Text = "extruder width";
			label120.Text = "speed";
			label121.Text = "mm";
			label122.Text = "mm";
			label124.Text = "height";
			groupBox2.Text = "fill type 2";
			label56.Text = "separate extruder";
			label63.Text = "inner width";
			label165.Text = "mm";
			label198.Text = "extruder width";
			label163.Text = "speed";
			radioButton10.Text = "oblique";
			label191.Text = "height";
			label188.Text = "mm";
			label184.Text = "mm";
			checkBox15.Text = "pattern";
			radioButton9.Text = "straight";
			label193.Text = "oblique width";
			checkBox1.Text = "panel printf";
			label69.Text = "mm";
			label71.Text = "bottom thick";
			label141.Text = "separate extruder";
			checkBox19.Text = "baseplate";
			checkBox20.Text = "panel";
			radioButton5.Text = "inner";
			radioButton6.Text = "outer";
			radioButton11.Text = "inner";
			radioButton12.Text = "outer";
			button50.Text = "save as";
			button19.Text = "save as";
			button20.Text = "DXF";
			button1.Text = "view";
			button48.Text = "get path";
			button2.Text = "view";
			button3.Text = "get path";
			button4.Text = "view";
			button5.Text = "get path";
			button6.Text = "view";
			button7.Text = "get path";
			button8.Text = "view";
			button9.Text = "get path";
			button10.Text = "view";
			button11.Text = "get path";
			button14.Text = "view";
			button15.Text = "get path";
			button27.Text = "view";
			button28.Text = "get path";
			button26.Text = "file output";
			button25.Text = "file output";
			button24.Text = "file output";
			button23.Text = "file output";
			button22.Text = "file output";
			button21.Text = "file output";
			button13.Text = "file output";
			button12.Text = "file output";
			button16.Text = "add";
			button17.Text = "selected";
			button18.Text = "delete";
			break;
		}
		TextComponentSet();
	}

	public void TextComponentSet()
	{
		comboBox2.Items.Clear();
		comboBox1.Items.Clear();
		comboBox3.Items.Clear();
		comboBox4.Items.Clear();
		comboBox5.Items.Clear();
		comboBox6.Items.Clear();
		if (bEngLanguage)
		{
			comboBox2.Items.Insert(0, "line");
			comboBox2.Items.Insert(1, "incline");
			comboBox2.Items.Insert(2, "curve");
			comboBox1.Items.Insert(0, "null");
			comboBox1.Items.Insert(1, "1");
			comboBox1.Items.Insert(2, "2");
			comboBox1.Items.Insert(3, "3");
			comboBox3.Items.Insert(0, "null");
			comboBox3.Items.Insert(1, "1");
			comboBox3.Items.Insert(2, "2");
			comboBox3.Items.Insert(3, "3");
			comboBox4.Items.Insert(0, "null");
			comboBox4.Items.Insert(1, "1");
			comboBox4.Items.Insert(2, "2");
			comboBox4.Items.Insert(3, "3");
			comboBox5.Items.Insert(0, "disconnect");
			comboBox5.Items.Insert(1, "connect");
			comboBox6.Items.Insert(0, "disconnect");
			comboBox6.Items.Insert(1, "connect");
		}
		else
		{
			comboBox2.Items.Insert(0, "直边");
			comboBox2.Items.Insert(1, "斜边");
			comboBox2.Items.Insert(2, "异形");
			comboBox1.Items.Insert(0, "无");
			comboBox1.Items.Insert(1, "1");
			comboBox1.Items.Insert(2, "2");
			comboBox1.Items.Insert(3, "3");
			comboBox3.Items.Insert(0, "无");
			comboBox3.Items.Insert(1, "1");
			comboBox3.Items.Insert(2, "2");
			comboBox3.Items.Insert(3, "3");
			comboBox4.Items.Insert(0, "无");
			comboBox4.Items.Insert(1, "1");
			comboBox4.Items.Insert(2, "2");
			comboBox4.Items.Insert(3, "3");
			comboBox5.Items.Insert(0, "单条直线");
			comboBox5.Items.Insert(1, "自动连接");
			comboBox6.Items.Insert(0, "单条直线");
			comboBox6.Items.Insert(1, "自动连接");
		}
		comboBox2.SelectedIndex = mWorkD.cal.let.iSideLineSel;
		comboBox1.SelectedIndex = mWorkD.cal.bot.iExtruder;
		comboBox3.SelectedIndex = mWorkD.cal.bot.iExtruder2;
		comboBox4.SelectedIndex = mWorkD.cal.pan.iExtruder;
		comboBox5.SelectedIndex = mWorkD.cal.bot.iType;
		comboBox6.SelectedIndex = mWorkD.cal.bot.iType2;
		radioButton1.Checked = mWorkD.cal.let.bPrintDir;
		radioButton2.Checked = !radioButton1.Checked;
		textBox6.Text = mWorkD.cal.let.dbHeightShell.ToString();
		textBox8.Text = mWorkD.cal.let.dbWidthSide.ToString();
		textBox10.Text = mWorkD.cal.let.dbHeightTop.ToString();
		textBox9.Text = mWorkD.cal.let.dbHeightLow.ToString();
		textBox14.Text = mWorkD.cal.let.dbHeightLayer.ToString();
		textBox13.Text = mWorkD.cal.let.dbOffsetPreSide.ToString();
		textBox78.Text = mWorkD.cal.let.iNumPreSide.ToString();
		textBox12.Text = mWorkD.cal.let.dbWidthKnife.ToString();
		textBox11.Text = mWorkD.cal.let.dbThicknessOrigin.ToString();
		textBox15.Text = mWorkD.cal.let.dbThicknessCompensate.ToString();
		textBox1.Text = mWorkD.cal.let.iThichnessCount.ToString();
		textBox114.Text = mWorkD.cal.let.dbThichnessHeight.ToString();
		textBox113.Text = mWorkD.cal.let.dbThichnessOffset.ToString();
		textBox112.Text = mWorkD.cal.let.dbHeightPin.ToString();
		textBox110.Text = mWorkD.cal.let.dbWidthSidePin.ToString();
		textBox17.Text = mWorkD.cal.col.iLayerNum.ToString();
		textBox18.Text = mWorkD.cal.col.dbLayerOffset.ToString();
		textBox16.Text = mWorkD.cal.col.dbLayerHeight[0].ToString();
		textBox19.Text = mWorkD.cal.col.dbLayerHeight[1].ToString();
		textBox21.Text = mWorkD.cal.col.dbLayerHeight[2].ToString();
		textBox23.Text = mWorkD.cal.col.dbLayerHeight[3].ToString();
		textBox24.Text = mWorkD.cal.col.dbLayerHeight[4].ToString();
		textBox22.Text = mWorkD.cal.col.dbLayerHeight[5].ToString();
		textBox20.Text = mWorkD.cal.col.dbLayerHeight[6].ToString();
		textBox25.Text = mWorkD.cal.col.iLayerGlueNo[0].ToString();
		textBox26.Text = mWorkD.cal.col.iLayerGlueNo[1].ToString();
		textBox28.Text = mWorkD.cal.col.iLayerGlueNo[2].ToString();
		textBox30.Text = mWorkD.cal.col.iLayerGlueNo[3].ToString();
		textBox31.Text = mWorkD.cal.col.iLayerGlueNo[4].ToString();
		textBox29.Text = mWorkD.cal.col.iLayerGlueNo[5].ToString();
		textBox27.Text = mWorkD.cal.col.iLayerGlueNo[6].ToString();
		checkBox2.Checked = mWorkD.cal.col.bNozzleUsed;
		textBox119.Text = mWorkD.cal.col.dbNozzleOffset.ToString();
		textBox118.Text = mWorkD.cal.col.iNozzleCount.ToString();
		textBox122.Text = ((double)mWorkD.cal.col.iSpeed / 60.0).ToString();
		textBox123.Text = mWorkD.cal.col.dbGlueWidth.ToString();
		checkBox4.Checked = mWorkD.cal.foo.bUsed[0];
		checkBox5.Checked = mWorkD.cal.foo.bUsed[1];
		checkBox6.Checked = mWorkD.cal.foo.bUsed[2];
		checkBox16.Checked = mWorkD.cal.foo.bUsed[3];
		checkBox10.Checked = mWorkD.cal.foo.bUsed[4];
		checkBox13.Checked = mWorkD.cal.foo.bUsed[5];
		checkBox17.Checked = mWorkD.cal.foo.bUsed[6];
		textBox58.Text = mWorkD.cal.foo.dbPos[0].ToString();
		textBox56.Text = mWorkD.cal.foo.dbPos[1].ToString();
		textBox62.Text = mWorkD.cal.foo.dbPos[2].ToString();
		textBox48.Text = mWorkD.cal.foo.dbPos[3].ToString();
		textBox46.Text = mWorkD.cal.foo.dbPos[4].ToString();
		textBox44.Text = mWorkD.cal.foo.dbPos[5].ToString();
		textBox51.Text = mWorkD.cal.foo.dbPos[6].ToString();
		textBox57.Text = mWorkD.cal.foo.dbHeight[0].ToString();
		textBox40.Text = mWorkD.cal.foo.dbHeight[1].ToString();
		textBox61.Text = mWorkD.cal.foo.dbHeight[2].ToString();
		textBox45.Text = mWorkD.cal.foo.dbHeight[3].ToString();
		textBox43.Text = mWorkD.cal.foo.dbHeight[4].ToString();
		textBox41.Text = mWorkD.cal.foo.dbHeight[5].ToString();
		textBox50.Text = mWorkD.cal.foo.dbHeight[6].ToString();
		textBox38.Text = mWorkD.cal.foo.dbWidth[0].ToString();
		textBox7.Text = mWorkD.cal.foo.dbWidth[1].ToString();
		textBox59.Text = mWorkD.cal.foo.dbWidth[2].ToString();
		textBox42.Text = mWorkD.cal.foo.dbWidth[3].ToString();
		textBox37.Text = mWorkD.cal.foo.dbWidth[4].ToString();
		textBox39.Text = mWorkD.cal.foo.dbWidth[5].ToString();
		textBox49.Text = mWorkD.cal.foo.dbWidth[6].ToString();
		textBox66.Text = ((double)mWorkD.cal.foo.iSpeed / 60.0).ToString();
		textBox65.Text = mWorkD.cal.foo.dbGlueOffsetXY.ToString();
		textBox64.Text = mWorkD.cal.foo.dbGlueWidth.ToString();
		textBox117.Text = mWorkD.cal.foo.dbGlueThickness.ToString();
		textBox82.Text = mWorkD.cal.pre.dbCurlWidth.ToString();
		textBox69.Text = mWorkD.cal.pre.dbCurlPressureWidth.ToString();
		textBox68.Text = mWorkD.cal.pre.dbCurlGlueWidth.ToString();
		textBox67.Text = ((double)mWorkD.cal.pre.iSpeed / 60.0).ToString();
		textBox63.Text = mWorkD.cal.pre.dbCurlHeight.ToString();
		checkBox9.Checked = mWorkD.cal.pre.bCurlUsedOut;
		checkBox11.Checked = mWorkD.cal.pre.bCurlUsedIn;
		textBox77.Text = mWorkD.cal.pre.dbCurlLong.ToString();
		textBox76.Text = mWorkD.cal.pre.dbCurlGap.ToString();
		checkBox12.Checked = mWorkD.cal.sur.bUsedFlat;
		checkBox7.Checked = mWorkD.cal.sur.bUsedSharp;
		radioButton3.Checked = (mWorkD.cal.sur.bOutside ? true : false);
		radioButton4.Checked = !mWorkD.cal.sur.bOutside;
		textBox74.Text = mWorkD.cal.sur.dbHeight1.ToString();
		textBox75.Text = mWorkD.cal.sur.dbHeight2.ToString();
		textBox83.Text = mWorkD.cal.sur.dbWidth.ToString();
		textBox85.Text = ((double)mWorkD.cal.sur.iSpeed / 60.0).ToString();
		textBox87.Text = mWorkD.cal.sur.dbOffsetFlat.ToString();
		textBox35.Text = mWorkD.cal.sur.dbOffsetSharp.ToString();
		textBox86.Text = mWorkD.cal.sur.dbGlueWidth.ToString();
		checkBox3.Checked = mWorkD.cal.sur.bUsedBoard;
		textBox129.Text = mWorkD.cal.sur.dbBoardPosX.ToString();
		textBox128.Text = mWorkD.cal.sur.dbBoardPosY.ToString();
		textBox124.Text = mWorkD.cal.sur.dbBoardHeight.ToString();
		checkBox14.Checked = mWorkD.cal.bot.bBottUsed;
		checkBox8.Checked = mWorkD.cal.bot.bGridUsed;
		textBox97.Text = mWorkD.cal.bot.dbHeight.ToString();
		textBox102.Text = mWorkD.cal.bot.dbGlueWidth.ToString();
		textBox103.Text = ((double)mWorkD.cal.bot.iSpeed / 60.0).ToString();
		textBox33.Text = mWorkD.cal.bot.dbInWidth.ToString();
		textBox71.Text = mWorkD.cal.bot.dbHeight2.ToString();
		textBox70.Text = mWorkD.cal.bot.dbGlueWidth2.ToString();
		textBox47.Text = ((double)mWorkD.cal.bot.iSpeed2 / 60.0).ToString();
		textBox34.Text = mWorkD.cal.bot.dbInWidth2.ToString();
		checkBox15.Checked = mWorkD.cal.pan.bUsedFlower;
		checkBox1.Checked = mWorkD.cal.pan.bUsedFill;
		radioButton9.Checked = (mWorkD.cal.pan.bLineSide ? true : false);
		radioButton10.Checked = !mWorkD.cal.pan.bLineSide;
		textBox104.Text = mWorkD.cal.pan.dbHeight.ToString();
		textBox111.Text = mWorkD.cal.pan.dbWidth.ToString();
		textBox36.Text = mWorkD.cal.pan.dbThickBot.ToString();
		textBox93.Text = ((double)mWorkD.cal.pan.iSpeed / 60.0).ToString();
		textBox107.Text = mWorkD.cal.pan.dbGlueWidth.ToString();
		checkBox19.Checked = mWorkD.cal.bas.bUsed[0];
		radioButton6.Checked = mWorkD.cal.bas.bOutside[0];
		radioButton5.Checked = !mWorkD.cal.bas.bOutside[0];
		textBox52.Text = mWorkD.cal.bas.dbAlignment[0].ToString();
		textBox53.Text = mWorkD.cal.bas.strCurPathBasplate[0];
		checkBox20.Checked = mWorkD.cal.bas.bUsed[1];
		radioButton12.Checked = mWorkD.cal.bas.bOutside[1];
		radioButton11.Checked = !mWorkD.cal.bas.bOutside[1];
		textBox73.Text = mWorkD.cal.bas.dbAlignment[1].ToString();
		textBox54.Text = mWorkD.cal.bas.strCurPathBasplate[1];
		checkBox18.Checked = mWorkD.cal.con.bUsed;
		radioButton7.Checked = (mWorkD.cal.con.bType ? true : false);
		radioButton8.Checked = !mWorkD.cal.con.bType;
		textBox92.Text = mWorkD.cal.con.dbWidth.ToString();
		textBox91.Text = mWorkD.cal.con.dbHeight.ToString();
		textBox90.Text = mWorkD.cal.con.dbHeightLow.ToString();
		textBox115.Text = mWorkD.cal.con.dbOffsetSupport.ToString();
		textBox55.Text = mWorkD.cal.con.dbRow.ToString();
	}

	public void TextComponentGet()
	{
		mWorkD.cal.let.iSideLineSel = comboBox2.SelectedIndex;
		mWorkD.cal.bot.iExtruder = comboBox1.SelectedIndex;
		mWorkD.cal.bot.iExtruder2 = comboBox3.SelectedIndex;
		mWorkD.cal.pan.iExtruder = comboBox4.SelectedIndex;
		mWorkD.cal.bot.iType = comboBox5.SelectedIndex;
		mWorkD.cal.bot.iType2 = comboBox6.SelectedIndex;
		mWorkD.cal.let.bPrintDir = (radioButton1.Checked ? true : false);
		mWorkD.cal.let.dbHeightShell = double.Parse(textBox6.Text);
		mWorkD.cal.let.dbWidthSide = double.Parse(textBox8.Text);
		mWorkD.cal.let.dbHeightTop = double.Parse(textBox10.Text);
		mWorkD.cal.let.dbHeightLow = double.Parse(textBox9.Text);
		mWorkD.cal.let.dbHeightLayer = double.Parse(textBox14.Text);
		mWorkD.cal.let.dbOffsetPreSide = double.Parse(textBox13.Text);
		mWorkD.cal.let.iNumPreSide = int.Parse(textBox78.Text);
		mWorkD.cal.let.dbWidthKnife = double.Parse(textBox12.Text);
		mWorkD.cal.let.dbThicknessOrigin = double.Parse(textBox11.Text);
		mWorkD.cal.let.dbThicknessCompensate = double.Parse(textBox15.Text);
		mWorkD.cal.let.iThichnessCount = int.Parse(textBox1.Text);
		mWorkD.cal.let.dbThichnessHeight = double.Parse(textBox114.Text);
		mWorkD.cal.let.dbThichnessOffset = double.Parse(textBox113.Text);
		mWorkD.cal.let.dbHeightPin = double.Parse(textBox112.Text);
		mWorkD.cal.let.dbWidthSidePin = double.Parse(textBox110.Text);
		mWorkD.cal.col.iLayerNum = int.Parse(textBox17.Text);
		mWorkD.cal.col.dbLayerOffset = double.Parse(textBox18.Text);
		mWorkD.cal.col.dbLayerHeight[0] = double.Parse(textBox16.Text);
		mWorkD.cal.col.dbLayerHeight[1] = double.Parse(textBox19.Text);
		mWorkD.cal.col.dbLayerHeight[2] = double.Parse(textBox21.Text);
		mWorkD.cal.col.dbLayerHeight[3] = double.Parse(textBox23.Text);
		mWorkD.cal.col.dbLayerHeight[4] = double.Parse(textBox24.Text);
		mWorkD.cal.col.dbLayerHeight[5] = double.Parse(textBox22.Text);
		mWorkD.cal.col.dbLayerHeight[6] = double.Parse(textBox20.Text);
		mWorkD.cal.col.iLayerGlueNo[0] = int.Parse(textBox25.Text);
		mWorkD.cal.col.iLayerGlueNo[1] = int.Parse(textBox26.Text);
		mWorkD.cal.col.iLayerGlueNo[2] = int.Parse(textBox28.Text);
		mWorkD.cal.col.iLayerGlueNo[3] = int.Parse(textBox30.Text);
		mWorkD.cal.col.iLayerGlueNo[4] = int.Parse(textBox31.Text);
		mWorkD.cal.col.iLayerGlueNo[5] = int.Parse(textBox29.Text);
		mWorkD.cal.col.iLayerGlueNo[6] = int.Parse(textBox27.Text);
		for (int i = 0; i < 7; i++)
		{
			if (mWorkD.cal.col.iLayerGlueNo[i] < 1 || mWorkD.cal.col.iLayerGlueNo[i] > 8)
			{
				mWorkD.cal.col.iLayerGlueNo[i] = 1;
			}
		}
		mWorkD.cal.col.bNozzleUsed = checkBox2.Checked;
		mWorkD.cal.col.dbNozzleOffset = double.Parse(textBox119.Text);
		mWorkD.cal.col.iNozzleCount = int.Parse(textBox118.Text);
		mWorkD.cal.col.iSpeed = (int)(double.Parse(textBox122.Text) * 60.0);
		mWorkD.cal.col.dbGlueWidth = double.Parse(textBox123.Text);
		mWorkD.cal.foo.bUsed[0] = checkBox4.Checked;
		mWorkD.cal.foo.bUsed[1] = checkBox5.Checked;
		mWorkD.cal.foo.bUsed[2] = checkBox6.Checked;
		mWorkD.cal.foo.bUsed[3] = checkBox16.Checked;
		mWorkD.cal.foo.bUsed[4] = checkBox10.Checked;
		mWorkD.cal.foo.bUsed[5] = checkBox13.Checked;
		mWorkD.cal.foo.bUsed[6] = checkBox17.Checked;
		mWorkD.cal.foo.dbPos[0] = double.Parse(textBox58.Text);
		mWorkD.cal.foo.dbPos[1] = double.Parse(textBox56.Text);
		mWorkD.cal.foo.dbPos[2] = double.Parse(textBox62.Text);
		mWorkD.cal.foo.dbPos[3] = double.Parse(textBox48.Text);
		mWorkD.cal.foo.dbPos[4] = double.Parse(textBox46.Text);
		mWorkD.cal.foo.dbPos[5] = double.Parse(textBox44.Text);
		mWorkD.cal.foo.dbPos[6] = double.Parse(textBox51.Text);
		mWorkD.cal.foo.dbHeight[0] = double.Parse(textBox57.Text);
		mWorkD.cal.foo.dbHeight[1] = double.Parse(textBox40.Text);
		mWorkD.cal.foo.dbHeight[2] = double.Parse(textBox61.Text);
		mWorkD.cal.foo.dbHeight[3] = double.Parse(textBox45.Text);
		mWorkD.cal.foo.dbHeight[4] = double.Parse(textBox43.Text);
		mWorkD.cal.foo.dbHeight[5] = double.Parse(textBox41.Text);
		mWorkD.cal.foo.dbHeight[6] = double.Parse(textBox50.Text);
		mWorkD.cal.foo.dbWidth[0] = double.Parse(textBox38.Text);
		mWorkD.cal.foo.dbWidth[1] = double.Parse(textBox7.Text);
		mWorkD.cal.foo.dbWidth[2] = double.Parse(textBox59.Text);
		mWorkD.cal.foo.dbWidth[3] = double.Parse(textBox42.Text);
		mWorkD.cal.foo.dbWidth[4] = double.Parse(textBox37.Text);
		mWorkD.cal.foo.dbWidth[5] = double.Parse(textBox39.Text);
		mWorkD.cal.foo.dbWidth[6] = double.Parse(textBox49.Text);
		mWorkD.cal.foo.iSpeed = (int)(double.Parse(textBox66.Text) * 60.0);
		mWorkD.cal.foo.dbGlueOffsetXY = double.Parse(textBox65.Text);
		mWorkD.cal.foo.dbGlueWidth = double.Parse(textBox64.Text);
		mWorkD.cal.foo.dbGlueThickness = double.Parse(textBox117.Text);
		mWorkD.cal.pre.dbCurlWidth = double.Parse(textBox82.Text);
		mWorkD.cal.pre.dbCurlPressureWidth = double.Parse(textBox69.Text);
		mWorkD.cal.pre.dbCurlGlueWidth = double.Parse(textBox68.Text);
		mWorkD.cal.pre.iSpeed = (int)(double.Parse(textBox67.Text) * 60.0);
		mWorkD.cal.pre.dbCurlHeight = double.Parse(textBox63.Text);
		mWorkD.cal.pre.bCurlUsedOut = checkBox9.Checked;
		mWorkD.cal.pre.bCurlUsedIn = checkBox11.Checked;
		mWorkD.cal.pre.dbCurlLong = double.Parse(textBox77.Text);
		mWorkD.cal.pre.dbCurlGap = double.Parse(textBox76.Text);
		mWorkD.cal.sur.bUsedFlat = checkBox12.Checked;
		mWorkD.cal.sur.bUsedSharp = checkBox7.Checked;
		mWorkD.cal.sur.bOutside = (radioButton3.Checked ? true : false);
		mWorkD.cal.sur.dbHeight1 = double.Parse(textBox74.Text);
		mWorkD.cal.sur.dbHeight2 = double.Parse(textBox75.Text);
		mWorkD.cal.sur.dbWidth = double.Parse(textBox83.Text);
		mWorkD.cal.sur.iSpeed = (int)(double.Parse(textBox85.Text) * 60.0);
		mWorkD.cal.sur.dbOffsetFlat = double.Parse(textBox87.Text);
		mWorkD.cal.sur.dbOffsetSharp = double.Parse(textBox35.Text);
		mWorkD.cal.sur.dbGlueWidth = double.Parse(textBox86.Text);
		mWorkD.cal.sur.bUsedBoard = checkBox3.Checked;
		mWorkD.cal.sur.dbBoardPosX = double.Parse(textBox129.Text);
		mWorkD.cal.sur.dbBoardPosY = double.Parse(textBox128.Text);
		mWorkD.cal.sur.dbBoardHeight = double.Parse(textBox124.Text);
		mWorkD.cal.bot.bBottUsed = checkBox14.Checked;
		mWorkD.cal.bot.bGridUsed = checkBox8.Checked;
		if (mWorkD.cal.bot.bBottUsed || mWorkD.cal.bot.bGridUsed)
		{
			mWorkD.cal.bot.bUsed = true;
		}
		else
		{
			mWorkD.cal.bot.bUsed = false;
		}
		mWorkD.cal.bot.dbHeight = double.Parse(textBox97.Text);
		mWorkD.cal.bot.dbGlueWidth = double.Parse(textBox102.Text);
		mWorkD.cal.bot.iSpeed = (int)(double.Parse(textBox103.Text) * 60.0);
		mWorkD.cal.bot.dbInWidth = double.Parse(textBox33.Text);
		mWorkD.cal.bot.dbHeight2 = double.Parse(textBox71.Text);
		mWorkD.cal.bot.dbGlueWidth2 = double.Parse(textBox70.Text);
		mWorkD.cal.bot.iSpeed2 = (int)(double.Parse(textBox47.Text) * 60.0);
		mWorkD.cal.bot.dbInWidth2 = double.Parse(textBox34.Text);
		mWorkD.cal.pan.bUsedFlower = checkBox15.Checked;
		mWorkD.cal.pan.bUsedFill = checkBox1.Checked;
		mWorkD.cal.pan.bLineSide = (radioButton9.Checked ? true : false);
		mWorkD.cal.pan.dbHeight = double.Parse(textBox104.Text);
		mWorkD.cal.pan.dbWidth = double.Parse(textBox111.Text);
		mWorkD.cal.pan.dbThickBot = double.Parse(textBox36.Text);
		mWorkD.cal.pan.iSpeed = (int)(double.Parse(textBox93.Text) * 60.0);
		mWorkD.cal.pan.dbGlueWidth = double.Parse(textBox107.Text);
		mWorkD.cal.bas.bUsed[0] = checkBox19.Checked;
		mWorkD.cal.bas.bOutside[0] = (radioButton6.Checked ? true : false);
		mWorkD.cal.bas.dbAlignment[0] = double.Parse(textBox52.Text);
		mWorkD.cal.bas.strCurPathBasplate[0] = textBox53.Text;
		mWorkD.cal.bas.bUsed[1] = checkBox20.Checked;
		mWorkD.cal.bas.bOutside[1] = (radioButton12.Checked ? true : false);
		mWorkD.cal.bas.dbAlignment[1] = double.Parse(textBox73.Text);
		mWorkD.cal.bas.strCurPathBasplate[1] = textBox54.Text;
		mWorkD.cal.con.bUsed = checkBox18.Checked;
		mWorkD.cal.con.bType = (radioButton7.Checked ? true : false);
		mWorkD.cal.con.dbWidth = double.Parse(textBox92.Text);
		mWorkD.cal.con.dbHeight = double.Parse(textBox91.Text);
		mWorkD.cal.con.dbHeightLow = double.Parse(textBox90.Text);
		mWorkD.cal.con.dbOffsetSupport = double.Parse(textBox115.Text);
		mWorkD.cal.con.dbRow = double.Parse(textBox55.Text);
	}

	public void writeGcodePara()
	{
		string iniPath = Application.StartupPath + "\\GcodePara.ini";
		IniFile iniFile = null;
		iniFile = new IniFile(iniPath);
		iniFile.writeIni("letterShell", "iSideLineSel", mWorkD.cal.let.iSideLineSel.ToString());
		iniFile.writeIni("letterShell", "bPrintDir", mWorkD.cal.let.bPrintDir.ToString());
		iniFile.writeIni("letterShell", "dbHeightShell", mWorkD.cal.let.dbHeightShell.ToString());
		iniFile.writeIni("letterShell", "dbWidthSide", mWorkD.cal.let.dbWidthSide.ToString());
		iniFile.writeIni("letterShell", "dbHeightTop", mWorkD.cal.let.dbHeightTop.ToString());
		iniFile.writeIni("letterShell", "dbHeightLow", mWorkD.cal.let.dbHeightLow.ToString());
		iniFile.writeIni("letterShell", "dbHeightLayer", mWorkD.cal.let.dbHeightLayer.ToString());
		iniFile.writeIni("letterShell", "dbOffsetPreSide", mWorkD.cal.let.dbOffsetPreSide.ToString());
		iniFile.writeIni("letterShell", "iNumPreSide", mWorkD.cal.let.iNumPreSide.ToString());
		iniFile.writeIni("letterShell", "dbWidthKnife", mWorkD.cal.let.dbWidthKnife.ToString());
		iniFile.writeIni("letterShell", "dbThicknessOrigin", mWorkD.cal.let.dbThicknessOrigin.ToString());
		iniFile.writeIni("letterShell", "dbThicknessCompensate", mWorkD.cal.let.dbThicknessCompensate.ToString());
		iniFile.writeIni("letterShell", "iThichnessCount", mWorkD.cal.let.iThichnessCount.ToString());
		iniFile.writeIni("letterShell", "dbThichnessHeight", mWorkD.cal.let.dbThichnessHeight.ToString());
		iniFile.writeIni("letterShell", "dbThichnessOffset", mWorkD.cal.let.dbThichnessOffset.ToString());
		iniFile.writeIni("letterShell", "dbHeightPin", mWorkD.cal.let.dbHeightPin.ToString());
		iniFile.writeIni("letterShell", "dbWidthSidePin", mWorkD.cal.let.dbWidthSidePin.ToString());
		iniFile.writeIni("letterShell", "sCurFileName", mWorkD.cal.let.sCurFileName);
		iniFile.writeIni("colorControl", "iLayerNum", mWorkD.cal.col.iLayerNum.ToString());
		iniFile.writeIni("colorControl", "dbLayerOffset", mWorkD.cal.col.dbLayerOffset.ToString());
		iniFile.writeIni("colorControl", "dbLayerHeight[0]", mWorkD.cal.col.dbLayerHeight[0].ToString());
		iniFile.writeIni("colorControl", "dbLayerHeight[1]", mWorkD.cal.col.dbLayerHeight[1].ToString());
		iniFile.writeIni("colorControl", "dbLayerHeight[2]", mWorkD.cal.col.dbLayerHeight[2].ToString());
		iniFile.writeIni("colorControl", "dbLayerHeight[3]", mWorkD.cal.col.dbLayerHeight[3].ToString());
		iniFile.writeIni("colorControl", "dbLayerHeight[4]", mWorkD.cal.col.dbLayerHeight[4].ToString());
		iniFile.writeIni("colorControl", "dbLayerHeight[5]", mWorkD.cal.col.dbLayerHeight[5].ToString());
		iniFile.writeIni("colorControl", "dbLayerHeight[6]", mWorkD.cal.col.dbLayerHeight[6].ToString());
		iniFile.writeIni("colorControl", "iLayerGlueNo[0]", mWorkD.cal.col.iLayerGlueNo[0].ToString());
		iniFile.writeIni("colorControl", "iLayerGlueNo[1]", mWorkD.cal.col.iLayerGlueNo[1].ToString());
		iniFile.writeIni("colorControl", "iLayerGlueNo[2]", mWorkD.cal.col.iLayerGlueNo[2].ToString());
		iniFile.writeIni("colorControl", "iLayerGlueNo[3]", mWorkD.cal.col.iLayerGlueNo[3].ToString());
		iniFile.writeIni("colorControl", "iLayerGlueNo[4]", mWorkD.cal.col.iLayerGlueNo[4].ToString());
		iniFile.writeIni("colorControl", "iLayerGlueNo[5]", mWorkD.cal.col.iLayerGlueNo[5].ToString());
		iniFile.writeIni("colorControl", "iLayerGlueNo[6]", mWorkD.cal.col.iLayerGlueNo[6].ToString());
		iniFile.writeIni("colorControl", "bNozzleUsed", mWorkD.cal.col.bNozzleUsed.ToString());
		iniFile.writeIni("colorControl", "dbNozzleOffset", mWorkD.cal.col.dbNozzleOffset.ToString());
		iniFile.writeIni("colorControl", "iNozzleCount", mWorkD.cal.col.iNozzleCount.ToString());
		iniFile.writeIni("colorControl", "iSpeed", mWorkD.cal.col.iSpeed.ToString());
		iniFile.writeIni("colorControl", "dbGlueWidth", mWorkD.cal.col.dbGlueWidth.ToString());
		iniFile.writeIni("footStep", "bUsed[0]", mWorkD.cal.foo.bUsed[0].ToString());
		iniFile.writeIni("footStep", "bUsed[1]", mWorkD.cal.foo.bUsed[1].ToString());
		iniFile.writeIni("footStep", "bUsed[2]", mWorkD.cal.foo.bUsed[2].ToString());
		iniFile.writeIni("footStep", "bUsed[3]", mWorkD.cal.foo.bUsed[3].ToString());
		iniFile.writeIni("footStep", "bUsed[4]", mWorkD.cal.foo.bUsed[4].ToString());
		iniFile.writeIni("footStep", "bUsed[5]", mWorkD.cal.foo.bUsed[5].ToString());
		iniFile.writeIni("footStep", "bUsed[6]", mWorkD.cal.foo.bUsed[6].ToString());
		iniFile.writeIni("footStep", "dbPos[0]", mWorkD.cal.foo.dbPos[0].ToString());
		iniFile.writeIni("footStep", "dbPos[1]", mWorkD.cal.foo.dbPos[1].ToString());
		iniFile.writeIni("footStep", "dbPos[2]", mWorkD.cal.foo.dbPos[2].ToString());
		iniFile.writeIni("footStep", "dbPos[3]", mWorkD.cal.foo.dbPos[3].ToString());
		iniFile.writeIni("footStep", "dbPos[4]", mWorkD.cal.foo.dbPos[4].ToString());
		iniFile.writeIni("footStep", "dbPos[5]", mWorkD.cal.foo.dbPos[5].ToString());
		iniFile.writeIni("footStep", "dbPos[6]", mWorkD.cal.foo.dbPos[6].ToString());
		iniFile.writeIni("footStep", "dbHeight[0]", mWorkD.cal.foo.dbHeight[0].ToString());
		iniFile.writeIni("footStep", "dbHeight[1]", mWorkD.cal.foo.dbHeight[1].ToString());
		iniFile.writeIni("footStep", "dbHeight[2]", mWorkD.cal.foo.dbHeight[2].ToString());
		iniFile.writeIni("footStep", "dbHeight[3]", mWorkD.cal.foo.dbHeight[3].ToString());
		iniFile.writeIni("footStep", "dbHeight[4]", mWorkD.cal.foo.dbHeight[4].ToString());
		iniFile.writeIni("footStep", "dbHeight[5]", mWorkD.cal.foo.dbHeight[5].ToString());
		iniFile.writeIni("footStep", "dbHeight[6]", mWorkD.cal.foo.dbHeight[6].ToString());
		iniFile.writeIni("footStep", "dbWidth[0]", mWorkD.cal.foo.dbWidth[0].ToString());
		iniFile.writeIni("footStep", "dbWidth[1]", mWorkD.cal.foo.dbWidth[1].ToString());
		iniFile.writeIni("footStep", "dbWidth[2]", mWorkD.cal.foo.dbWidth[2].ToString());
		iniFile.writeIni("footStep", "dbWidth[3]", mWorkD.cal.foo.dbWidth[3].ToString());
		iniFile.writeIni("footStep", "dbWidth[4]", mWorkD.cal.foo.dbWidth[4].ToString());
		iniFile.writeIni("footStep", "dbWidth[5]", mWorkD.cal.foo.dbWidth[5].ToString());
		iniFile.writeIni("footStep", "dbWidth[6]", mWorkD.cal.foo.dbWidth[6].ToString());
		iniFile.writeIni("footStep", "iSpeed", mWorkD.cal.foo.iSpeed.ToString());
		iniFile.writeIni("footStep", "dbGlueOffsetXY", mWorkD.cal.foo.dbGlueOffsetXY.ToString());
		iniFile.writeIni("footStep", "dbGlueWidth", mWorkD.cal.foo.dbGlueWidth.ToString());
		iniFile.writeIni("footStep", "dbGlueThickness", mWorkD.cal.foo.dbGlueThickness.ToString());
		iniFile.writeIni("preventCurl", "dbCurlWidth", mWorkD.cal.pre.dbCurlWidth.ToString());
		iniFile.writeIni("preventCurl", "dbCurlPressureWidth", mWorkD.cal.pre.dbCurlPressureWidth.ToString());
		iniFile.writeIni("preventCurl", "dbCurlGlueWidth", mWorkD.cal.pre.dbCurlGlueWidth.ToString());
		iniFile.writeIni("preventCurl", "iSpeed", mWorkD.cal.pre.iSpeed.ToString());
		iniFile.writeIni("preventCurl", "dbCurlHeight", mWorkD.cal.pre.dbCurlHeight.ToString());
		iniFile.writeIni("preventCurl", "bCurlUsedOut", mWorkD.cal.pre.bCurlUsedOut.ToString());
		iniFile.writeIni("preventCurl", "bCurlUsedIn", mWorkD.cal.pre.bCurlUsedIn.ToString());
		iniFile.writeIni("preventCurl", "dbCurlLong", mWorkD.cal.pre.dbCurlLong.ToString());
		iniFile.writeIni("preventCurl", "dbCurlGap", mWorkD.cal.pre.dbCurlGap.ToString());
		iniFile.writeIni("surroundSide", "bUsedFlat", mWorkD.cal.sur.bUsedFlat.ToString());
		iniFile.writeIni("surroundSide", "bUsedSharp", mWorkD.cal.sur.bUsedSharp.ToString());
		iniFile.writeIni("surroundSide", "bOutside", mWorkD.cal.sur.bOutside.ToString());
		iniFile.writeIni("surroundSide", "dbHeight1", mWorkD.cal.sur.dbHeight1.ToString());
		iniFile.writeIni("surroundSide", "dbHeight2", mWorkD.cal.sur.dbHeight2.ToString());
		iniFile.writeIni("surroundSide", "dbWidth", mWorkD.cal.sur.dbWidth.ToString());
		iniFile.writeIni("surroundSide", "dbWtop", mWorkD.cal.sur.dbWtop.ToString());
		iniFile.writeIni("surroundSide", "dbWbottom", mWorkD.cal.sur.dbWbottom.ToString());
		iniFile.writeIni("surroundSide", "iSpeed", mWorkD.cal.sur.iSpeed.ToString());
		iniFile.writeIni("surroundSide", "dbOffsetFlat", mWorkD.cal.sur.dbOffsetFlat.ToString());
		iniFile.writeIni("surroundSide", "dbOffsetSharp", mWorkD.cal.sur.dbOffsetSharp.ToString());
		iniFile.writeIni("surroundSide", "dbGlueWidth", mWorkD.cal.sur.dbGlueWidth.ToString());
		iniFile.writeIni("surroundSide", "bUsedBoard", mWorkD.cal.sur.bUsedBoard.ToString());
		iniFile.writeIni("surroundSide", "dbBoardPosX", mWorkD.cal.sur.dbBoardPosX.ToString());
		iniFile.writeIni("surroundSide", "dbBoardPosY", mWorkD.cal.sur.dbBoardPosY.ToString());
		iniFile.writeIni("surroundSide", "dbBoardHeight", mWorkD.cal.sur.dbBoardHeight.ToString());
		iniFile.writeIni("bottomFill", "bUsed", mWorkD.cal.bot.bUsed.ToString());
		iniFile.writeIni("bottomFill", "bBottUsed", mWorkD.cal.bot.bBottUsed.ToString());
		iniFile.writeIni("bottomFill", "bGridUsed", mWorkD.cal.bot.bGridUsed.ToString());
		iniFile.writeIni("bottomFill", "dbHeight", mWorkD.cal.bot.dbHeight.ToString());
		iniFile.writeIni("bottomFill", "dbDistance", mWorkD.cal.bot.dbDistance.ToString());
		iniFile.writeIni("bottomFill", "iType", mWorkD.cal.bot.iType.ToString());
		iniFile.writeIni("bottomFill", "dbGlueWidth", mWorkD.cal.bot.dbGlueWidth.ToString());
		iniFile.writeIni("bottomFill", "iSpeed", mWorkD.cal.bot.iSpeed.ToString());
		iniFile.writeIni("bottomFill", "iExtruder", mWorkD.cal.bot.iExtruder.ToString());
		iniFile.writeIni("bottomFill", "dbInWidth", mWorkD.cal.bot.dbInWidth.ToString());
		iniFile.writeIni("bottomFill", "dbHeight2", mWorkD.cal.bot.dbHeight2.ToString());
		iniFile.writeIni("bottomFill", "dbDistance2", mWorkD.cal.bot.dbDistance2.ToString());
		iniFile.writeIni("bottomFill", "iType2", mWorkD.cal.bot.iType2.ToString());
		iniFile.writeIni("bottomFill", "dbGlueWidth2", mWorkD.cal.bot.dbGlueWidth2.ToString());
		iniFile.writeIni("bottomFill", "iSpeed2", mWorkD.cal.bot.iSpeed2.ToString());
		iniFile.writeIni("bottomFill", "iExtruder2", mWorkD.cal.bot.iExtruder2.ToString());
		iniFile.writeIni("bottomFill", "dbInWidth2", mWorkD.cal.bot.dbInWidth2.ToString());
		iniFile.writeIni("panelFill", "bUsedFlower", mWorkD.cal.pan.bUsedFlower.ToString());
		iniFile.writeIni("panelFill", "bUsedFill", mWorkD.cal.pan.bUsedFill.ToString());
		iniFile.writeIni("panelFill", "bLineSide", mWorkD.cal.pan.bLineSide.ToString());
		iniFile.writeIni("panelFill", "dbHeight", mWorkD.cal.pan.dbHeight.ToString());
		iniFile.writeIni("panelFill", "dbWidth", mWorkD.cal.pan.dbWidth.ToString());
		iniFile.writeIni("panelFill", "dbThickBot", mWorkD.cal.pan.dbThickBot.ToString());
		iniFile.writeIni("panelFill", "iSpeed", mWorkD.cal.pan.iSpeed.ToString());
		iniFile.writeIni("panelFill", "dbGlueWidth", mWorkD.cal.pan.dbGlueWidth.ToString());
		iniFile.writeIni("panelFill", "iExtruder", mWorkD.cal.pan.iExtruder.ToString());
		iniFile.writeIni("baseplateGet", "bUsed[0]", mWorkD.cal.bas.bUsed[0].ToString());
		iniFile.writeIni("baseplateGet", "bOutside[0]", mWorkD.cal.bas.bOutside[0].ToString());
		iniFile.writeIni("baseplateGet", "dbAlignment[0]", mWorkD.cal.bas.dbAlignment[0].ToString());
		iniFile.writeIni("baseplateGet", "strCurPathBasplate[0]", mWorkD.cal.bas.strCurPathBasplate[0].ToString());
		iniFile.writeIni("baseplateGet", "bUsed[1]", mWorkD.cal.bas.bUsed[1].ToString());
		iniFile.writeIni("baseplateGet", "bOutside[1]", mWorkD.cal.bas.bOutside[1].ToString());
		iniFile.writeIni("baseplateGet", "dbAlignment[1]", mWorkD.cal.bas.dbAlignment[1].ToString());
		iniFile.writeIni("baseplateGet", "strCurPathBasplate[1]", mWorkD.cal.bas.strCurPathBasplate[1].ToString());
		iniFile.writeIni("connectWord", "bUsed", mWorkD.cal.con.bUsed.ToString());
		iniFile.writeIni("connectWord", "bType", mWorkD.cal.con.bType.ToString());
		iniFile.writeIni("connectWord", "dbWidth", mWorkD.cal.con.dbWidth.ToString());
		iniFile.writeIni("connectWord", "dbHeight", mWorkD.cal.con.dbHeight.ToString());
		iniFile.writeIni("connectWord", "dbHeightLow", mWorkD.cal.con.dbHeightLow.ToString());
		iniFile.writeIni("connectWord", "dbOffsetSupport", mWorkD.cal.con.dbOffsetSupport.ToString());
		iniFile.writeIni("connectWord", "dbRow", mWorkD.cal.con.dbRow.ToString());
		iniFile.writeIni("printf3D_base", "strCurFilePath", mWorkD.pri.pri.strCurFilePath.ToString());
		iniFile.writeIni("printf3D_base", "iSpeedWork", mWorkD.pri.pri.iSpeedWork.ToString());
		iniFile.writeIni("printf3D_base", "iSpeedZ", mWorkD.pri.pri.iSpeedZ.ToString());
		iniFile.writeIni("printf3D_base", "iSpeedGlueAhead", mWorkD.pri.pri.iSpeedGlueAhead.ToString());
		iniFile.writeIni("printf3D_base", "iSpeedGlueBack", mWorkD.pri.pri.iSpeedGlueBack.ToString());
		iniFile.writeIni("printf3D_base", "iSpeedFirstLayer", mWorkD.pri.pri.iSpeedFirstLayer.ToString());
		iniFile.writeIni("printf3D_base", "dbDisClear", mWorkD.pri.pri.dbDisClear.ToString());
		iniFile.writeIni("printf3D_base", "iSpeedIdle", mWorkD.pri.pri.iSpeedIdle.ToString());
		iniFile.writeIni("printf3D_base", "dbHeightIdleSta", mWorkD.pri.pri.dbHeightIdleSta.ToString());
		iniFile.writeIni("printf3D_base", "dbHeightIdle", mWorkD.pri.pri.dbHeightIdle.ToString());
		iniFile.writeIni("printf3D_base", "dbDisIdle", mWorkD.pri.pri.dbDisIdle.ToString());
		iniFile.writeIni("printf3D_base", "dbEndPosGluePoint", mWorkD.pri.pri.dbEndPosGluePoint.ToString());
		iniFile.writeIni("printf3D_base", "iT0", mWorkD.pri.pri.iT0.ToString());
		iniFile.writeIni("printf3D_base", "iT1", mWorkD.pri.pri.iT1.ToString());
		iniFile.writeIni("printf3D_base", "bHeadTear", mWorkD.pri.pri.bHeadTear.ToString());
		iniFile.writeIni("printf3D_base", "bNonPullback", mWorkD.pri.pri.bNonPullback.ToString());
		iniFile.writeIni("printf3D_base", "dbDisEarlyOff", mWorkD.pri.pri.dbDisEarlyOff.ToString());
		iniFile.writeIni("printf3D_base", "iMachineSel", mWorkD.pri.pri.iMachineSel.ToString());
		iniFile.writeIni("gluePara", "dbStuffWidth", mWorkD.pri.glu.dbStuffWidth.ToString());
		iniFile.writeIni("gluePara", "dbDisGlueBack", mWorkD.pri.glu.dbDisGlueBack.ToString());
		iniFile.writeIni("gluePara", "dbCompensateNear[0]", mWorkD.pri.glu.dbCompensateNear[0].ToString());
		iniFile.writeIni("gluePara", "dbCompensateFar[0]", mWorkD.pri.glu.dbCompensateFar[0].ToString());
		iniFile.writeIni("gluePara", "dbCompensateDis[0]", mWorkD.pri.glu.dbCompensateDis[0].ToString());
		iniFile.writeIni("gluePara", "dbCompensateNear[1]", mWorkD.pri.glu.dbCompensateNear[1].ToString());
		iniFile.writeIni("gluePara", "dbCompensateFar[1]", mWorkD.pri.glu.dbCompensateFar[1].ToString());
		iniFile.writeIni("gluePara", "dbCompensateDis[1]", mWorkD.pri.glu.dbCompensateDis[1].ToString());
		iniFile.writeIni("gluePara", "dbCompensateNear[2]", mWorkD.pri.glu.dbCompensateNear[2].ToString());
		iniFile.writeIni("gluePara", "dbCompensateFar[2]", mWorkD.pri.glu.dbCompensateFar[2].ToString());
		iniFile.writeIni("gluePara", "dbCompensateDis[2]", mWorkD.pri.glu.dbCompensateDis[2].ToString());
		iniFile.writeIni("gluePara", "iSpeedColorSwitch", mWorkD.pri.glu.iSpeedColorSwitch.ToString());
		iniFile.writeIni("gluePara", "iSpeedColorBack", mWorkD.pri.glu.iSpeedColorBack.ToString());
		iniFile.writeIni("gluePara", "dbDisColorBack", mWorkD.pri.glu.dbDisColorBack.ToString());
		iniFile.writeIni("gluePara", "dbCompensateColor", mWorkD.pri.glu.dbCompensateColor.ToString());
		iniFile.writeIni("gluePara", "dbPointGap", mWorkD.pri.glu.dbPointGap.ToString());
		iniFile.existINIFile();
	}

	public void readMachineP()
	{
		try
		{
			string text = Application.StartupPath + "\\Serial.ini";
			if (File.Exists(text))
			{
				IniFile iniFile = new IniFile(text);
				mWorkD.cup.MachineSizeX = Convert.ToInt32(iniFile.readIni("MachineP", "MachineSizeX"));
				mWorkD.cup.MachineSizeY = Convert.ToInt32(iniFile.readIni("MachineP", "MachineSizeY"));
				mWorkD.cup.xBJJL = Convert.ToDouble(iniFile.readIni("MachineP", "xBJJL"));
				mWorkD.cup.yBJJL = Convert.ToDouble(iniFile.readIni("MachineP", "yBJJL"));
				mWorkD.cup.xTXJJ = Convert.ToDouble(iniFile.readIni("MachineP", "xTXJJ"));
				mWorkD.cup.yTXJJ = Convert.ToDouble(iniFile.readIni("MachineP", "yTXJJ"));
				mWorkD.cup.dyDir = Convert.ToInt32(iniFile.readIni("MachineP", "dyDir"));
				mWorkD.cup.TCBJ = Convert.ToDouble(iniFile.readIni("MachineP", "TCBJ"));
				mWorkD.cup.TCBJDis = Convert.ToDouble(iniFile.readIni("MachineP", "TCBJDis"));
				mWorkD.cup.TCBJDis2 = Convert.ToDouble(iniFile.readIni("MachineP", "TCBJDis2"));
				mWorkD.cup.TCJD = Convert.ToDouble(iniFile.readIni("MachineP", "TCJD"));
				mWorkD.cup.LJCYN = Convert.ToInt32(iniFile.readIni("MachineP", "LJCYN"));
				mWorkD.cup.MBCYN = Convert.ToInt32(iniFile.readIni("MachineP", "MBCYN"));
				mWorkD.cup.TCBJMB = Convert.ToDouble(iniFile.readIni("MachineP", "TCBJMB"));
				mWorkD.cup.TCBJDisMB = Convert.ToDouble(iniFile.readIni("MachineP", "TCBJDisMB"));
				mWorkD.cup.TCBJDis2MB = Convert.ToDouble(iniFile.readIni("MachineP", "TCBJDis2MB"));
				mWorkD.cup.TCJDMB = Convert.ToDouble(iniFile.readIni("MachineP", "TCJDMB"));
				mWorkD.cup.LJCYNMB = Convert.ToInt32(iniFile.readIni("MachineP", "LJCYNMB"));
				mWorkD.cup.MBCYNMB = Convert.ToInt32(iniFile.readIni("MachineP", "MBCYNMB"));
				mWorkD.cup.TCBJDB = Convert.ToDouble(iniFile.readIni("MachineP", "TCBJDB"));
				mWorkD.cup.TCBJDisDB = Convert.ToDouble(iniFile.readIni("MachineP", "TCBJDisDB"));
				mWorkD.cup.TCBJDis2DB = Convert.ToDouble(iniFile.readIni("MachineP", "TCBJDis2DB"));
				mWorkD.cup.TCJDDB = Convert.ToDouble(iniFile.readIni("MachineP", "TCJDDB"));
				mWorkD.cup.LJCYNDB = Convert.ToInt32(iniFile.readIni("MachineP", "LJCYNDB"));
				mWorkD.cup.MBCYNDB = Convert.ToInt32(iniFile.readIni("MachineP", "MBCYNDB"));
			}
			else if (!bEngLanguage)
			{
				MessageBox.Show("该目录路径下找不到文件:Serial.ini");
			}
			else
			{
				MessageBox.Show("can not find the path:Serial.ini");
			}
		}
		catch (Exception)
		{
		}
	}

	public void readGcodePara()
	{
		try
		{
			string text = Application.StartupPath + "\\GcodePara.ini";
			if (File.Exists(text))
			{
				IniFile iniFile = new IniFile(text);
				mWorkD.cal.let.iSideLineSel = Convert.ToInt32(iniFile.readIni("letterShell", "iSideLineSel"));
				mWorkD.cal.let.bPrintDir = Convert.ToBoolean(iniFile.readIni("letterShell", "bPrintDir"));
				mWorkD.cal.let.dbHeightShell = Convert.ToDouble(iniFile.readIni("letterShell", "dbHeightShell"));
				mWorkD.cal.let.dbWidthSide = Convert.ToDouble(iniFile.readIni("letterShell", "dbWidthSide"));
				mWorkD.cal.let.dbHeightTop = Convert.ToDouble(iniFile.readIni("letterShell", "dbHeightTop"));
				mWorkD.cal.let.dbHeightLow = Convert.ToDouble(iniFile.readIni("letterShell", "dbHeightLow"));
				mWorkD.cal.let.dbHeightLayer = Convert.ToDouble(iniFile.readIni("letterShell", "dbHeightLayer"));
				mWorkD.cal.let.dbOffsetPreSide = Convert.ToDouble(iniFile.readIni("letterShell", "dbOffsetPreSide"));
				mWorkD.cal.let.iNumPreSide = Convert.ToInt32(iniFile.readIni("letterShell", "iNumPreSide"));
				mWorkD.cal.let.dbWidthKnife = Convert.ToDouble(iniFile.readIni("letterShell", "dbWidthKnife"));
				mWorkD.cal.let.dbThicknessOrigin = Convert.ToDouble(iniFile.readIni("letterShell", "dbThicknessOrigin"));
				mWorkD.cal.let.dbThicknessCompensate = Convert.ToDouble(iniFile.readIni("letterShell", "dbThicknessCompensate"));
				mWorkD.cal.let.iThichnessCount = Convert.ToInt32(iniFile.readIni("letterShell", "iThichnessCount"));
				mWorkD.cal.let.dbThichnessHeight = Convert.ToDouble(iniFile.readIni("letterShell", "dbThichnessHeight"));
				mWorkD.cal.let.dbThichnessOffset = Convert.ToDouble(iniFile.readIni("letterShell", "dbThichnessOffset"));
				mWorkD.cal.let.dbHeightPin = Convert.ToDouble(iniFile.readIni("letterShell", "dbHeightPin"));
				mWorkD.cal.let.dbWidthSidePin = Convert.ToDouble(iniFile.readIni("letterShell", "dbWidthSidePin"));
				mWorkD.cal.let.sCurFileName = Convert.ToString(iniFile.readIni("letterShell", "sCurFileName"));
				mWorkD.cal.col.iLayerNum = Convert.ToInt32(iniFile.readIni("colorControl", "iLayerNum"));
				mWorkD.cal.col.dbLayerOffset = Convert.ToDouble(iniFile.readIni("colorControl", "dbLayerOffset"));
				mWorkD.cal.col.dbLayerHeight[0] = Convert.ToDouble(iniFile.readIni("colorControl", "dbLayerHeight[0]"));
				mWorkD.cal.col.dbLayerHeight[1] = Convert.ToDouble(iniFile.readIni("colorControl", "dbLayerHeight[1]"));
				mWorkD.cal.col.dbLayerHeight[2] = Convert.ToDouble(iniFile.readIni("colorControl", "dbLayerHeight[2]"));
				mWorkD.cal.col.dbLayerHeight[3] = Convert.ToDouble(iniFile.readIni("colorControl", "dbLayerHeight[3]"));
				mWorkD.cal.col.dbLayerHeight[4] = Convert.ToDouble(iniFile.readIni("colorControl", "dbLayerHeight[4]"));
				mWorkD.cal.col.dbLayerHeight[5] = Convert.ToDouble(iniFile.readIni("colorControl", "dbLayerHeight[5]"));
				mWorkD.cal.col.dbLayerHeight[6] = Convert.ToDouble(iniFile.readIni("colorControl", "dbLayerHeight[6]"));
				mWorkD.cal.col.iLayerGlueNo[0] = Convert.ToInt32(iniFile.readIni("colorControl", "iLayerGlueNo[0]"));
				mWorkD.cal.col.iLayerGlueNo[1] = Convert.ToInt32(iniFile.readIni("colorControl", "iLayerGlueNo[1]"));
				mWorkD.cal.col.iLayerGlueNo[2] = Convert.ToInt32(iniFile.readIni("colorControl", "iLayerGlueNo[2]"));
				mWorkD.cal.col.iLayerGlueNo[3] = Convert.ToInt32(iniFile.readIni("colorControl", "iLayerGlueNo[3]"));
				mWorkD.cal.col.iLayerGlueNo[4] = Convert.ToInt32(iniFile.readIni("colorControl", "iLayerGlueNo[4]"));
				mWorkD.cal.col.iLayerGlueNo[5] = Convert.ToInt32(iniFile.readIni("colorControl", "iLayerGlueNo[5]"));
				mWorkD.cal.col.iLayerGlueNo[6] = Convert.ToInt32(iniFile.readIni("colorControl", "iLayerGlueNo[6]"));
				for (int i = 0; i < 7; i++)
				{
					if (mWorkD.cal.col.iLayerGlueNo[i] < 1 || mWorkD.cal.col.iLayerGlueNo[i] > 8)
					{
						mWorkD.cal.col.iLayerGlueNo[i] = 1;
					}
				}
				mWorkD.cal.col.bNozzleUsed = Convert.ToBoolean(iniFile.readIni("colorControl", "bNozzleUsed"));
				mWorkD.cal.col.dbNozzleOffset = Convert.ToDouble(iniFile.readIni("colorControl", "dbNozzleOffset"));
				mWorkD.cal.col.iNozzleCount = Convert.ToInt32(iniFile.readIni("colorControl", "iNozzleCount"));
				mWorkD.cal.col.iSpeed = Convert.ToInt32(iniFile.readIni("colorControl", "iSpeed"));
				mWorkD.cal.col.dbGlueWidth = Convert.ToDouble(iniFile.readIni("colorControl", "dbGlueWidth"));
				mWorkD.cal.foo.bUsed[0] = Convert.ToBoolean(iniFile.readIni("footStep", "bUsed[0]"));
				mWorkD.cal.foo.bUsed[1] = Convert.ToBoolean(iniFile.readIni("footStep", "bUsed[1]"));
				mWorkD.cal.foo.bUsed[2] = Convert.ToBoolean(iniFile.readIni("footStep", "bUsed[2]"));
				mWorkD.cal.foo.bUsed[3] = Convert.ToBoolean(iniFile.readIni("footStep", "bUsed[3]"));
				mWorkD.cal.foo.bUsed[4] = Convert.ToBoolean(iniFile.readIni("footStep", "bUsed[4]"));
				mWorkD.cal.foo.bUsed[5] = Convert.ToBoolean(iniFile.readIni("footStep", "bUsed[5]"));
				mWorkD.cal.foo.bUsed[6] = Convert.ToBoolean(iniFile.readIni("footStep", "bUsed[6]"));
				mWorkD.cal.foo.dbPos[0] = Convert.ToDouble(iniFile.readIni("footStep", "dbPos[0]"));
				mWorkD.cal.foo.dbPos[1] = Convert.ToDouble(iniFile.readIni("footStep", "dbPos[1]"));
				mWorkD.cal.foo.dbPos[2] = Convert.ToDouble(iniFile.readIni("footStep", "dbPos[2]"));
				mWorkD.cal.foo.dbPos[3] = Convert.ToDouble(iniFile.readIni("footStep", "dbPos[3]"));
				mWorkD.cal.foo.dbPos[4] = Convert.ToDouble(iniFile.readIni("footStep", "dbPos[4]"));
				mWorkD.cal.foo.dbPos[5] = Convert.ToDouble(iniFile.readIni("footStep", "dbPos[5]"));
				mWorkD.cal.foo.dbPos[6] = Convert.ToDouble(iniFile.readIni("footStep", "dbPos[6]"));
				mWorkD.cal.foo.dbHeight[0] = Convert.ToDouble(iniFile.readIni("footStep", "dbHeight[0]"));
				mWorkD.cal.foo.dbHeight[1] = Convert.ToDouble(iniFile.readIni("footStep", "dbHeight[1]"));
				mWorkD.cal.foo.dbHeight[2] = Convert.ToDouble(iniFile.readIni("footStep", "dbHeight[2]"));
				mWorkD.cal.foo.dbHeight[3] = Convert.ToDouble(iniFile.readIni("footStep", "dbHeight[3]"));
				mWorkD.cal.foo.dbHeight[4] = Convert.ToDouble(iniFile.readIni("footStep", "dbHeight[4]"));
				mWorkD.cal.foo.dbHeight[5] = Convert.ToDouble(iniFile.readIni("footStep", "dbHeight[5]"));
				mWorkD.cal.foo.dbHeight[6] = Convert.ToDouble(iniFile.readIni("footStep", "dbHeight[6]"));
				mWorkD.cal.foo.dbWidth[0] = Convert.ToDouble(iniFile.readIni("footStep", "dbWidth[0]"));
				mWorkD.cal.foo.dbWidth[1] = Convert.ToDouble(iniFile.readIni("footStep", "dbWidth[1]"));
				mWorkD.cal.foo.dbWidth[2] = Convert.ToDouble(iniFile.readIni("footStep", "dbWidth[2]"));
				mWorkD.cal.foo.dbWidth[3] = Convert.ToDouble(iniFile.readIni("footStep", "dbWidth[3]"));
				mWorkD.cal.foo.dbWidth[4] = Convert.ToDouble(iniFile.readIni("footStep", "dbWidth[4]"));
				mWorkD.cal.foo.dbWidth[5] = Convert.ToDouble(iniFile.readIni("footStep", "dbWidth[5]"));
				mWorkD.cal.foo.dbWidth[6] = Convert.ToDouble(iniFile.readIni("footStep", "dbWidth[6]"));
				mWorkD.cal.foo.iSpeed = Convert.ToInt32(iniFile.readIni("footStep", "iSpeed"));
				mWorkD.cal.foo.dbGlueOffsetXY = Convert.ToDouble(iniFile.readIni("footStep", "dbGlueOffsetXY"));
				mWorkD.cal.foo.dbGlueWidth = Convert.ToDouble(iniFile.readIni("footStep", "dbGlueWidth"));
				mWorkD.cal.foo.dbGlueThickness = Convert.ToDouble(iniFile.readIni("footStep", "dbGlueThickness"));
				mWorkD.cal.pre.dbCurlWidth = Convert.ToDouble(iniFile.readIni("preventCurl", "dbCurlWidth"));
				mWorkD.cal.pre.dbCurlPressureWidth = Convert.ToDouble(iniFile.readIni("preventCurl", "dbCurlPressureWidth"));
				mWorkD.cal.pre.dbCurlGlueWidth = Convert.ToDouble(iniFile.readIni("preventCurl", "dbCurlGlueWidth"));
				mWorkD.cal.pre.iSpeed = Convert.ToInt32(iniFile.readIni("preventCurl", "iSpeed"));
				mWorkD.cal.pre.dbCurlHeight = Convert.ToDouble(iniFile.readIni("preventCurl", "dbCurlHeight"));
				mWorkD.cal.pre.bCurlUsedOut = Convert.ToBoolean(iniFile.readIni("preventCurl", "bCurlUsedOut"));
				mWorkD.cal.pre.bCurlUsedIn = Convert.ToBoolean(iniFile.readIni("preventCurl", "bCurlUsedIn"));
				mWorkD.cal.pre.dbCurlLong = Convert.ToDouble(iniFile.readIni("preventCurl", "dbCurlLong"));
				mWorkD.cal.pre.dbCurlGap = Convert.ToDouble(iniFile.readIni("preventCurl", "dbCurlGap"));
				mWorkD.cal.sur.bUsedFlat = Convert.ToBoolean(iniFile.readIni("surroundSide", "bUsedFlat"));
				mWorkD.cal.sur.bUsedSharp = Convert.ToBoolean(iniFile.readIni("surroundSide", "bUsedSharp"));
				mWorkD.cal.sur.bOutside = Convert.ToBoolean(iniFile.readIni("surroundSide", "bOutside"));
				mWorkD.cal.sur.dbHeight1 = Convert.ToDouble(iniFile.readIni("surroundSide", "dbHeight1"));
				mWorkD.cal.sur.dbHeight2 = Convert.ToDouble(iniFile.readIni("surroundSide", "dbHeight2"));
				mWorkD.cal.sur.dbWidth = Convert.ToDouble(iniFile.readIni("surroundSide", "dbWidth"));
				mWorkD.cal.sur.dbWtop = Convert.ToDouble(iniFile.readIni("surroundSide", "dbWtop"));
				mWorkD.cal.sur.dbWbottom = Convert.ToDouble(iniFile.readIni("surroundSide", "dbWbottom"));
				mWorkD.cal.sur.iSpeed = Convert.ToInt32(iniFile.readIni("surroundSide", "iSpeed"));
				mWorkD.cal.sur.dbOffsetFlat = Convert.ToDouble(iniFile.readIni("surroundSide", "dbOffsetFlat"));
				mWorkD.cal.sur.dbOffsetSharp = Convert.ToDouble(iniFile.readIni("surroundSide", "dbOffsetSharp"));
				mWorkD.cal.sur.dbGlueWidth = Convert.ToDouble(iniFile.readIni("surroundSide", "dbGlueWidth"));
				mWorkD.cal.sur.bUsedBoard = Convert.ToBoolean(iniFile.readIni("surroundSide", "bUsedBoard"));
				mWorkD.cal.sur.dbBoardPosX = Convert.ToDouble(iniFile.readIni("surroundSide", "dbBoardPosX"));
				mWorkD.cal.sur.dbBoardPosY = Convert.ToDouble(iniFile.readIni("surroundSide", "dbBoardPosY"));
				mWorkD.cal.sur.dbBoardHeight = Convert.ToDouble(iniFile.readIni("surroundSide", "dbBoardHeight"));
				mWorkD.cal.bot.bUsed = Convert.ToBoolean(iniFile.readIni("bottomFill", "bUsed"));
				mWorkD.cal.bot.bBottUsed = Convert.ToBoolean(iniFile.readIni("bottomFill", "bBottUsed"));
				mWorkD.cal.bot.bGridUsed = Convert.ToBoolean(iniFile.readIni("bottomFill", "bGridUsed"));
				mWorkD.cal.bot.dbHeight = Convert.ToDouble(iniFile.readIni("bottomFill", "dbHeight"));
				mWorkD.cal.bot.dbDistance = Convert.ToDouble(iniFile.readIni("bottomFill", "dbDistance"));
				mWorkD.cal.bot.iType = Convert.ToInt32(iniFile.readIni("bottomFill", "iType"));
				mWorkD.cal.bot.dbGlueWidth = Convert.ToDouble(iniFile.readIni("bottomFill", "dbGlueWidth"));
				mWorkD.cal.bot.iSpeed = Convert.ToInt32(iniFile.readIni("bottomFill", "iSpeed"));
				mWorkD.cal.bot.iExtruder = Convert.ToInt32(iniFile.readIni("bottomFill", "iExtruder"));
				mWorkD.cal.bot.dbInWidth = Convert.ToDouble(iniFile.readIni("bottomFill", "dbInWidth"));
				mWorkD.cal.bot.dbHeight2 = Convert.ToDouble(iniFile.readIni("bottomFill", "dbHeight2"));
				mWorkD.cal.bot.dbDistance2 = Convert.ToDouble(iniFile.readIni("bottomFill", "dbDistance2"));
				mWorkD.cal.bot.iType2 = Convert.ToInt32(iniFile.readIni("bottomFill", "iType2"));
				mWorkD.cal.bot.dbGlueWidth2 = Convert.ToDouble(iniFile.readIni("bottomFill", "dbGlueWidth2"));
				mWorkD.cal.bot.iSpeed2 = Convert.ToInt32(iniFile.readIni("bottomFill", "iSpeed2"));
				mWorkD.cal.bot.iExtruder2 = Convert.ToInt32(iniFile.readIni("bottomFill", "iExtruder2"));
				mWorkD.cal.bot.dbInWidth2 = Convert.ToDouble(iniFile.readIni("bottomFill", "dbInWidth2"));
				mWorkD.cal.pan.bUsedFlower = Convert.ToBoolean(iniFile.readIni("panelFill", "bUsedFlower"));
				mWorkD.cal.pan.bUsedFill = Convert.ToBoolean(iniFile.readIni("panelFill", "bUsedFill"));
				mWorkD.cal.pan.bLineSide = Convert.ToBoolean(iniFile.readIni("panelFill", "bLineSide"));
				mWorkD.cal.pan.dbHeight = Convert.ToDouble(iniFile.readIni("panelFill", "dbHeight"));
				mWorkD.cal.pan.dbWidth = Convert.ToDouble(iniFile.readIni("panelFill", "dbWidth"));
				mWorkD.cal.pan.dbThickBot = Convert.ToDouble(iniFile.readIni("panelFill", "dbThickBot"));
				mWorkD.cal.pan.iSpeed = Convert.ToInt32(iniFile.readIni("panelFill", "iSpeed"));
				mWorkD.cal.pan.dbGlueWidth = Convert.ToDouble(iniFile.readIni("panelFill", "dbGlueWidth"));
				mWorkD.cal.pan.iExtruder = Convert.ToInt32(iniFile.readIni("panelFill", "iExtruder"));
				mWorkD.cal.bas.bUsed[0] = Convert.ToBoolean(iniFile.readIni("baseplateGet", "bUsed[0]"));
				mWorkD.cal.bas.bOutside[0] = Convert.ToBoolean(iniFile.readIni("baseplateGet", "bOutside[0]"));
				mWorkD.cal.bas.dbAlignment[0] = Convert.ToDouble(iniFile.readIni("baseplateGet", "dbAlignment[0]"));
				mWorkD.cal.bas.bUsed[1] = Convert.ToBoolean(iniFile.readIni("baseplateGet", "bUsed[1]"));
				mWorkD.cal.bas.bOutside[1] = Convert.ToBoolean(iniFile.readIni("baseplateGet", "bOutside[1]"));
				mWorkD.cal.bas.dbAlignment[1] = Convert.ToDouble(iniFile.readIni("baseplateGet", "dbAlignment[1]"));
				mWorkD.cal.bas.strCurPathBasplate[0] = Convert.ToString(iniFile.readIni("baseplateGet", "strCurPathBasplate[0]"));
				mWorkD.cal.bas.strCurPathBasplate[1] = Convert.ToString(iniFile.readIni("baseplateGet", "strCurPathBasplate[1]"));
				mWorkD.cal.con.bUsed = Convert.ToBoolean(iniFile.readIni("connectWord", "bUsed"));
				mWorkD.cal.con.bType = Convert.ToBoolean(iniFile.readIni("connectWord", "bType"));
				mWorkD.cal.con.dbWidth = Convert.ToDouble(iniFile.readIni("connectWord", "dbWidth"));
				mWorkD.cal.con.dbHeight = Convert.ToDouble(iniFile.readIni("connectWord", "dbHeight"));
				mWorkD.cal.con.dbHeightLow = Convert.ToDouble(iniFile.readIni("connectWord", "dbHeightLow"));
				mWorkD.cal.con.dbOffsetSupport = Convert.ToDouble(iniFile.readIni("connectWord", "dbOffsetSupport"));
				mWorkD.cal.con.dbRow = Convert.ToDouble(iniFile.readIni("connectWord", "dbRow"));
				mWorkD.pri.pri.strCurFilePath = Convert.ToString(iniFile.readIni("printf3D_base", "strCurFilePath"));
				mWorkD.pri.pri.iSpeedWork = Convert.ToInt32(iniFile.readIni("printf3D_base", "iSpeedWork"));
				mWorkD.pri.pri.iSpeedZ = Convert.ToInt32(iniFile.readIni("printf3D_base", "iSpeedZ"));
				mWorkD.pri.pri.iSpeedGlueAhead = Convert.ToInt32(iniFile.readIni("printf3D_base", "iSpeedGlueAhead"));
				mWorkD.pri.pri.iSpeedGlueBack = Convert.ToInt32(iniFile.readIni("printf3D_base", "iSpeedGlueBack"));
				mWorkD.pri.pri.iSpeedFirstLayer = Convert.ToInt32(iniFile.readIni("printf3D_base", "iSpeedFirstLayer"));
				mWorkD.pri.pri.dbDisClear = Convert.ToDouble(iniFile.readIni("printf3D_base", "dbDisClear"));
				mWorkD.pri.pri.iSpeedIdle = Convert.ToInt32(iniFile.readIni("printf3D_base", "iSpeedIdle"));
				mWorkD.pri.pri.dbHeightIdleSta = Convert.ToDouble(iniFile.readIni("printf3D_base", "dbHeightIdleSta"));
				mWorkD.pri.pri.dbHeightIdle = Convert.ToDouble(iniFile.readIni("printf3D_base", "dbHeightIdle"));
				mWorkD.pri.pri.dbDisIdle = Convert.ToDouble(iniFile.readIni("printf3D_base", "dbDisIdle"));
				mWorkD.pri.pri.dbEndPosGluePoint = Convert.ToDouble(iniFile.readIni("printf3D_base", "dbEndPosGluePoint"));
				mWorkD.pri.pri.iT0 = Convert.ToInt32(iniFile.readIni("printf3D_base", "iT0"));
				mWorkD.pri.pri.iT1 = Convert.ToInt32(iniFile.readIni("printf3D_base", "iT1"));
				mWorkD.pri.pri.bHeadTear = Convert.ToBoolean(iniFile.readIni("printf3D_base", "bHeadTear"));
				mWorkD.pri.pri.bNonPullback = Convert.ToBoolean(iniFile.readIni("printf3D_base", "bNonPullback"));
				mWorkD.pri.pri.dbDisEarlyOff = Convert.ToDouble(iniFile.readIni("printf3D_base", "dbDisEarlyOff"));
				mWorkD.pri.pri.iMachineSel = Convert.ToInt32(iniFile.readIni("printf3D_base", "iMachineSel"));
				mWorkD.pri.glu.dbStuffWidth = Convert.ToDouble(iniFile.readIni("gluePara", "dbStuffWidth"));
				mWorkD.pri.glu.dbDisGlueBack = Convert.ToDouble(iniFile.readIni("gluePara", "dbDisGlueBack"));
				mWorkD.pri.glu.dbCompensateNear[0] = Convert.ToDouble(iniFile.readIni("gluePara", "dbCompensateNear[0]"));
				mWorkD.pri.glu.dbCompensateFar[0] = Convert.ToDouble(iniFile.readIni("gluePara", "dbCompensateFar[0]"));
				mWorkD.pri.glu.dbCompensateDis[0] = Convert.ToDouble(iniFile.readIni("gluePara", "dbCompensateDis[0]"));
				mWorkD.pri.glu.dbCompensateNear[1] = Convert.ToDouble(iniFile.readIni("gluePara", "dbCompensateNear[1]"));
				mWorkD.pri.glu.dbCompensateFar[1] = Convert.ToDouble(iniFile.readIni("gluePara", "dbCompensateFar[1]"));
				mWorkD.pri.glu.dbCompensateDis[1] = Convert.ToDouble(iniFile.readIni("gluePara", "dbCompensateDis[1]"));
				mWorkD.pri.glu.dbCompensateNear[2] = Convert.ToDouble(iniFile.readIni("gluePara", "dbCompensateNear[2]"));
				mWorkD.pri.glu.dbCompensateFar[2] = Convert.ToDouble(iniFile.readIni("gluePara", "dbCompensateFar[2]"));
				mWorkD.pri.glu.dbCompensateDis[2] = Convert.ToDouble(iniFile.readIni("gluePara", "dbCompensateDis[2]"));
				mWorkD.pri.glu.iSpeedColorSwitch = Convert.ToInt32(iniFile.readIni("gluePara", "iSpeedColorSwitch"));
				mWorkD.pri.glu.iSpeedColorBack = Convert.ToInt32(iniFile.readIni("gluePara", "iSpeedColorBack"));
				mWorkD.pri.glu.dbDisColorBack = Convert.ToDouble(iniFile.readIni("gluePara", "dbDisColorBack"));
				mWorkD.pri.glu.dbCompensateColor = Convert.ToDouble(iniFile.readIni("gluePara", "dbCompensateColor"));
				mWorkD.pri.glu.dbPointGap = Convert.ToDouble(iniFile.readIni("gluePara", "dbPointGap"));
			}
			else if (!bEngLanguage)
			{
				MessageBox.Show("该目录路径下找不到文件:GcodePara.ini");
			}
			else
			{
				MessageBox.Show("can not find the path:GcodePara.ini");
			}
		}
		catch (Exception)
		{
		}
	}

	public void thread_pro_func()
	{
		if (bEngLanguage)
		{
			showProgressInfo("start to get path", bNull: true);
		}
		else
		{
			showProgressInfo("计算开始", bNull: true);
		}
		readMachineP();
		TextComponentGet();
		getCurLayerNum();
		writeGcodePara();
		drawView_letter(mWorkD.cal.let.iSideLineSel, !mWorkD.cal.let.bPrintDir, mWorkSpecial);
		FileStream fileStream = new FileStream(strTemppath, FileMode.OpenOrCreate, FileAccess.Write);
		StreamWriter streamWriter = new StreamWriter(fileStream);
		fileStream.Seek(0L, SeekOrigin.Begin);
		fileStream.SetLength(0L);
		writeGcodeHead(streamWriter);
		writeGcodeCoordinate(streamWriter);
		writeGcodeTear(streamWriter);
		streamWriter.Flush();
		streamWriter.Close();
		fileStream.Close();
		int num = (int)(mWorkD.cur.dbDistanceCur * 1.1);
		int num2 = num / mWorkD.pri.pri.iSpeedWork;
		double num3 = (mWorkD.cal.let.dbThicknessOrigin + mWorkD.cal.let.dbThicknessCompensate) / mWorkD.pri.glu.dbStuffWidth;
		if (bEngLanguage)
		{
			showProgressInfo("end to get path");
			showProgressInfo("current extruder length：" + (469.9998 * mWorkD.cur.dbDistanceCur / (double)mWorkD.pri.pri.iSpeedWork / 1000.0).ToString("f3") + " m", bNull: false, (int)(mWorkD.cal.let.dbHeightShell / mWorkD.cal.let.dbHeightLayer));
			showProgressInfo("time：" + num2 + " minute");
		}
		else
		{
			showProgressInfo("计算完成");
			showProgressInfo("挤胶总长度：" + (469.9998 * mWorkD.cur.dbDistanceCur / (double)mWorkD.pri.pri.iSpeedWork / 1000.0).ToString("f3") + " 米", bNull: false, (int)(mWorkD.cal.let.dbHeightShell / mWorkD.cal.let.dbHeightLayer));
			showProgressInfo("预计加工总时间：" + num2 + " 分钟");
		}
		bProgressBar = false;
		mSetYdxPos();
	}

	private void button48_Click(object sender, EventArgs e)
	{
		if (!bFuncInCall)
		{
			mGetMarkPos(ref mWorkDG);
			mGetDYMode(ref nDYSXMode);
		}
		if (!bProgressBar)
		{
			bProgressBar = true;
			Thread thread = new Thread(thread_pro_func);
			thread.IsBackground = true;
			thread.Start();
		}
	}

	private void writeGcodeHead(StreamWriter sw)
	{
		sw.WriteLine(";This G_Code provided by DongGuan ZhenCai Lmt");
		sw.WriteLine(";G code start");
		sw.WriteLine("M104 S" + mWorkD.pri.pri.iT0 + " T0");
		sw.WriteLine("M109 S" + mWorkD.pri.pri.iT0 + " T0");
		sw.WriteLine("M104 S" + mWorkD.pri.pri.iT1 + " T1");
		sw.WriteLine("M109 S" + mWorkD.pri.pri.iT1 + " T1");
		sw.WriteLine("G21");
		sw.WriteLine("G90");
		sw.WriteLine("G82");
		sw.WriteLine("G28");
		sw.WriteLine("G1 Z15 F" + mWorkD.pri.pri.iSpeedWork);
		if (mWorkD.cal.col.bNozzleUsed)
		{
			sw.WriteLine("G92 E0");
			sw.WriteLine("T2");
			sw.WriteLine("G1 E" + mWorkD.pri.glu.dbDisColorBack + " F" + mWorkD.pri.pri.iSpeedWork / 2);
			sw.WriteLine("G92 E0");
			sw.WriteLine("G1 E-" + mWorkD.pri.glu.dbDisColorBack + " F" + mWorkD.pri.glu.iSpeedColorBack);
		}
		sw.WriteLine("G92 E0");
		mWorkD.cur.iGlueNo = 0;
		sw.WriteLine("T0");
		sw.WriteLine("G1 E-" + mWorkD.pri.glu.dbDisColorBack + " F" + mWorkD.pri.glu.iSpeedColorBack);
		sw.WriteLine("G92 E0");
		sw.WriteLine("T1");
		sw.WriteLine("G1 E" + mWorkD.pri.glu.dbDisColorBack + " F" + mWorkD.pri.pri.iSpeedWork / 2);
		sw.WriteLine("G92 E0");
		sw.WriteLine("T1");
		sw.WriteLine("G1 E-" + mWorkD.pri.glu.dbDisColorBack + " F" + mWorkD.pri.glu.iSpeedColorBack);
		sw.WriteLine("G92 E0");
		sw.WriteLine("T0");
		sw.WriteLine("G1 E" + mWorkD.pri.glu.dbDisColorBack + " F" + mWorkD.pri.pri.iSpeedWork / 2);
		sw.WriteLine("G92 E0");
		sw.WriteLine("T0");
		sw.WriteLine("M117 Printing...");
		sw.WriteLine("M106 S255");
	}

	private void writeGcodeCoordinate(StreamWriter sw)
	{
		switch (mWorkD.cal.let.iSideLineSel)
		{
		case 0:
		case 1:
		case 2:
		case 3:
			sortPrint3D(sw);
			break;
		}
	}

	private void writeGcodeTear(StreamWriter sw)
	{
		sw.WriteLine(";G code end");
		sw.WriteLine("G91");
		sw.WriteLine("G0 X5 Y5 F" + mWorkD.pri.pri.iSpeedIdle);
		if (mWorkD.pri.pri.dbEndPosGluePoint < mWorkD.cal.let.dbHeightShell)
		{
			sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + mWorkD.pri.pri.dbEndPosGluePoint);
		}
		sw.WriteLine("G90");
		if (mWorkD.pri.pri.dbEndPosGluePoint > mWorkD.cal.let.dbHeightShell)
		{
			sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + mWorkD.pri.pri.dbEndPosGluePoint);
		}
		if (mWorkD.pri.pri.iMachineSel == 0)
		{
			sw.WriteLine("G0 X550 Y550 F" + mWorkD.pri.pri.iSpeedIdle);
		}
		else if (mWorkD.pri.pri.iMachineSel == 1)
		{
			sw.WriteLine("G0 X750 Y750 F" + mWorkD.pri.pri.iSpeedIdle);
		}
		else
		{
			sw.WriteLine("G0 X1150 Y1150 F" + mWorkD.pri.pri.iSpeedIdle);
		}
		sw.WriteLine("G92 E0");
		sw.WriteLine("G91");
		if (!mWorkD.pri.pri.bNonPullback)
		{
			sw.WriteLine("G1 F" + mWorkD.pri.glu.iSpeedColorBack + " E-" + mWorkD.pri.glu.dbDisColorBack);
		}
		sw.WriteLine("M84");
		sw.WriteLine("G90");
		sw.WriteLine("M107");
		sw.WriteLine("M104 S30 T0");
		sw.WriteLine("M104 S30 T1");
		sw.WriteLine("M106 S0");
		sw.WriteLine(";End of Gcode");
	}

	private void writeGcode_G00(StreamWriter sw, double x, double y, bool bStartV = false)
	{
		double num = x - mWorkD.cur.dbPosCur[0];
		double num2 = y - mWorkD.cur.dbPosCur[1];
		double num3 = Math.Sqrt(num * num + num2 * num2);
		if (num3 / mWorkD.pri.pri.dbDisIdle > 1.0)
		{
			sw.WriteLine(";G00 length=" + num3.ToString("f3"));
			int num4 = (int)(num3 / mWorkD.pri.pri.dbDisIdle) + 1;
			double num5 = num / (double)num4;
			double num6 = num2 / (double)num4;
			for (int i = 0; i < num4 - 1; i++)
			{
				double num7 = mWorkD.cur.dbPosCur[0] + num5 * (double)(i + 1);
				double num8 = mWorkD.cur.dbPosCur[1] + num6 * (double)(i + 1);
				if (bStartV)
				{
					sw.WriteLine("G1 F" + mWorkD.pri.pri.iSpeedIdle / 2 + " X" + num7 + " Y" + num8);
				}
				else
				{
					sw.WriteLine("G1 F" + mWorkD.pri.pri.iSpeedIdle + " X" + num7 + " Y" + num8);
				}
				sw.WriteLine("G4 P100");
			}
		}
		if (bStartV)
		{
			sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle / 2 + " X" + x + " Y" + y);
		}
		else
		{
			sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " X" + x + " Y" + y);
		}
	}

	public void getCurLayerNum()
	{
		for (int i = 0; i < 7; i++)
		{
			if (mWorkD.cal.col.dbLayerHeight[i] <= 0.0)
			{
				mWorkD.cal.col.dbLayerHeight[i] = 8.0;
			}
		}
		if (mWorkD.cal.col.iLayerGlueNo[0] == mWorkD.cal.col.iLayerGlueNo[1])
		{
			mWorkD.cal.col.dbLayerHeight[0] = mWorkD.cal.let.dbHeightShell;
		}
		double num = 0.0;
		int num2 = 0;
		for (num2 = 0; num2 < 7; num2++)
		{
			num += mWorkD.cal.col.dbLayerHeight[num2];
			if (num == mWorkD.cal.let.dbHeightShell)
			{
				break;
			}
			if (num > mWorkD.cal.let.dbHeightShell)
			{
				num -= mWorkD.cal.col.dbLayerHeight[num2];
				mWorkD.cal.col.dbLayerHeight[num2] = mWorkD.cal.let.dbHeightShell - num;
				break;
			}
		}
		if (num2 == 7)
		{
			num2--;
			num -= mWorkD.cal.col.dbLayerHeight[6];
			mWorkD.cal.col.dbLayerHeight[6] = mWorkD.cal.let.dbHeightShell - num;
		}
		mWorkD.cal.col.iLayerNum = num2 + 1;
		textBox17.Text = mWorkD.cal.col.iLayerNum.ToString();
		textBox16.Text = mWorkD.cal.col.dbLayerHeight[0].ToString();
		textBox19.Text = mWorkD.cal.col.dbLayerHeight[1].ToString();
		textBox21.Text = mWorkD.cal.col.dbLayerHeight[2].ToString();
		textBox23.Text = mWorkD.cal.col.dbLayerHeight[3].ToString();
		textBox24.Text = mWorkD.cal.col.dbLayerHeight[4].ToString();
		textBox22.Text = mWorkD.cal.col.dbLayerHeight[5].ToString();
		textBox20.Text = mWorkD.cal.col.dbLayerHeight[6].ToString();
		setColorLayerGlue();
	}

	private void setColorLayerGlue()
	{
		if (1 == mWorkD.cal.col.iLayerGlueNo[0])
		{
			textBox25.BackColor = Color.SkyBlue;
			textBox16.BackColor = Color.SkyBlue;
		}
		else if (2 == mWorkD.cal.col.iLayerGlueNo[0])
		{
			textBox25.BackColor = Color.Violet;
			textBox16.BackColor = Color.Violet;
		}
		else if (3 == mWorkD.cal.col.iLayerGlueNo[0])
		{
			textBox25.BackColor = Color.Orange;
			textBox16.BackColor = Color.Orange;
		}
		else
		{
			textBox25.BackColor = Color.Red;
			textBox16.BackColor = Color.Red;
		}
		if (1 == mWorkD.cal.col.iLayerGlueNo[1])
		{
			textBox26.BackColor = Color.SkyBlue;
			textBox19.BackColor = Color.SkyBlue;
		}
		else if (2 == mWorkD.cal.col.iLayerGlueNo[1])
		{
			textBox26.BackColor = Color.Violet;
			textBox19.BackColor = Color.Violet;
		}
		else if (3 == mWorkD.cal.col.iLayerGlueNo[1])
		{
			textBox26.BackColor = Color.Orange;
			textBox19.BackColor = Color.Orange;
		}
		else
		{
			textBox26.BackColor = Color.Red;
			textBox19.BackColor = Color.Red;
		}
		if (1 == mWorkD.cal.col.iLayerGlueNo[2])
		{
			textBox28.BackColor = Color.SkyBlue;
			textBox21.BackColor = Color.SkyBlue;
		}
		else if (2 == mWorkD.cal.col.iLayerGlueNo[2])
		{
			textBox28.BackColor = Color.Violet;
			textBox21.BackColor = Color.Violet;
		}
		else if (3 == mWorkD.cal.col.iLayerGlueNo[2])
		{
			textBox28.BackColor = Color.Orange;
			textBox21.BackColor = Color.Orange;
		}
		else
		{
			textBox28.BackColor = Color.Red;
			textBox21.BackColor = Color.Red;
		}
		if (1 == mWorkD.cal.col.iLayerGlueNo[3])
		{
			textBox30.BackColor = Color.SkyBlue;
			textBox23.BackColor = Color.SkyBlue;
		}
		else if (2 == mWorkD.cal.col.iLayerGlueNo[3])
		{
			textBox30.BackColor = Color.Violet;
			textBox23.BackColor = Color.Violet;
		}
		else if (3 == mWorkD.cal.col.iLayerGlueNo[3])
		{
			textBox30.BackColor = Color.Orange;
			textBox23.BackColor = Color.Orange;
		}
		else
		{
			textBox30.BackColor = Color.Red;
			textBox23.BackColor = Color.Red;
		}
		if (1 == mWorkD.cal.col.iLayerGlueNo[4])
		{
			textBox31.BackColor = Color.SkyBlue;
			textBox24.BackColor = Color.SkyBlue;
		}
		else if (2 == mWorkD.cal.col.iLayerGlueNo[4])
		{
			textBox31.BackColor = Color.Violet;
			textBox24.BackColor = Color.Violet;
		}
		else if (3 == mWorkD.cal.col.iLayerGlueNo[4])
		{
			textBox31.BackColor = Color.Orange;
			textBox24.BackColor = Color.Orange;
		}
		else
		{
			textBox31.BackColor = Color.Red;
			textBox24.BackColor = Color.Red;
		}
		if (1 == mWorkD.cal.col.iLayerGlueNo[5])
		{
			textBox29.BackColor = Color.SkyBlue;
			textBox22.BackColor = Color.SkyBlue;
		}
		else if (2 == mWorkD.cal.col.iLayerGlueNo[5])
		{
			textBox29.BackColor = Color.Violet;
			textBox22.BackColor = Color.Violet;
		}
		else if (3 == mWorkD.cal.col.iLayerGlueNo[5])
		{
			textBox29.BackColor = Color.Orange;
			textBox22.BackColor = Color.Orange;
		}
		else
		{
			textBox29.BackColor = Color.Red;
			textBox22.BackColor = Color.Red;
		}
		if (1 == mWorkD.cal.col.iLayerGlueNo[6])
		{
			textBox27.BackColor = Color.SkyBlue;
			textBox20.BackColor = Color.SkyBlue;
		}
		else if (2 == mWorkD.cal.col.iLayerGlueNo[6])
		{
			textBox27.BackColor = Color.Violet;
			textBox20.BackColor = Color.Violet;
		}
		else if (3 == mWorkD.cal.col.iLayerGlueNo[6])
		{
			textBox27.BackColor = Color.Orange;
			textBox20.BackColor = Color.Orange;
		}
		else
		{
			textBox27.BackColor = Color.Red;
			textBox20.BackColor = Color.Red;
		}
	}

	private void setFillVisible(bool en = true)
	{
		label94.Visible = en;
		label119.Visible = en;
		label120.Visible = en;
		label121.Visible = en;
		label122.Visible = en;
		label124.Visible = en;
		groupBox2.Visible = en;
		label56.Visible = en;
		textBox71.Visible = en;
		comboBox6.Visible = en;
		textBox70.Visible = en;
		textBox47.Visible = en;
		comboBox3.Visible = en;
	}

	private double getCurGlueDistance(int f, double d, double dbGlueWidth)
	{
		mWorkD.cur.dbDistanceCur += Math.Abs(d);
		double num = 40.0;
		double num2 = 8.75;
		double num3 = 1.75;
		double num4 = 1.2;
		double num5 = 2.4010421189752496;
		num = (double)f / 60.0;
		num3 = mWorkD.pri.glu.dbStuffWidth;
		num4 = dbGlueWidth;
		num2 = num * num4 * num4 / (num5 * num3 * num3);
		double num6 = Math.Abs(d) / num;
		return num2 * num6 * (num4 / num3);
	}

	public bool getSpecialShape(StreamWriter sw)
	{
		if (mWorkD.cal.let.iSideLineSel != 2)
		{
			return true;
		}
		if (mWorkSpecial.pageVectorNOW == null)
		{
			mWorkSpecial.pageVectorNOW = new List<GroupPoint>();
		}
		else
		{
			mWorkSpecial.pageVectorNOW.Clear();
		}
		string text = strJpgDirectory + "\\" + mWorkD.cal.let.sCurFileName;
		if (!File.Exists(text))
		{
			MessageBox.Show(text + " is not exist.");
			return false;
		}
		mWorkSpecial.pageVectorNOW = GetVectorDXF(text);
		if (mWorkSpecial.pageVectorNOW[0].Points.Count < 2 || mWorkSpecial.pageVectorNOW[0].Points.Count > 100)
		{
			MessageBox.Show("dxf point number error.");
			return false;
		}
		if (mWorkSpecial.pageVectorNOW[0].Points[0].Y < mWorkSpecial.pageVectorNOW[0].Points[1].Y)
		{
			reverseWorkPoint(mWorkSpecial, 1);
		}
		get_data_bezier(mWorkSpecial, (int)(mWorkD.cal.let.dbHeightShell / mWorkD.cal.let.dbHeightLayer) + 1);
		drawView_letter(2, mWorkD.cal.let.bPrintDir, mWorkSpecial);
		return true;
	}

	public void getPreSideFrame(ref WorkData wd)
	{
		if (mWorkPreSide.pageVectorNOW != null && mWorkPreSide.pageVectorNOW.Count >= 1 && mWorkPreSide.pageVectorNOW[0].Points.Count >= 1)
		{
			copyPoint(mWorkPreSide, wd);
		}
	}

	private bool calculatePreSide(StreamWriter sw, WorkData wd, double endX, double endY)
	{
		if (wd.cal.let.iNumPreSide <= 0)
		{
			if (mWorkPreSide.pageVectorNOW == null)
			{
				mWorkPreSide.pageVectorNOW = new List<GroupPoint>();
			}
			else
			{
				mWorkPreSide.pageVectorNOW.Clear();
			}
			GroupPoint groupPoint = new GroupPoint();
			cncPoint cncPoint2 = new cncPoint();
			cncPoint2.X = 0.0;
			cncPoint2.Y = 0.0;
			groupPoint.Points.Add(cncPoint2);
			mWorkPreSide.pageVectorNOW.Add(groupPoint);
		}
		double num = wd.pageVectorNOW[0].Points[0].X;
		double num2 = wd.pageVectorNOW[0].Points[0].X;
		double num3 = wd.pageVectorNOW[0].Points[0].Y;
		double num4 = wd.pageVectorNOW[0].Points[0].Y;
		for (int i = 0; i < wd.pageVectorNOW.Count; i++)
		{
			for (int j = 0; j < wd.pageVectorNOW[i].Points.Count; j++)
			{
				if (num > wd.pageVectorNOW[i].Points[j].X)
				{
					num = wd.pageVectorNOW[i].Points[j].X;
				}
				if (num2 < wd.pageVectorNOW[i].Points[j].X)
				{
					num2 = wd.pageVectorNOW[i].Points[j].X;
				}
				if (num3 > wd.pageVectorNOW[i].Points[j].Y)
				{
					num3 = wd.pageVectorNOW[i].Points[j].Y;
				}
				if (num4 < wd.pageVectorNOW[i].Points[j].Y)
				{
					num4 = wd.pageVectorNOW[i].Points[j].Y;
				}
			}
		}
		mWorkD.cur.dbNozzleClearPosX[0] = num - wd.cal.let.dbOffsetPreSide + 10.0;
		mWorkD.cur.dbNozzleClearPosY[0] = num4 + wd.cal.let.dbOffsetPreSide + 30.0;
		mWorkD.cur.dbNozzleClearPosX[1] = num - wd.cal.let.dbOffsetPreSide + 10.0;
		mWorkD.cur.dbNozzleClearPosY[1] = num3 - wd.cal.let.dbOffsetPreSide - 10.0;
		mWorkD.cur.dbNozzleClearPosX[2] = num - wd.cal.let.dbOffsetPreSide - 10.0 - 20.0;
		mWorkD.cur.dbNozzleClearPosY[2] = num4 + wd.cal.let.dbOffsetPreSide + 30.0 - 20.0;
		mWorkD.cur.dbNozzleClearPosX[3] = num2 + wd.cal.let.dbOffsetPreSide + 10.0;
		mWorkD.cur.dbNozzleClearPosY[3] = mWorkD.cur.dbNozzleClearPosY[2];
		if (mWorkD.cur.dbNozzleClearPosX[3] < mWorkD.cur.dbNozzleClearPosX[0] + 160.0)
		{
			mWorkD.cur.dbNozzleClearPosX[3] = mWorkD.cur.dbNozzleClearPosX[0] + 160.0;
		}
		if (wd.cal.let.dbOffsetPreSide <= 0.0 || wd.cal.let.iNumPreSide <= 0)
		{
			return false;
		}
		sw.WriteLine(";calculatePreSide start");
		for (int i = 0; i < wd.cal.let.iNumPreSide; i++)
		{
			int n = 0;
			double dbHeightLayer = mWorkD.cal.let.dbHeightLayer;
			bool bExtra_in = false;
			int iOffsetNum = i;
			preventCurlPreSide(sw, mWorkFrame, n, dbHeightLayer, bExtra_in, iOffsetNum);
		}
		num = mWorkD.cur.dbPosCur[0];
		num3 = mWorkD.cur.dbPosCur[1];
		double num5 = 20.0;
		double num6 = Math.Sqrt((endX - num) * (endX - num) + (endY - num3) * (endY - num3));
		double num7 = 0.0;
		double num8 = 0.0;
		if (num6 > num5)
		{
			num6 = num5 / num6;
			num7 = num + num6 * (endX - num);
			num8 = num3 + num6 * (endY - num3);
		}
		else
		{
			num7 = num + num5;
			num8 = num3 + num5;
		}
		mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] -= mWorkD.pri.glu.dbDisGlueBack;
		sw.WriteLine("G1 F" + wd.cur.iSpeedWork + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
		sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + mWorkD.cal.let.dbHeightLayer);
		sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + (mWorkD.cal.let.dbHeightLayer + 0.1));
		mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += mWorkD.pri.glu.dbDisGlueBack;
		num6 = Math.Sqrt((endX - num7) * (endX - num7) + (endY - num8) * (endY - num8));
		double num9 = mWorkD.pri.glu.dbCompensateNear[mWorkD.cur.iGlueNo];
		int num10 = (int)(num6 / mWorkD.pri.glu.dbCompensateDis[mWorkD.cur.iGlueNo]);
		num9 += mWorkD.pri.glu.dbCompensateFar[mWorkD.cur.iGlueNo] * (double)num10;
		mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += num9;
		mWorkD.cur.dbPosCur[0] = num;
		mWorkD.cur.dbPosCur[1] = num3;
		writeGcode_G00(sw, endX, endY);
		double num11 = (mWorkD.cal.let.dbThicknessOrigin + mWorkD.cal.let.dbThicknessCompensate) / mWorkD.pri.glu.dbStuffWidth;
		if (bEngLanguage)
		{
			showProgressInfo("current extruder length：" + (469.9998 * mWorkD.cur.dbDistanceCur / (double)mWorkD.pri.pri.iSpeedWork / 1000.0).ToString("f3") + " m");
		}
		else
		{
			showProgressInfo("计算预打边际线完成，挤胶总长度：" + (469.9998 * mWorkD.cur.dbDistanceCur / (double)mWorkD.pri.pri.iSpeedWork / 1000.0).ToString("f3") + " 米");
		}
		sw.WriteLine(";calculatePreSide end");
		return true;
	}

	private bool footStepProcess(StreamWriter sw, WorkData wd, int n, double h, int no)
	{
		WorkData workData = new WorkData();
		workData.pageVectorNOW = new List<GroupPoint>();
		if (no < 0 || no > 6)
		{
			return false;
		}
		double num = mWorkD.cal.foo.dbHeight[no] + 0.01;
		double num2 = mWorkD.cal.foo.dbWidth[no];
		if (num2 < h)
		{
			return false;
		}
		double num3 = num / h + 1.0;
		double num4 = num2 / num3;
		double num5 = mWorkD.cal.foo.dbPos[no];
		if (mWorkD.cal.let.bPrintDir)
		{
			num5 = mWorkD.cal.let.dbHeightShell - mWorkD.cal.foo.dbPos[no];
		}
		double num6 = num5 + num3 * h;
		double num7 = (double)n * h;
		int num8 = (int)(num5 / h) + 1;
		if (Math.Abs(num) < 0.1)
		{
			return footStepProcess_horizontal(sw, wd, n, h, no);
		}
		if (mWorkD.cal.foo.bUsed[no] && num7 > num5 && num7 < num6)
		{
			if (!mWorkD.cur.bFootStepOffset[no])
			{
				if (no == 0)
				{
					if (mWorkFootStep1.pageVectorNOW == null)
					{
						mWorkFootStep1.pageVectorNOW = new List<GroupPoint>();
					}
					else
					{
						mWorkFootStep1.pageVectorNOW.Clear();
					}
				}
				if (no == 1)
				{
					if (mWorkFootStep2.pageVectorNOW == null)
					{
						mWorkFootStep2.pageVectorNOW = new List<GroupPoint>();
					}
					else
					{
						mWorkFootStep2.pageVectorNOW.Clear();
					}
				}
				if (no == 2)
				{
					if (mWorkFootStep3.pageVectorNOW == null)
					{
						mWorkFootStep3.pageVectorNOW = new List<GroupPoint>();
					}
					else
					{
						mWorkFootStep3.pageVectorNOW.Clear();
					}
				}
				if (no == 3)
				{
					if (mWorkFootStep4.pageVectorNOW == null)
					{
						mWorkFootStep4.pageVectorNOW = new List<GroupPoint>();
					}
					else
					{
						mWorkFootStep4.pageVectorNOW.Clear();
					}
				}
				if (no == 4)
				{
					if (mWorkFootStep5.pageVectorNOW == null)
					{
						mWorkFootStep5.pageVectorNOW = new List<GroupPoint>();
					}
					else
					{
						mWorkFootStep5.pageVectorNOW.Clear();
					}
				}
				if (no == 5)
				{
					if (mWorkFootStep6.pageVectorNOW == null)
					{
						mWorkFootStep6.pageVectorNOW = new List<GroupPoint>();
					}
					else
					{
						mWorkFootStep6.pageVectorNOW.Clear();
					}
				}
				if (no == 6)
				{
					if (mWorkFootStep7.pageVectorNOW == null)
					{
						mWorkFootStep7.pageVectorNOW = new List<GroupPoint>();
					}
					else
					{
						mWorkFootStep7.pageVectorNOW.Clear();
					}
				}
				for (int i = 0; i < wd.pageVectorNOW.Count; i++)
				{
					GroupPoint groupPoint = new GroupPoint();
					for (int j = 0; j < wd.pageVectorNOW[i].Points.Count; j++)
					{
						cncPoint cncPoint2 = new cncPoint();
						cncPoint2.X = wd.pageVectorNOW[i].Points[j].X;
						cncPoint2.Y = wd.pageVectorNOW[i].Points[j].Y;
						groupPoint.Points.Add(cncPoint2);
					}
					if (no == 0)
					{
						mWorkFootStep1.pageVectorNOW.Add(groupPoint);
					}
					if (no == 1)
					{
						mWorkFootStep2.pageVectorNOW.Add(groupPoint);
					}
					if (no == 2)
					{
						mWorkFootStep3.pageVectorNOW.Add(groupPoint);
					}
					if (no == 3)
					{
						mWorkFootStep4.pageVectorNOW.Add(groupPoint);
					}
					if (no == 4)
					{
						mWorkFootStep5.pageVectorNOW.Add(groupPoint);
					}
					if (no == 5)
					{
						mWorkFootStep6.pageVectorNOW.Add(groupPoint);
					}
					if (no == 6)
					{
						mWorkFootStep7.pageVectorNOW.Add(groupPoint);
					}
				}
				mWorkD.cur.bFootStepOffset[no] = true;
			}
			bool union = true;
			double extra = 0.0 - num4 * (double)((n - num8 > 0) ? (n - num8) : 0) - mWorkD.cal.foo.dbGlueOffsetXY;
			if (no == 0)
			{
				extraPoint(sw, mWorkFootStep1, extra, union, workData, rect: true);
			}
			if (no == 1)
			{
				extraPoint(sw, mWorkFootStep2, extra, union, workData, rect: true);
			}
			if (no == 2)
			{
				extraPoint(sw, mWorkFootStep3, extra, union, workData, rect: true);
			}
			if (no == 3)
			{
				extraPoint(sw, mWorkFootStep4, extra, union, workData, rect: true);
			}
			if (no == 4)
			{
				extraPoint(sw, mWorkFootStep5, extra, union, workData, rect: true);
			}
			if (no == 5)
			{
				extraPoint(sw, mWorkFootStep6, extra, union, workData, rect: true);
			}
			if (no == 6)
			{
				extraPoint(sw, mWorkFootStep7, extra, union, workData, rect: true);
			}
			mWorkD.cur.iSpeedWork = mWorkD.cal.foo.iSpeed;
			bool[] array = new bool[8];
			for (int k = 0; k < 8; k++)
			{
				array[k] = true;
			}
			double num9 = mWorkD.cur.dbPosCur[0];
			double num10 = mWorkD.cur.dbPosCur[1];
			double num11 = 0.0;
			double num12 = 0.0;
			double num13 = 0.0;
			double num14 = 0.0;
			double num15 = 0.0;
			double num16 = 10.0;
			int count = workData.pageVectorNOW.Count;
			if (count <= 0)
			{
				return false;
			}
			for (int k = 0; k < count; k++)
			{
				num11 = num9;
				num12 = num10;
				num9 = workData.pageVectorNOW[k].Points[0].X;
				num10 = workData.pageVectorNOW[k].Points[0].Y;
				if (array[mWorkD.cur.iGlueNo])
				{
					num15 = Math.Sqrt((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12));
					num16 = 10.0;
					if (num15 > num16)
					{
						num15 = num16 / num15;
						num13 = num11 + num15 * (num9 - num11);
						num14 = num12 + num15 * (num10 - num12);
					}
					else
					{
						num13 = num11 + num16;
						num14 = num12 + num16;
					}
					mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] -= mWorkD.pri.glu.dbDisGlueBack;
					sw.WriteLine("G1 F" + mWorkD.pri.pri.iSpeedGlueBack + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
					sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + (mWorkD.cal.let.dbHeightLayer * (double)(n + 1) + mWorkD.pri.pri.dbHeightIdleSta));
					sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + (mWorkD.cal.let.dbHeightLayer * (double)(n + 1) + mWorkD.pri.pri.dbHeightIdle));
					writeGcode_G00(sw, num9, num10);
					sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " X" + num9 + " Y" + num10 + " Z" + mWorkD.cal.let.dbHeightLayer * (double)(n + 1));
					mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += mWorkD.pri.glu.dbDisGlueBack;
					sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " X" + num9 + " Y" + num10);
					sw.WriteLine("G1 F" + mWorkD.pri.pri.iSpeedGlueAhead + " X" + num9 + " Y" + num10 + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
					num15 = Math.Sqrt((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12));
					double num17 = mWorkD.pri.glu.dbCompensateNear[mWorkD.cur.iGlueNo];
					int num18 = (int)(num15 / mWorkD.pri.glu.dbCompensateDis[mWorkD.cur.iGlueNo]);
					num17 += mWorkD.pri.glu.dbCompensateFar[mWorkD.cur.iGlueNo] * (double)num18;
					mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += num17;
					sw.WriteLine("G1 F" + mWorkD.pri.pri.iSpeedGlueAhead + " Z" + mWorkD.cal.let.dbHeightLayer * (double)(n + 1) + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
				}
				else
				{
					sw.WriteLine(";start printf");
					sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " X" + num9 + " Y" + num10);
					sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + (mWorkD.cal.let.dbHeightLayer * (double)(n + 1) + mWorkD.pri.pri.dbHeightIdle));
					sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " X" + num9 + " Y" + num10);
					sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + mWorkD.cal.let.dbHeightLayer * (double)(n + 1));
				}
				sw.WriteLine("G1 F" + mWorkD.cur.iSpeedWork + " X" + num9 + " Y" + num10);
				int count2 = workData.pageVectorNOW[k].Points.Count;
				int countEarlyOff = getCountEarlyOff(workData, k);
				for (int l = 1; l < count2; l++)
				{
					num11 = num9;
					num12 = num10;
					num9 = workData.pageVectorNOW[k].Points[l].X;
					num10 = workData.pageVectorNOW[k].Points[l].Y;
					mWorkD.cur.dbPosCur[0] = num9;
					mWorkD.cur.dbPosCur[1] = num10;
					num15 = Math.Sqrt((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12));
					if (!(Math.Abs(num15) < 0.001))
					{
						double num19 = mWorkD.cur.iSpeedWork;
						double num20 = mWorkD.pri.pri.iSpeedGlueAhead;
						double dbGlueWidth = mWorkD.cal.foo.dbGlueWidth;
						if (l < countEarlyOff)
						{
							mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += getCurGlueDistance(mWorkD.cur.iSpeedWork, num15, dbGlueWidth);
						}
						sw.WriteLine("G1 X" + num9 + " Y" + num10 + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
					}
				}
				array[mWorkD.cur.iGlueNo] = true;
			}
			return true;
		}
		return false;
	}

	private bool footStepProcess_horizontal(StreamWriter sw, WorkData wd, int n, double h, int no)
	{
		WorkData workData = new WorkData();
		workData.pageVectorNOW = new List<GroupPoint>();
		if (no < 0 || no > 6)
		{
			return false;
		}
		double num = mWorkD.cal.foo.dbHeight[no];
		double num2 = mWorkD.cal.foo.dbWidth[no];
		if (num2 < h)
		{
			return false;
		}
		double num3 = num / h + 1.0;
		double num4 = num2 / num3;
		double num5 = mWorkD.cal.foo.dbPos[no];
		if (mWorkD.cal.let.bPrintDir)
		{
			num5 = mWorkD.cal.let.dbHeightShell - mWorkD.cal.foo.dbPos[no];
		}
		double num6 = num5 + num3 * h;
		double num7 = (double)n * h;
		int num8 = (int)(num5 / h) + 1;
		num4 = mWorkD.cal.foo.dbGlueOffsetXY;
		num3 = num2 / num4 + 1.0;
		num6 = num5 + h + 0.1;
		if (mWorkD.cal.foo.dbGlueThickness > 0.01)
		{
			num3 = num2 / num4 + 0.01;
			num6 = num5 + mWorkD.cal.foo.dbGlueThickness + 0.1;
		}
		if (mWorkD.cal.foo.bUsed[no] && num7 > num5 && num7 < num6)
		{
			if (!mWorkD.cur.bFootStepOffset[no])
			{
				mWorkD.cur.bFootStepOffset[no] = true;
			}
			for (int i = 0; (double)i < num3; i++)
			{
				bool union = true;
				double extra = 0.0 - num4 * (double)i - mWorkD.cal.foo.dbGlueOffsetXY;
				extraPoint(sw, wd, extra, union, workData, rect: true);
				mWorkD.cur.iSpeedWork = mWorkD.cal.foo.iSpeed;
				bool[] array = new bool[8];
				for (int j = 0; j < 8; j++)
				{
					array[j] = true;
				}
				double num9 = mWorkD.cur.dbPosCur[0];
				double num10 = mWorkD.cur.dbPosCur[1];
				double num11 = 0.0;
				double num12 = 0.0;
				double num13 = 0.0;
				double num14 = 0.0;
				double num15 = 0.0;
				double num16 = 10.0;
				int count = workData.pageVectorNOW.Count;
				if (count <= 0)
				{
					return false;
				}
				for (int j = 0; j < count; j++)
				{
					num11 = num9;
					num12 = num10;
					num9 = workData.pageVectorNOW[j].Points[0].X;
					num10 = workData.pageVectorNOW[j].Points[0].Y;
					if (array[mWorkD.cur.iGlueNo])
					{
						num15 = Math.Sqrt((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12));
						num16 = 10.0;
						if (num15 > num16)
						{
							num15 = num16 / num15;
							num13 = num11 + num15 * (num9 - num11);
							num14 = num12 + num15 * (num10 - num12);
						}
						else
						{
							num13 = num11 + num16;
							num14 = num12 + num16;
						}
						mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] -= mWorkD.pri.glu.dbDisGlueBack;
						sw.WriteLine("G1 F" + mWorkD.pri.pri.iSpeedGlueBack + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
						sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + (mWorkD.cal.let.dbHeightLayer * (double)(n + 1) + mWorkD.pri.pri.dbHeightIdleSta));
						sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + (mWorkD.cal.let.dbHeightLayer * (double)(n + 1) + mWorkD.pri.pri.dbHeightIdle));
						writeGcode_G00(sw, num9, num10);
						sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " X" + num9 + " Y" + num10 + " Z" + mWorkD.cal.let.dbHeightLayer * (double)(n + 1));
						mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += mWorkD.pri.glu.dbDisGlueBack;
						sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " X" + num9 + " Y" + num10);
						sw.WriteLine("G1 F" + mWorkD.pri.pri.iSpeedGlueAhead + " X" + num9 + " Y" + num10 + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
						num15 = Math.Sqrt((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12));
						double num17 = mWorkD.pri.glu.dbCompensateNear[mWorkD.cur.iGlueNo];
						int num18 = (int)(num15 / mWorkD.pri.glu.dbCompensateDis[mWorkD.cur.iGlueNo]);
						num17 += mWorkD.pri.glu.dbCompensateFar[mWorkD.cur.iGlueNo] * (double)num18;
						mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += num17;
						sw.WriteLine("G1 F" + mWorkD.pri.pri.iSpeedGlueAhead + " Z" + mWorkD.cal.let.dbHeightLayer * (double)(n + 1) + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
					}
					else
					{
						sw.WriteLine(";start printf");
						sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " X" + num9 + " Y" + num10);
						sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + (mWorkD.cal.let.dbHeightLayer * (double)(n + 1) + mWorkD.pri.pri.dbHeightIdle));
						sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " X" + num9 + " Y" + num10);
						sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + mWorkD.cal.let.dbHeightLayer * (double)(n + 1));
					}
					sw.WriteLine("G1 F" + mWorkD.cur.iSpeedWork + " X" + num9 + " Y" + num10);
					int count2 = workData.pageVectorNOW[j].Points.Count;
					int countEarlyOff = getCountEarlyOff(workData, j);
					for (int k = 1; k < count2; k++)
					{
						num11 = num9;
						num12 = num10;
						num9 = workData.pageVectorNOW[j].Points[k].X;
						num10 = workData.pageVectorNOW[j].Points[k].Y;
						mWorkD.cur.dbPosCur[0] = num9;
						mWorkD.cur.dbPosCur[1] = num10;
						num15 = Math.Sqrt((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12));
						if (!(Math.Abs(num15) < 0.001))
						{
							double num19 = mWorkD.cur.iSpeedWork;
							double num20 = mWorkD.pri.pri.iSpeedGlueAhead;
							double dbGlueWidth = mWorkD.cal.foo.dbGlueWidth;
							if (k < countEarlyOff)
							{
								mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += getCurGlueDistance(mWorkD.cur.iSpeedWork, num15, dbGlueWidth);
							}
							sw.WriteLine("G1 X" + num9 + " Y" + num10 + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
						}
					}
					array[mWorkD.cur.iGlueNo] = true;
				}
			}
			return true;
		}
		return false;
	}

	private void preventCurlProcess(StreamWriter sw, WorkData wd, int n, double h)
	{
		int num = (int)((mWorkD.cal.pre.dbCurlHeight + 0.1) / h);
		if (n < num)
		{
			if (mWorkD.cal.pre.bCurlUsedOut)
			{
				preventCurlUpDateCoor(sw, wd, n, h, bExtra_in: false);
			}
			if (mWorkD.cal.pre.bCurlUsedIn)
			{
				preventCurlUpDateCoor(sw, wd, n, h, bExtra_in: true);
			}
		}
	}

	private void preventCurlUpDateCoor(StreamWriter sw, WorkData wd, int n, double h, bool bExtra_in)
	{
		WorkData workData = new WorkData();
		workData.pageVectorNOW = new List<GroupPoint>();
		WorkData workData2 = new WorkData();
		workData2.pageVectorNOW = new List<GroupPoint>();
		WorkData workData3 = new WorkData();
		workData3.pageVectorNOW = new List<GroupPoint>();
		WorkData workData4 = new WorkData();
		workData4.pageVectorNOW = new List<GroupPoint>();
		WorkData workData5 = new WorkData();
		workData5.pageVectorNOW = new List<GroupPoint>();
		bool union = true;
		double num = mWorkD.cal.pre.dbCurlWidth;
		if (mWorkD.cal.let.iThichnessCount > 1)
		{
			num += mWorkD.cal.let.dbThichnessOffset * (double)(mWorkD.cal.let.iThichnessCount - 1);
		}
		if (bExtra_in)
		{
			num = 0.0 - num;
		}
		else if (mWorkD.cal.col.bNozzleUsed)
		{
			num += mWorkD.cal.col.dbNozzleOffset;
			num += 0.5;
			if (mWorkD.cal.col.iNozzleCount > 1)
			{
				num += mWorkD.cal.col.dbGlueWidth * (double)(mWorkD.cal.col.iNozzleCount - 1);
			}
		}
		extraPoint(sw, wd, num, union, workData3);
		reverseWorkPoint(workData3, workData2);
		dasanWorkPoint(workData2, workData4);
		deleteSamePoint(workData4);
		double r_max = 30.0;
		preventCurlFindAngle(sw, workData4, r_max);
		preventCurlFindPointV(sw, workData4, workData, bExtra_in);
		if (nDYSXMode == 0)
		{
			sw.WriteLine(";Y max,preventCurlUpDateCoor");
			copyPoint(workData, workData5);
			for (int i = 0; i < workData5.pageVectorNOW.Count; i++)
			{
				workData5.pageVectorNOW[i].Selected = false;
			}
			workData.pageVectorNOW.Clear();
			for (int i = 0; i < workData5.pageVectorNOW.Count; i++)
			{
				int num2 = -1;
				double num3 = -10000.0;
				double num4 = 0.0;
				for (int j = 0; j < workData5.pageVectorNOW.Count; j++)
				{
					if (!workData5.pageVectorNOW[j].Selected)
					{
						num4 = workData5.pageVectorNOW[j].Points[0].Y;
						if (num4 > num3)
						{
							num3 = num4;
							num2 = j;
						}
					}
				}
				if (num2 > -1)
				{
					workData5.pageVectorNOW[num2].Selected = true;
					GroupPoint groupPoint = new GroupPoint();
					for (int k = 0; k < workData5.pageVectorNOW[num2].Points.Count; k++)
					{
						cncPoint cncPoint2 = new cncPoint();
						cncPoint2.X = workData5.pageVectorNOW[num2].Points[k].X;
						cncPoint2.Y = workData5.pageVectorNOW[num2].Points[k].Y;
						groupPoint.Points.Add(cncPoint2);
					}
					workData.pageVectorNOW.Add(groupPoint);
				}
			}
		}
		bool flag = false;
		if (!mWorkD.pri.pri.bHeadTear)
		{
			flag = true;
		}
		else if (n % 2 == 0)
		{
			flag = true;
		}
		if (flag)
		{
			workData5.pageVectorNOW.Clear();
			copyPoint(workData, workData5);
			workData.pageVectorNOW.Clear();
			for (int num5 = workData5.pageVectorNOW.Count - 1; num5 >= 0; num5--)
			{
				GroupPoint groupPoint = new GroupPoint();
				for (int k = 0; k < workData5.pageVectorNOW[num5].Points.Count; k++)
				{
					cncPoint cncPoint3 = new cncPoint();
					cncPoint3.X = workData5.pageVectorNOW[num5].Points[k].X;
					cncPoint3.Y = workData5.pageVectorNOW[num5].Points[k].Y;
					groupPoint.Points.Add(cncPoint3);
				}
				workData.pageVectorNOW.Add(groupPoint);
			}
		}
		if (n == 0)
		{
			mWorkD.cur.iSpeedWork = mWorkD.pri.pri.iSpeedFirstLayer;
		}
		else
		{
			mWorkD.cur.iSpeedWork = mWorkD.cal.pre.iSpeed;
		}
		bool[] array = new bool[8];
		for (int i = 0; i < 8; i++)
		{
			array[i] = true;
		}
		double num6 = mWorkD.cur.dbPosCur[0];
		double num7 = mWorkD.cur.dbPosCur[1];
		double num8 = 0.0;
		double num9 = 0.0;
		double num10 = 0.0;
		double num11 = 0.0;
		double num12 = 0.0;
		double num13 = 10.0;
		int count = workData.pageVectorNOW.Count;
		if (count <= 0)
		{
			return;
		}
		for (int i = 0; i < count; i++)
		{
			num8 = num6;
			num9 = num7;
			num6 = workData.pageVectorNOW[i].Points[0].X;
			num7 = workData.pageVectorNOW[i].Points[0].Y;
			if (array[mWorkD.cur.iGlueNo])
			{
				num12 = Math.Sqrt((num6 - num8) * (num6 - num8) + (num7 - num9) * (num7 - num9));
				num13 = 10.0;
				if (num12 > num13)
				{
					num12 = num13 / num12;
					num10 = num8 + num12 * (num6 - num8);
					num11 = num9 + num12 * (num7 - num9);
				}
				else
				{
					num10 = num8 + num13;
					num11 = num9 + num13;
				}
				mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] -= mWorkD.pri.glu.dbDisGlueBack;
				sw.WriteLine("G1 F" + mWorkD.pri.pri.iSpeedGlueBack + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
				sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + (mWorkD.cal.let.dbHeightLayer * (double)(n + 1) + mWorkD.pri.pri.dbHeightIdleSta));
				sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + (mWorkD.cal.let.dbHeightLayer * (double)(n + 1) + mWorkD.pri.pri.dbHeightIdle));
				writeGcode_G00(sw, num6, num7);
				sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " X" + num6 + " Y" + num7 + " Z" + mWorkD.cal.let.dbHeightLayer * (double)(n + 1));
				mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += mWorkD.pri.glu.dbDisGlueBack;
				sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " X" + num6 + " Y" + num7);
				sw.WriteLine("G1 F" + mWorkD.pri.pri.iSpeedGlueAhead + " X" + num6 + " Y" + num7 + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
				num12 = Math.Sqrt((num6 - num8) * (num6 - num8) + (num7 - num9) * (num7 - num9));
				double num14 = mWorkD.pri.glu.dbCompensateNear[mWorkD.cur.iGlueNo];
				int num15 = (int)(num12 / mWorkD.pri.glu.dbCompensateDis[mWorkD.cur.iGlueNo]);
				num14 += mWorkD.pri.glu.dbCompensateFar[mWorkD.cur.iGlueNo] * (double)num15;
				mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += num14;
				sw.WriteLine("G1 F" + mWorkD.pri.pri.iSpeedGlueAhead + " Z" + mWorkD.cal.let.dbHeightLayer * (double)(n + 1) + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
			}
			else
			{
				sw.WriteLine(";start printf");
				sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " X" + num6 + " Y" + num7);
				sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + (mWorkD.cal.let.dbHeightLayer * (double)(n + 1) + mWorkD.pri.pri.dbHeightIdle));
				sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " X" + num6 + " Y" + num7);
				sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + mWorkD.cal.let.dbHeightLayer * (double)(n + 1));
			}
			sw.WriteLine("G1 F" + mWorkD.cur.iSpeedWork + " X" + num6 + " Y" + num7);
			int count2 = workData.pageVectorNOW[i].Points.Count;
			int countEarlyOff = getCountEarlyOff(workData, i);
			for (int j = 1; j < count2; j++)
			{
				num8 = num6;
				num9 = num7;
				num6 = workData.pageVectorNOW[i].Points[j].X;
				num7 = workData.pageVectorNOW[i].Points[j].Y;
				mWorkD.cur.dbPosCur[0] = num6;
				mWorkD.cur.dbPosCur[1] = num7;
				num12 = Math.Sqrt((num6 - num8) * (num6 - num8) + (num7 - num9) * (num7 - num9));
				if (!(Math.Abs(num12) < 0.001))
				{
					double num16 = mWorkD.cur.iSpeedWork;
					double num17 = mWorkD.pri.pri.iSpeedGlueAhead;
					double dbCurlGlueWidth = mWorkD.cal.pre.dbCurlGlueWidth;
					if (j < countEarlyOff)
					{
						mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += getCurGlueDistance(mWorkD.cur.iSpeedWork, num12, dbCurlGlueWidth);
					}
					sw.WriteLine("G1 X" + num6 + " Y" + num7 + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
				}
			}
			array[mWorkD.cur.iGlueNo] = true;
		}
	}

	private void preventCurlPreSide(StreamWriter sw, WorkData wd, int n, double h, bool bExtra_in, int iOffsetNum)
	{
		WorkData workData = new WorkData();
		workData.pageVectorNOW = new List<GroupPoint>();
		WorkData workData2 = new WorkData();
		workData2.pageVectorNOW = new List<GroupPoint>();
		WorkData workData3 = new WorkData();
		workData3.pageVectorNOW = new List<GroupPoint>();
		WorkData workData4 = new WorkData();
		workData4.pageVectorNOW = new List<GroupPoint>();
		WorkData workData5 = new WorkData();
		workData5.pageVectorNOW = new List<GroupPoint>();
		WorkData workData6 = new WorkData();
		workData6.pageVectorNOW = new List<GroupPoint>();
		bool union = true;
		double extra = mWorkD.cal.let.dbOffsetPreSide - (double)iOffsetNum * (mWorkD.cal.let.dbThicknessOrigin + mWorkD.cal.let.dbThicknessCompensate);
		extraPoint(sw, wd, extra, union, workData3);
		copyPoint(workData3, workData6);
		judgeWordDataPin(workData6);
		workData3.pageVectorNOW.Clear();
		for (int i = 0; i < workData6.pageVectorNOW.Count; i++)
		{
			if (!workData6.pageVectorNOW[i].IndividualPoints)
			{
				GroupPoint groupPoint = new GroupPoint();
				for (int j = 0; j < workData6.pageVectorNOW[i].Points.Count; j++)
				{
					cncPoint cncPoint2 = new cncPoint();
					cncPoint2.X = workData6.pageVectorNOW[i].Points[j].X;
					cncPoint2.Y = workData6.pageVectorNOW[i].Points[j].Y;
					groupPoint.Points.Add(cncPoint2);
				}
				workData3.pageVectorNOW.Add(groupPoint);
			}
		}
		reverseWorkPoint(workData3, workData2);
		dasanWorkPoint(workData2, workData4);
		deleteSamePoint(workData4);
		double r_max = 30.0;
		preventCurlFindAngle(sw, workData4, r_max);
		preventCurlFindPointV(sw, workData4, workData, bExtra_in);
		for (int i = 0; i < workData.pageVectorNOW.Count; i++)
		{
			GroupPoint groupPoint = new GroupPoint();
			for (int j = 0; j < workData.pageVectorNOW[i].Points.Count; j++)
			{
				cncPoint cncPoint2 = new cncPoint();
				cncPoint2.X = workData.pageVectorNOW[i].Points[j].X;
				cncPoint2.Y = workData.pageVectorNOW[i].Points[j].Y;
				groupPoint.Points.Add(cncPoint2);
			}
			mWorkPreSide.pageVectorNOW.Add(groupPoint);
		}
		if (nDYSXMode == 0)
		{
			sw.WriteLine(";Y max,preventCurlUpDateCoor");
			copyPoint(workData, workData5);
			for (int i = 0; i < workData5.pageVectorNOW.Count; i++)
			{
				workData5.pageVectorNOW[i].Selected = false;
			}
			workData.pageVectorNOW.Clear();
			for (int i = 0; i < workData5.pageVectorNOW.Count; i++)
			{
				int num = -1;
				double num2 = -10000.0;
				double num3 = 0.0;
				for (int k = 0; k < workData5.pageVectorNOW.Count; k++)
				{
					if (!workData5.pageVectorNOW[k].Selected)
					{
						num3 = workData5.pageVectorNOW[k].Points[0].Y;
						if (num3 > num2)
						{
							num2 = num3;
							num = k;
						}
					}
				}
				if (num > -1)
				{
					workData5.pageVectorNOW[num].Selected = true;
					GroupPoint groupPoint = new GroupPoint();
					for (int j = 0; j < workData5.pageVectorNOW[num].Points.Count; j++)
					{
						cncPoint cncPoint2 = new cncPoint();
						cncPoint2.X = workData5.pageVectorNOW[num].Points[j].X;
						cncPoint2.Y = workData5.pageVectorNOW[num].Points[j].Y;
						groupPoint.Points.Add(cncPoint2);
					}
					workData.pageVectorNOW.Add(groupPoint);
				}
			}
		}
		if (n == 0)
		{
			mWorkD.cur.iSpeedWork = mWorkD.pri.pri.iSpeedFirstLayer;
		}
		else
		{
			mWorkD.cur.iSpeedWork = mWorkD.pri.pri.iSpeedWork;
		}
		bool[] array = new bool[8];
		for (int i = 0; i < 8; i++)
		{
			array[i] = false;
		}
		double num4 = mWorkD.cur.dbPosCur[0];
		double num5 = mWorkD.cur.dbPosCur[1];
		double num6 = 0.0;
		double num7 = 0.0;
		double num8 = 0.0;
		int count = workData.pageVectorNOW.Count;
		if (count <= 0)
		{
			return;
		}
		for (int i = 0; i < count; i++)
		{
			num6 = num4;
			num7 = num5;
			num4 = workData.pageVectorNOW[i].Points[0].X;
			num5 = workData.pageVectorNOW[i].Points[0].Y;
			if (array[mWorkD.cur.iGlueNo])
			{
				mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] -= mWorkD.pri.glu.dbDisGlueBack;
				sw.WriteLine("G1 F" + mWorkD.pri.pri.iSpeedGlueBack + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
				sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + (mWorkD.cal.let.dbHeightLayer * (double)(n + 1) + mWorkD.pri.pri.dbHeightIdleSta));
				sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + (mWorkD.cal.let.dbHeightLayer * (double)(n + 1) + mWorkD.pri.pri.dbHeightIdle));
				writeGcode_G00(sw, num4, num5);
				sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " X" + num4 + " Y" + num5 + " Z" + mWorkD.cal.let.dbHeightLayer * (double)(n + 1));
				mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += mWorkD.pri.glu.dbDisGlueBack;
				sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " X" + num4 + " Y" + num5);
				sw.WriteLine("G1 F" + mWorkD.pri.pri.iSpeedGlueAhead + " X" + num4 + " Y" + num5 + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
				num8 = Math.Sqrt((num4 - num6) * (num4 - num6) + (num5 - num7) * (num5 - num7));
				double num9 = mWorkD.pri.glu.dbCompensateNear[mWorkD.cur.iGlueNo];
				int num10 = (int)(num8 / mWorkD.pri.glu.dbCompensateDis[mWorkD.cur.iGlueNo]);
				num9 += mWorkD.pri.glu.dbCompensateFar[mWorkD.cur.iGlueNo] * (double)num10;
				mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += num9;
				sw.WriteLine("G1 F" + mWorkD.pri.pri.iSpeedGlueAhead + " Z" + mWorkD.cal.let.dbHeightLayer * (double)(n + 1) + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
			}
			else
			{
				sw.WriteLine(";start printf");
				if (0 == iOffsetNum)
				{
					writeGcode_G00(sw, num4, num5, bStartV: true);
				}
				else
				{
					writeGcode_G00(sw, num4, num5);
				}
				sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + (mWorkD.cal.let.dbHeightLayer * (double)(n + 1) + 0.1));
				sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " X" + num4 + " Y" + num5);
				sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + mWorkD.cal.let.dbHeightLayer * (double)(n + 1));
				if (iOffsetNum == 0 && mWorkD.pri.pri.dbDisClear > 0.1)
				{
					mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += mWorkD.pri.pri.dbDisClear;
					sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " X" + (num4 - 3.0) + " Y" + (num5 - 3.0) + " Z" + (mWorkD.cal.let.dbHeightLayer * (double)(n + 1) + 0.6));
					sw.WriteLine("G1 F" + mWorkD.cur.iSpeedWork + " E" + mWorkD.pri.pri.dbDisClear);
					sw.WriteLine("G1 F" + mWorkD.cur.iSpeedWork + " Z" + mWorkD.cal.let.dbHeightLayer * (double)(n + 1));
				}
			}
			sw.WriteLine("G1 F" + mWorkD.cur.iSpeedWork + " X" + num4 + " Y" + num5);
			int count2 = workData.pageVectorNOW[i].Points.Count;
			int countEarlyOff = getCountEarlyOff(workData, i);
			for (int k = 1; k < count2; k++)
			{
				num6 = num4;
				num7 = num5;
				num4 = workData.pageVectorNOW[i].Points[k].X;
				num5 = workData.pageVectorNOW[i].Points[k].Y;
				mWorkD.cur.dbPosCur[0] = num4;
				mWorkD.cur.dbPosCur[1] = num5;
				num8 = Math.Sqrt((num4 - num6) * (num4 - num6) + (num5 - num7) * (num5 - num7));
				if (!(Math.Abs(num8) < 0.001))
				{
					double num11 = mWorkD.cur.iSpeedWork;
					double num12 = mWorkD.pri.pri.iSpeedGlueAhead;
					double dbCurlGlueWidth = mWorkD.cal.pre.dbCurlGlueWidth;
					if (k < countEarlyOff)
					{
						mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += getCurGlueDistance(mWorkD.cur.iSpeedWork, num8, dbCurlGlueWidth);
					}
					sw.WriteLine("G1 X" + num4 + " Y" + num5 + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
				}
			}
			array[mWorkD.cur.iGlueNo] = true;
		}
	}

	public double getAngle(cncPoint p1, cncPoint p2)
	{
		double num = 3.1415926;
		double num2 = 0.0;
		if (Math.Abs(p1.Y - p2.Y) < 0.001)
		{
			if (p1.X <= p2.X)
			{
				return 0.0;
			}
			return 0.0 - num;
		}
		if (Math.Abs(p1.X - p2.X) < 0.001)
		{
			if (p1.Y <= p2.Y)
			{
				return num / 2.0;
			}
			return (0.0 - num) / 2.0;
		}
		return Math.Atan2(p2.Y - p1.Y, p2.X - p1.X);
	}

	private void preventCurlFindAngle(StreamWriter sw, WorkData wd, double r_max)
	{
		int num = 0;
		int count = wd.pageVectorNOW.Count;
		for (int i = 0; i < count; i++)
		{
			double num2 = 0.0;
			int count2 = wd.pageVectorNOW[i].Points.Count;
			for (int j = 2; j < count2; j++)
			{
				cncPoint cncPoint2 = new cncPoint();
				cncPoint cncPoint3 = new cncPoint();
				cncPoint cncPoint4 = new cncPoint();
				cncPoint2 = wd.pageVectorNOW[i].Points[j - 2];
				cncPoint3 = wd.pageVectorNOW[i].Points[j - 1];
				cncPoint4 = wd.pageVectorNOW[i].Points[j];
				double angle = getAngle(cncPoint2, cncPoint3);
				double angle2 = getAngle(cncPoint3, cncPoint4);
				double num3 = (angle2 - angle) * 180.0 / 3.1415926;
				if (Math.Abs(num3) < 0.001)
				{
					if (Math.Abs(num2) > r_max)
					{
						if (j > 8)
						{
							wd.pageVectorNOW[i].Points[j - 8].Selected = true;
						}
						num++;
					}
					num2 = 0.0;
				}
				else
				{
					num2 += num3;
				}
			}
		}
		int num4 = num;
	}

	private void preventCurlFindPointV(StreamWriter sw, WorkData wd, WorkData wd_new, bool bExtra_in)
	{
		if (wd_new.pageVectorNOW == null)
		{
			wd_new.pageVectorNOW = new List<GroupPoint>();
		}
		else
		{
			wd_new.pageVectorNOW.Clear();
		}
		double dbCurlLong = mWorkD.cal.pre.dbCurlLong;
		double dbCurlWidth = mWorkD.cal.pre.dbCurlWidth;
		double dbCurlPressureWidth = mWorkD.cal.pre.dbCurlPressureWidth;
		double dbCurlGap = mWorkD.cal.pre.dbCurlGap;
		if (dbCurlLong < 1.0 || dbCurlGap < 1.0)
		{
			return;
		}
		int count = wd.pageVectorNOW.Count;
		for (int i = 0; i < count; i++)
		{
			int num = 0;
			double num2 = 0.0;
			int count2 = wd.pageVectorNOW[i].Points.Count;
			for (num = 1; num < count2; num++)
			{
				if (wd.pageVectorNOW[i].Points[num].Selected)
				{
					num2 = 0.0;
				}
				cncPoint cncPoint2 = new cncPoint();
				cncPoint cncPoint3 = new cncPoint();
				cncPoint2.X = wd.pageVectorNOW[i].Points[num - 1].X;
				cncPoint2.Y = wd.pageVectorNOW[i].Points[num - 1].Y;
				cncPoint3.X = wd.pageVectorNOW[i].Points[num].X;
				cncPoint3.Y = wd.pageVectorNOW[i].Points[num].Y;
				num2 += Math.Sqrt((cncPoint3.X - cncPoint2.X) * (cncPoint3.X - cncPoint2.X) + (cncPoint3.Y - cncPoint2.Y) * (cncPoint3.Y - cncPoint2.Y));
				if (num2 >= dbCurlLong + dbCurlGap)
				{
					wd.pageVectorNOW[i].Points[num].Selected = true;
					num2 = 0.0;
				}
			}
		}
		for (int i = 0; i < wd.pageVectorNOW.Count; i++)
		{
			GroupPoint groupPoint = new GroupPoint();
			int num = 0;
			int num3 = 0;
			int count2 = wd.pageVectorNOW[i].Points.Count;
			for (num = 0; num < count2; num++)
			{
				cncPoint cncPoint4 = new cncPoint();
				cncPoint4.X = wd.pageVectorNOW[i].Points[num].X;
				cncPoint4.Y = wd.pageVectorNOW[i].Points[num].Y;
				groupPoint.Points.Add(cncPoint4);
				if (!wd.pageVectorNOW[i].Points[num].Selected || num <= 0)
				{
					continue;
				}
				double num2 = 0.0;
				for (num3 = num; num3 > 1; num3--)
				{
					cncPoint cncPoint5 = new cncPoint();
					cncPoint cncPoint6 = new cncPoint();
					cncPoint5.X = wd.pageVectorNOW[i].Points[num3].X;
					cncPoint5.Y = wd.pageVectorNOW[i].Points[num3].Y;
					cncPoint6.X = wd.pageVectorNOW[i].Points[num3 - 1].X;
					cncPoint6.Y = wd.pageVectorNOW[i].Points[num3 - 1].Y;
					num2 += Math.Sqrt((cncPoint6.X - cncPoint5.X) * (cncPoint6.X - cncPoint5.X) + (cncPoint6.Y - cncPoint5.Y) * (cncPoint6.Y - cncPoint5.Y));
					if (num2 > dbCurlGap / 2.0)
					{
						break;
					}
					groupPoint.Points.RemoveAt(groupPoint.Points.Count - 1);
				}
				cncPoint cncPoint3 = new cncPoint();
				cncPoint cncPoint7 = new cncPoint();
				cncPoint cncPoint8 = new cncPoint();
				cncPoint cncPoint9 = new cncPoint();
				cncPoint cncPoint10 = new cncPoint();
				cncPoint3 = wd.pageVectorNOW[i].Points[num - 1];
				cncPoint7 = wd.pageVectorNOW[i].Points[num];
				num2 = Math.Abs(dbCurlWidth - dbCurlPressureWidth);
				getPoint2Line(cncPoint3, cncPoint7, num2, cncPoint8, cncPoint9);
				double num4 = cncPoint7.X - cncPoint3.X;
				double num5 = cncPoint7.Y - cncPoint3.Y;
				double num6 = cncPoint8.X - cncPoint3.X;
				double num7 = cncPoint8.Y - cncPoint3.Y;
				double num8 = num4 * num7 - num5 * num6;
				if (bExtra_in)
				{
					num8 = 0.0 - num8;
				}
				if (Math.Abs(num8) < 0.001)
				{
					continue;
				}
				if (num2 > 0.0)
				{
					cncPoint10 = ((!(num8 < 0.0)) ? cncPoint8 : cncPoint9);
				}
				else
				{
					cncPoint10 = ((!(num8 < 0.0)) ? cncPoint9 : cncPoint8);
				}
				groupPoint.Points.Add(cncPoint10);
				num2 = 0.0;
				for (num3 = num; num3 < count2 - 1; num3++)
				{
					cncPoint cncPoint5 = new cncPoint();
					cncPoint cncPoint6 = new cncPoint();
					cncPoint5.X = wd.pageVectorNOW[i].Points[num3].X;
					cncPoint5.Y = wd.pageVectorNOW[i].Points[num3].Y;
					cncPoint6.X = wd.pageVectorNOW[i].Points[num3 + 1].X;
					cncPoint6.Y = wd.pageVectorNOW[i].Points[num3 + 1].Y;
					num2 += Math.Sqrt((cncPoint6.X - cncPoint5.X) * (cncPoint6.X - cncPoint5.X) + (cncPoint6.Y - cncPoint5.Y) * (cncPoint6.Y - cncPoint5.Y));
					if (num2 > dbCurlGap / 2.0)
					{
						break;
					}
				}
				num = num3;
			}
			cncPoint cncPoint11 = new cncPoint();
			cncPoint cncPoint12 = new cncPoint();
			cncPoint11.X = wd.pageVectorNOW[i].Points[wd.pageVectorNOW[i].Points.Count - 1].X;
			cncPoint11.Y = wd.pageVectorNOW[i].Points[wd.pageVectorNOW[i].Points.Count - 1].Y;
			cncPoint12.X = groupPoint.Points[groupPoint.Points.Count - 1].X;
			cncPoint12.Y = groupPoint.Points[groupPoint.Points.Count - 1].Y;
			if (Math.Sqrt((cncPoint11.X - cncPoint12.X) * (cncPoint11.X - cncPoint12.X) + (cncPoint11.Y - cncPoint12.Y) * (cncPoint11.Y - cncPoint12.Y)) > 0.001)
			{
				groupPoint.Points.Add(cncPoint11);
			}
			wd_new.pageVectorNOW.Add(groupPoint);
		}
	}

	private bool getPoint2Line(cncPoint p1, cncPoint p2, double D, cncPoint p3, cncPoint p4)
	{
		if (Math.Abs(D) < 0.001)
		{
			return false;
		}
		if (Math.Sqrt((p1.X - p2.X) * (p1.X - p2.X) + (p1.Y - p2.Y) * (p1.Y - p2.Y)) < 0.001)
		{
			return false;
		}
		if (Math.Abs(p1.X - p2.X) < 0.001)
		{
			p3.X = p2.X + D;
			p3.Y = p2.Y;
			p4.X = p2.X - D;
			p4.Y = p2.Y;
		}
		else if (Math.Abs(p1.Y - p2.Y) < 0.001)
		{
			p3.X = p2.X;
			p3.Y = p2.Y - D;
			p4.X = p2.X;
			p4.Y = p2.Y + D;
		}
		else
		{
			double num = (p1.Y - p2.Y) / (p1.X - p2.X);
			double num2 = -1.0 / num;
			double num3 = num2;
			double num4 = p2.Y - num3 * p2.X;
			double num5 = p2.X;
			double num6 = p2.Y;
			double num7 = 1.0 + num3 * num3;
			double num8 = 2.0 * num3 * num4 - 2.0 * num6 * num3 - 2.0 * num5;
			double num9 = num4 * num4 - 2.0 * num6 * num4 + num5 * num5 + num6 * num6 - D * D;
			double num10 = (0.0 - num8 - Math.Sqrt(num8 * num8 - 4.0 * num7 * num9)) / (2.0 * num7);
			double num11 = num3 * num10 + num4;
			double num12 = (0.0 - num8 + Math.Sqrt(num8 * num8 - 4.0 * num7 * num9)) / (2.0 * num7);
			double num13 = num3 * num12 + num4;
			p3.X = num10;
			p3.Y = num11;
			p4.X = num12;
			p4.Y = num13;
		}
		return true;
	}

	private void surroundSideProcess_flat(StreamWriter sw, WorkData wd, int n, double h)
	{
		if (!mWorkD.cal.sur.bUsedFlat)
		{
			return;
		}
		WorkData workData = new WorkData();
		workData.pageVectorNOW = new List<GroupPoint>();
		double dbHeight = mWorkD.cal.sur.dbHeight1;
		if (dbHeight < h || (double)n * h > dbHeight)
		{
			return;
		}
		double num = dbHeight / h + 1.0;
		double dbWidth = mWorkD.cal.sur.dbWidth;
		double dbGlueWidth = mWorkD.cal.sur.dbGlueWidth;
		double dbOffsetFlat = mWorkD.cal.sur.dbOffsetFlat;
		if (dbWidth < 0.0 || dbGlueWidth < 0.0 || dbOffsetFlat < 0.0)
		{
			return;
		}
		double dbGlueWidth2 = mWorkD.cal.sur.dbGlueWidth;
		double num2 = (dbWidth - dbGlueWidth) / dbOffsetFlat;
		double num3 = 0.0;
		for (int i = 0; i < (int)num2; i++)
		{
			bool union = true;
			num3 = ((!mWorkD.cal.sur.bOutside) ? (num3 - dbOffsetFlat) : (num3 + dbOffsetFlat));
			extraPoint(sw, wd, num3, union, workData);
			if (n == 0)
			{
				mWorkD.cur.iSpeedWork = mWorkD.pri.pri.iSpeedFirstLayer;
			}
			else
			{
				mWorkD.cur.iSpeedWork = mWorkD.cal.sur.iSpeed;
			}
			bool[] array = new bool[8];
			for (int j = 0; j < 8; j++)
			{
				array[j] = true;
			}
			double num4 = mWorkD.cur.dbPosCur[0];
			double num5 = mWorkD.cur.dbPosCur[1];
			double num6 = 0.0;
			double num7 = 0.0;
			double num8 = 0.0;
			double num9 = 0.0;
			double num10 = 0.0;
			double num11 = 10.0;
			int count = workData.pageVectorNOW.Count;
			if (count <= 0)
			{
				break;
			}
			for (int j = 0; j < count; j++)
			{
				num6 = num4;
				num7 = num5;
				num4 = workData.pageVectorNOW[j].Points[0].X;
				num5 = workData.pageVectorNOW[j].Points[0].Y;
				if (array[mWorkD.cur.iGlueNo])
				{
					num10 = Math.Sqrt((num4 - num6) * (num4 - num6) + (num5 - num7) * (num5 - num7));
					num11 = 10.0;
					if (num10 > num11)
					{
						num10 = num11 / num10;
						num8 = num6 + num10 * (num4 - num6);
						num9 = num7 + num10 * (num5 - num7);
					}
					else
					{
						num8 = num6 + num11;
						num9 = num7 + num11;
					}
					mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] -= mWorkD.pri.glu.dbDisGlueBack;
					sw.WriteLine("G1 F" + mWorkD.pri.pri.iSpeedGlueBack + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
					sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + (mWorkD.cal.let.dbHeightLayer * (double)(n + 1) + mWorkD.pri.pri.dbHeightIdleSta));
					sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + (mWorkD.cal.let.dbHeightLayer * (double)(n + 1) + mWorkD.pri.pri.dbHeightIdle));
					writeGcode_G00(sw, num4, num5);
					sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " X" + num4 + " Y" + num5 + " Z" + mWorkD.cal.let.dbHeightLayer * (double)(n + 1));
					mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += mWorkD.pri.glu.dbDisGlueBack;
					sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " X" + num4 + " Y" + num5);
					sw.WriteLine("G1 F" + mWorkD.pri.pri.iSpeedGlueAhead + " X" + num4 + " Y" + num5 + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
					num10 = Math.Sqrt((num4 - num6) * (num4 - num6) + (num5 - num7) * (num5 - num7));
					double num12 = mWorkD.pri.glu.dbCompensateNear[mWorkD.cur.iGlueNo];
					int num13 = (int)(num10 / mWorkD.pri.glu.dbCompensateDis[mWorkD.cur.iGlueNo]);
					num12 += mWorkD.pri.glu.dbCompensateFar[mWorkD.cur.iGlueNo] * (double)num13;
					mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += num12;
					sw.WriteLine("G1 F" + mWorkD.pri.pri.iSpeedGlueAhead + " Z" + mWorkD.cal.let.dbHeightLayer * (double)(n + 1) + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
				}
				else
				{
					sw.WriteLine(";start printf");
					sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " X" + num4 + " Y" + num5);
					sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + (mWorkD.cal.let.dbHeightLayer * (double)(n + 1) + mWorkD.pri.pri.dbHeightIdle));
					sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " X" + num4 + " Y" + num5);
					sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + mWorkD.cal.let.dbHeightLayer * (double)(n + 1));
				}
				sw.WriteLine("G1 F" + mWorkD.cur.iSpeedWork + " X" + num4 + " Y" + num5);
				int count2 = workData.pageVectorNOW[j].Points.Count;
				int countEarlyOff = getCountEarlyOff(workData, j);
				for (int k = 1; k < count2; k++)
				{
					num6 = num4;
					num7 = num5;
					num4 = workData.pageVectorNOW[j].Points[k].X;
					num5 = workData.pageVectorNOW[j].Points[k].Y;
					mWorkD.cur.dbPosCur[0] = num4;
					mWorkD.cur.dbPosCur[1] = num5;
					num10 = Math.Sqrt((num4 - num6) * (num4 - num6) + (num5 - num7) * (num5 - num7));
					if (!(Math.Abs(num10) < 0.001))
					{
						double num14 = mWorkD.cur.iSpeedWork;
						double num15 = mWorkD.pri.pri.iSpeedGlueAhead;
						double dbGlueWidth3 = mWorkD.cal.sur.dbGlueWidth;
						if (k < countEarlyOff)
						{
							mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += getCurGlueDistance(mWorkD.cur.iSpeedWork, num10, dbGlueWidth3);
						}
						sw.WriteLine("G1 X" + num4 + " Y" + num5 + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
					}
				}
				array[mWorkD.cur.iGlueNo] = true;
			}
		}
	}

	private void surroundSideProcess_sharp(StreamWriter sw, WorkData wd, int n, double h)
	{
		if (!mWorkD.cal.sur.bUsedSharp)
		{
			return;
		}
		WorkData workData = new WorkData();
		workData.pageVectorNOW = new List<GroupPoint>();
		double dbHeight = mWorkD.cal.sur.dbHeight2;
		double dbWidth = mWorkD.cal.sur.dbWidth;
		if (dbWidth < h || n < 2)
		{
			return;
		}
		double num = dbHeight / h + 1.0;
		double num2 = dbWidth / num;
		double num3 = 0.0;
		double num4 = num3 + num * h;
		double num5 = (double)n * h;
		int num6 = (int)(num3 / h) + 1;
		if (!(num5 >= num3) || !(num5 < num4))
		{
			return;
		}
		if (!mWorkD.cur.bSharpOffset)
		{
			if (mWorkFootStep_sharp.pageVectorNOW == null)
			{
				mWorkFootStep_sharp.pageVectorNOW = new List<GroupPoint>();
			}
			else
			{
				mWorkFootStep_sharp.pageVectorNOW.Clear();
			}
			for (int i = 0; i < wd.pageVectorNOW.Count; i++)
			{
				GroupPoint groupPoint = new GroupPoint();
				for (int j = 0; j < wd.pageVectorNOW[i].Points.Count; j++)
				{
					cncPoint cncPoint2 = new cncPoint();
					cncPoint2.X = wd.pageVectorNOW[i].Points[j].X;
					cncPoint2.Y = wd.pageVectorNOW[i].Points[j].Y;
					groupPoint.Points.Add(cncPoint2);
				}
				mWorkFootStep_sharp.pageVectorNOW.Add(groupPoint);
			}
			mWorkD.cur.bSharpOffset = true;
		}
		bool union = true;
		double extra = 0.0 - num2 * (double)((n - num6 > 0) ? (n - num6) : 0) - mWorkD.cal.sur.dbOffsetSharp;
		if (mWorkD.cal.sur.bOutside)
		{
			extra = num2 * (double)((n - num6 > 0) ? (n - num6) : 0) + mWorkD.cal.sur.dbOffsetSharp;
		}
		extraPoint(sw, mWorkFootStep_sharp, extra, union, workData);
		mWorkD.cur.iSpeedWork = mWorkD.cal.sur.iSpeed;
		bool[] array = new bool[8];
		for (int k = 0; k < 8; k++)
		{
			array[k] = true;
		}
		double num7 = mWorkD.cur.dbPosCur[0];
		double num8 = mWorkD.cur.dbPosCur[1];
		double num9 = 0.0;
		double num10 = 0.0;
		double num11 = 0.0;
		double num12 = 0.0;
		double num13 = 0.0;
		double num14 = 10.0;
		int count = workData.pageVectorNOW.Count;
		if (count <= 0)
		{
			return;
		}
		for (int k = 0; k < count; k++)
		{
			num9 = num7;
			num10 = num8;
			num7 = workData.pageVectorNOW[k].Points[0].X;
			num8 = workData.pageVectorNOW[k].Points[0].Y;
			if (array[mWorkD.cur.iGlueNo])
			{
				num13 = Math.Sqrt((num7 - num9) * (num7 - num9) + (num8 - num10) * (num8 - num10));
				num14 = 10.0;
				if (num13 > num14)
				{
					num13 = num14 / num13;
					num11 = num9 + num13 * (num7 - num9);
					num12 = num10 + num13 * (num8 - num10);
				}
				else
				{
					num11 = num9 + num14;
					num12 = num10 + num14;
				}
				mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] -= mWorkD.pri.glu.dbDisGlueBack;
				sw.WriteLine("G1 F" + mWorkD.pri.pri.iSpeedGlueBack + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
				sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + (mWorkD.cal.let.dbHeightLayer * (double)(n + 1) + mWorkD.pri.pri.dbHeightIdleSta));
				sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + (mWorkD.cal.let.dbHeightLayer * (double)(n + 1) + mWorkD.pri.pri.dbHeightIdle));
				writeGcode_G00(sw, num7, num8);
				sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " X" + num7 + " Y" + num8 + " Z" + mWorkD.cal.let.dbHeightLayer * (double)(n + 1));
				mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += mWorkD.pri.glu.dbDisGlueBack;
				sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " X" + num7 + " Y" + num8);
				sw.WriteLine("G1 F" + mWorkD.pri.pri.iSpeedGlueAhead + " X" + num7 + " Y" + num8 + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
				num13 = Math.Sqrt((num7 - num9) * (num7 - num9) + (num8 - num10) * (num8 - num10));
				double num15 = mWorkD.pri.glu.dbCompensateNear[mWorkD.cur.iGlueNo];
				int num16 = (int)(num13 / mWorkD.pri.glu.dbCompensateDis[mWorkD.cur.iGlueNo]);
				num15 += mWorkD.pri.glu.dbCompensateFar[mWorkD.cur.iGlueNo] * (double)num16;
				mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += num15;
				sw.WriteLine("G1 F" + mWorkD.pri.pri.iSpeedGlueAhead + " Z" + mWorkD.cal.let.dbHeightLayer * (double)(n + 1) + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
			}
			else
			{
				sw.WriteLine(";start printf");
				sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " X" + num7 + " Y" + num8);
				sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + (mWorkD.cal.let.dbHeightLayer * (double)(n + 1) + mWorkD.pri.pri.dbHeightIdle));
				sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " X" + num7 + " Y" + num8);
				sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + mWorkD.cal.let.dbHeightLayer * (double)(n + 1));
			}
			sw.WriteLine("G1 F" + mWorkD.cur.iSpeedWork + " X" + num7 + " Y" + num8);
			int count2 = workData.pageVectorNOW[k].Points.Count;
			int countEarlyOff = getCountEarlyOff(workData, k);
			for (int l = 1; l < count2; l++)
			{
				num9 = num7;
				num10 = num8;
				num7 = workData.pageVectorNOW[k].Points[l].X;
				num8 = workData.pageVectorNOW[k].Points[l].Y;
				mWorkD.cur.dbPosCur[0] = num7;
				mWorkD.cur.dbPosCur[1] = num8;
				num13 = Math.Sqrt((num7 - num9) * (num7 - num9) + (num8 - num10) * (num8 - num10));
				if (!(Math.Abs(num13) < 0.001))
				{
					double num17 = mWorkD.cur.iSpeedWork;
					double num18 = mWorkD.pri.pri.iSpeedGlueAhead;
					double dbGlueWidth = mWorkD.cal.sur.dbGlueWidth;
					if (l < countEarlyOff)
					{
						mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += getCurGlueDistance(mWorkD.cur.iSpeedWork, num13, dbGlueWidth);
					}
					sw.WriteLine("G1 X" + num7 + " Y" + num8 + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
				}
			}
			array[mWorkD.cur.iGlueNo] = true;
		}
	}

	private void surroundSideProcess_old(StreamWriter sw, WorkData wd, int n, double h, double inCurOffset)
	{
		if (!mWorkD.cal.sur.bUsedFlat)
		{
			return;
		}
		WorkData workData = new WorkData();
		workData.pageVectorNOW = new List<GroupPoint>();
		double dbHeight = mWorkD.cal.sur.dbHeight1;
		if (dbHeight < h || (double)n * h > dbHeight)
		{
			return;
		}
		double num = dbHeight / h + 1.0;
		double num2 = mWorkD.cal.sur.dbWbottom + (double)n * (mWorkD.cal.sur.dbWtop - mWorkD.cal.sur.dbWbottom) / num;
		if (num2 < h)
		{
			return;
		}
		double dbGlueWidth = mWorkD.cal.sur.dbGlueWidth;
		double num3 = num2 / dbGlueWidth;
		for (int i = 0; i < (int)num3; i++)
		{
			bool union = true;
			double extra = 0.0 - dbGlueWidth * (double)i + (inCurOffset - mWorkD.cal.sur.dbOffsetFlat);
			if (mWorkD.cal.sur.bOutside)
			{
				extra = dbGlueWidth * (double)i + (inCurOffset + mWorkD.cal.sur.dbOffsetFlat);
			}
			extraPoint(sw, wd, extra, union, workData);
			if (n == 0)
			{
				mWorkD.cur.iSpeedWork = mWorkD.pri.pri.iSpeedFirstLayer;
			}
			else
			{
				mWorkD.cur.iSpeedWork = mWorkD.cal.sur.iSpeed;
			}
			bool[] array = new bool[8];
			for (int j = 0; j < 8; j++)
			{
				array[j] = true;
			}
			double num4 = mWorkD.cur.dbPosCur[0];
			double num5 = mWorkD.cur.dbPosCur[1];
			double num6 = 0.0;
			double num7 = 0.0;
			double num8 = 0.0;
			double num9 = 0.0;
			double num10 = 0.0;
			double num11 = 10.0;
			int count = workData.pageVectorNOW.Count;
			if (count <= 0)
			{
				break;
			}
			for (int j = 0; j < count; j++)
			{
				num6 = num4;
				num7 = num5;
				num4 = workData.pageVectorNOW[j].Points[0].X;
				num5 = workData.pageVectorNOW[j].Points[0].Y;
				if (array[mWorkD.cur.iGlueNo])
				{
					num10 = Math.Sqrt((num4 - num6) * (num4 - num6) + (num5 - num7) * (num5 - num7));
					num11 = 10.0;
					if (num10 > num11)
					{
						num10 = num11 / num10;
						num8 = num6 + num10 * (num4 - num6);
						num9 = num7 + num10 * (num5 - num7);
					}
					else
					{
						num8 = num6 + num11;
						num9 = num7 + num11;
					}
					mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] -= mWorkD.pri.glu.dbDisGlueBack;
					sw.WriteLine("G1 F" + mWorkD.pri.pri.iSpeedGlueBack + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
					sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + (mWorkD.cal.let.dbHeightLayer * (double)(n + 1) + mWorkD.pri.pri.dbHeightIdleSta));
					sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + (mWorkD.cal.let.dbHeightLayer * (double)(n + 1) + mWorkD.pri.pri.dbHeightIdle));
					writeGcode_G00(sw, num4, num5);
					sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " X" + num4 + " Y" + num5 + " Z" + mWorkD.cal.let.dbHeightLayer * (double)(n + 1));
					mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += mWorkD.pri.glu.dbDisGlueBack;
					sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " X" + num4 + " Y" + num5);
					sw.WriteLine("G1 F" + mWorkD.pri.pri.iSpeedGlueAhead + " X" + num4 + " Y" + num5 + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
					num10 = Math.Sqrt((num4 - num6) * (num4 - num6) + (num5 - num7) * (num5 - num7));
					double num12 = mWorkD.pri.glu.dbCompensateNear[mWorkD.cur.iGlueNo];
					int num13 = (int)(num10 / mWorkD.pri.glu.dbCompensateDis[mWorkD.cur.iGlueNo]);
					num12 += mWorkD.pri.glu.dbCompensateFar[mWorkD.cur.iGlueNo] * (double)num13;
					mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += num12;
					sw.WriteLine("G1 F" + mWorkD.pri.pri.iSpeedGlueAhead + " Z" + mWorkD.cal.let.dbHeightLayer * (double)(n + 1) + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
				}
				else
				{
					sw.WriteLine(";start printf");
					sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " X" + num4 + " Y" + num5);
					sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + (mWorkD.cal.let.dbHeightLayer * (double)(n + 1) + mWorkD.pri.pri.dbHeightIdle));
					sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " X" + num4 + " Y" + num5);
					sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + mWorkD.cal.let.dbHeightLayer * (double)(n + 1));
				}
				sw.WriteLine("G1 F" + mWorkD.cur.iSpeedWork + " X" + num4 + " Y" + num5);
				int count2 = workData.pageVectorNOW[j].Points.Count;
				int countEarlyOff = getCountEarlyOff(workData, j);
				for (int k = 1; k < count2; k++)
				{
					num6 = num4;
					num7 = num5;
					num4 = workData.pageVectorNOW[j].Points[k].X;
					num5 = workData.pageVectorNOW[j].Points[k].Y;
					mWorkD.cur.dbPosCur[0] = num4;
					mWorkD.cur.dbPosCur[1] = num5;
					num10 = Math.Sqrt((num4 - num6) * (num4 - num6) + (num5 - num7) * (num5 - num7));
					if (!(Math.Abs(num10) < 0.001))
					{
						double num14 = mWorkD.cur.iSpeedWork;
						double num15 = mWorkD.pri.pri.iSpeedGlueAhead;
						double dbGlueWidth2 = mWorkD.cal.sur.dbGlueWidth;
						if (k < countEarlyOff)
						{
							mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += getCurGlueDistance(mWorkD.cur.iSpeedWork, num10, dbGlueWidth2);
						}
						sw.WriteLine("G1 X" + num4 + " Y" + num5 + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
					}
				}
				array[mWorkD.cur.iGlueNo] = true;
			}
		}
	}

	private void thichnessProcess(StreamWriter sw, WorkData wd, int n, double h, double inCurOffset)
	{
		if (mWorkD.cal.let.iThichnessCount < 2 || (mWorkD.cal.let.dbThichnessHeight > 0.1 && h * (double)n > mWorkD.cal.let.dbThichnessHeight))
		{
			return;
		}
		WorkData workData = new WorkData();
		workData.pageVectorNOW = new List<GroupPoint>();
		double dbThichnessOffset = mWorkD.cal.let.dbThichnessOffset;
		for (int i = 1; i < mWorkD.cal.let.iThichnessCount; i++)
		{
			bool union = true;
			double extra = dbThichnessOffset * (double)i + inCurOffset;
			extraPoint(sw, wd, extra, union, workData);
			if (n == 0)
			{
				mWorkD.cur.iSpeedWork = mWorkD.pri.pri.iSpeedFirstLayer;
			}
			else
			{
				mWorkD.cur.iSpeedWork = mWorkD.pri.pri.iSpeedWork;
			}
			bool[] array = new bool[8];
			for (int j = 0; j < 8; j++)
			{
				array[j] = true;
			}
			double num = mWorkD.cur.dbPosCur[0];
			double num2 = mWorkD.cur.dbPosCur[1];
			double num3 = 0.0;
			double num4 = 0.0;
			double num5 = 0.0;
			double num6 = 0.0;
			double num7 = 0.0;
			double num8 = 10.0;
			int count = workData.pageVectorNOW.Count;
			if (count <= 0)
			{
				break;
			}
			for (int j = 0; j < count; j++)
			{
				num3 = num;
				num4 = num2;
				num = workData.pageVectorNOW[j].Points[0].X;
				num2 = workData.pageVectorNOW[j].Points[0].Y;
				if (array[mWorkD.cur.iGlueNo])
				{
					num7 = Math.Sqrt((num - num3) * (num - num3) + (num2 - num4) * (num2 - num4));
					num8 = 10.0;
					if (num7 > num8)
					{
						num7 = num8 / num7;
						num5 = num3 + num7 * (num - num3);
						num6 = num4 + num7 * (num2 - num4);
					}
					else
					{
						num5 = num3 + num8;
						num6 = num4 + num8;
					}
					mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] -= mWorkD.pri.glu.dbDisGlueBack;
					sw.WriteLine("G1 F" + mWorkD.pri.pri.iSpeedGlueBack + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
					sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + (mWorkD.cal.let.dbHeightLayer * (double)(n + 1) + mWorkD.pri.pri.dbHeightIdleSta));
					sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + (mWorkD.cal.let.dbHeightLayer * (double)(n + 1) + mWorkD.pri.pri.dbHeightIdle));
					writeGcode_G00(sw, num, num2);
					sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " X" + num + " Y" + num2 + " Z" + mWorkD.cal.let.dbHeightLayer * (double)(n + 1));
					mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += mWorkD.pri.glu.dbDisGlueBack;
					sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " X" + num + " Y" + num2);
					sw.WriteLine("G1 F" + mWorkD.pri.pri.iSpeedGlueAhead + " X" + num + " Y" + num2 + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
					num7 = Math.Sqrt((num - num3) * (num - num3) + (num2 - num4) * (num2 - num4));
					double num9 = mWorkD.pri.glu.dbCompensateNear[mWorkD.cur.iGlueNo];
					int num10 = (int)(num7 / mWorkD.pri.glu.dbCompensateDis[mWorkD.cur.iGlueNo]);
					num9 += mWorkD.pri.glu.dbCompensateFar[mWorkD.cur.iGlueNo] * (double)num10;
					mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += num9;
					sw.WriteLine("G1 F" + mWorkD.pri.pri.iSpeedGlueAhead + " Z" + mWorkD.cal.let.dbHeightLayer * (double)(n + 1) + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
				}
				else
				{
					sw.WriteLine(";start printf");
					sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " X" + num + " Y" + num2);
					sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + (mWorkD.cal.let.dbHeightLayer * (double)(n + 1) + mWorkD.pri.pri.dbHeightIdle));
					sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " X" + num + " Y" + num2);
					sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + mWorkD.cal.let.dbHeightLayer * (double)(n + 1));
				}
				sw.WriteLine("G1 F" + mWorkD.cur.iSpeedWork + " X" + num + " Y" + num2);
				int count2 = workData.pageVectorNOW[j].Points.Count;
				int countEarlyOff = getCountEarlyOff(workData, j);
				for (int k = 1; k < count2; k++)
				{
					num3 = num;
					num4 = num2;
					num = workData.pageVectorNOW[j].Points[k].X;
					num2 = workData.pageVectorNOW[j].Points[k].Y;
					mWorkD.cur.dbPosCur[0] = num;
					mWorkD.cur.dbPosCur[1] = num2;
					num7 = Math.Sqrt((num - num3) * (num - num3) + (num2 - num4) * (num2 - num4));
					if (!(Math.Abs(num7) < 0.001))
					{
						double num11 = mWorkD.cur.iSpeedWork;
						double num12 = mWorkD.pri.pri.iSpeedGlueAhead;
						double dbGlueWidth = mWorkD.cal.let.dbThicknessOrigin + mWorkD.cal.let.dbThicknessCompensate;
						if (k < countEarlyOff)
						{
							mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += getCurGlueDistance(mWorkD.cur.iSpeedWork, num7, dbGlueWidth);
						}
						sw.WriteLine("G1 X" + num + " Y" + num2 + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
					}
				}
				array[mWorkD.cur.iGlueNo] = true;
			}
		}
	}

	private void thichnessProcess_Height(StreamWriter sw, WorkData wd, int n, double h, double inCurOffset)
	{
		if (mWorkD.cal.let.iThichnessCount < 2 || !(mWorkD.cal.let.dbThichnessHeight > 0.1) || h * (double)n <= mWorkD.cal.let.dbThichnessHeight)
		{
			return;
		}
		WorkData workData = new WorkData();
		workData.pageVectorNOW = new List<GroupPoint>();
		double dbThichnessOffset = mWorkD.cal.let.dbThichnessOffset;
		for (int i = mWorkD.cal.let.iThichnessCount - 1; i < mWorkD.cal.let.iThichnessCount; i++)
		{
			bool union = true;
			double extra = dbThichnessOffset * (double)i + inCurOffset;
			extraPoint(sw, wd, extra, union, workData);
		}
		wd.pageVectorNOW.Clear();
		for (int j = 0; j < workData.pageVectorNOW.Count; j++)
		{
			GroupPoint groupPoint = new GroupPoint();
			for (int k = 0; k < workData.pageVectorNOW[j].Points.Count; k++)
			{
				cncPoint cncPoint2 = new cncPoint();
				cncPoint2.X = workData.pageVectorNOW[j].Points[k].X;
				cncPoint2.Y = workData.pageVectorNOW[j].Points[k].Y;
				groupPoint.Points.Add(cncPoint2);
			}
			wd.pageVectorNOW.Add(groupPoint);
		}
	}

	private void printSortProcess(StreamWriter sw, WorkData wd, int n)
	{
		if (!mWorkD.pri.pri.bHeadTear || wd.pageVectorNOW.Count < 3)
		{
			return;
		}
		WorkData workData = new WorkData();
		workData.pageVectorNOW = new List<GroupPoint>();
		copyPoint(wd, workData);
		wd.pageVectorNOW.Clear();
		if (n % 2 == 1)
		{
			for (int i = workData.pageVectorNOW.Count - 2; i < workData.pageVectorNOW.Count; i++)
			{
				GroupPoint groupPoint = new GroupPoint();
				for (int j = 0; j < workData.pageVectorNOW[i].Points.Count; j++)
				{
					cncPoint cncPoint2 = new cncPoint();
					cncPoint2.X = workData.pageVectorNOW[i].Points[j].X;
					cncPoint2.Y = workData.pageVectorNOW[i].Points[j].Y;
					groupPoint.Points.Add(cncPoint2);
				}
				wd.pageVectorNOW.Add(groupPoint);
			}
			for (int i = workData.pageVectorNOW.Count - 3; i >= 0; i--)
			{
				GroupPoint groupPoint = new GroupPoint();
				for (int j = 0; j < workData.pageVectorNOW[i].Points.Count; j++)
				{
					cncPoint cncPoint2 = new cncPoint();
					cncPoint2.X = workData.pageVectorNOW[i].Points[j].X;
					cncPoint2.Y = workData.pageVectorNOW[i].Points[j].Y;
					groupPoint.Points.Add(cncPoint2);
				}
				wd.pageVectorNOW.Add(groupPoint);
			}
			return;
		}
		for (int i = 1; i >= 0; i--)
		{
			GroupPoint groupPoint = new GroupPoint();
			for (int j = 0; j < workData.pageVectorNOW[i].Points.Count; j++)
			{
				cncPoint cncPoint2 = new cncPoint();
				cncPoint2.X = workData.pageVectorNOW[i].Points[j].X;
				cncPoint2.Y = workData.pageVectorNOW[i].Points[j].Y;
				groupPoint.Points.Add(cncPoint2);
			}
			wd.pageVectorNOW.Add(groupPoint);
		}
		for (int i = 2; i < workData.pageVectorNOW.Count; i++)
		{
			GroupPoint groupPoint = new GroupPoint();
			for (int j = 0; j < workData.pageVectorNOW[i].Points.Count; j++)
			{
				cncPoint cncPoint2 = new cncPoint();
				cncPoint2.X = workData.pageVectorNOW[i].Points[j].X;
				cncPoint2.Y = workData.pageVectorNOW[i].Points[j].Y;
				groupPoint.Points.Add(cncPoint2);
			}
			wd.pageVectorNOW.Add(groupPoint);
		}
	}

	private void getWordDataFrameFirst(StreamWriter sw, WorkData wd, bool b = false)
	{
		if (!b)
		{
			return;
		}
		judgeWordDataPin(wd);
		int num = 0;
		for (int i = 0; i < wd.pageVectorNOW.Count; i++)
		{
			if (!wd.pageVectorNOW[i].IndividualPoints)
			{
				num = i;
				break;
			}
		}
		mLog.WriteLog("换色第一层为字框 a=" + num, "  ");
		WorkData workData = new WorkData();
		workData.pageVectorNOW = new List<GroupPoint>();
		if (0 != num)
		{
			for (int i = num; i < num + 1; i++)
			{
				GroupPoint groupPoint = new GroupPoint();
				for (int j = 0; j < wd.pageVectorNOW[i].Points.Count; j++)
				{
					cncPoint cncPoint2 = new cncPoint();
					cncPoint2.X = wd.pageVectorNOW[i].Points[j].X;
					cncPoint2.Y = wd.pageVectorNOW[i].Points[j].Y;
					groupPoint.Points.Add(cncPoint2);
				}
				workData.pageVectorNOW.Add(groupPoint);
			}
			for (int i = 0; i < num; i++)
			{
				GroupPoint groupPoint = new GroupPoint();
				for (int j = 0; j < wd.pageVectorNOW[i].Points.Count; j++)
				{
					cncPoint cncPoint2 = new cncPoint();
					cncPoint2.X = wd.pageVectorNOW[i].Points[j].X;
					cncPoint2.Y = wd.pageVectorNOW[i].Points[j].Y;
					groupPoint.Points.Add(cncPoint2);
				}
				workData.pageVectorNOW.Add(groupPoint);
			}
			for (int i = num + 1; i < wd.pageVectorNOW.Count; i++)
			{
				GroupPoint groupPoint = new GroupPoint();
				for (int j = 0; j < wd.pageVectorNOW[i].Points.Count; j++)
				{
					cncPoint cncPoint2 = new cncPoint();
					cncPoint2.X = wd.pageVectorNOW[i].Points[j].X;
					cncPoint2.Y = wd.pageVectorNOW[i].Points[j].Y;
					groupPoint.Points.Add(cncPoint2);
				}
				workData.pageVectorNOW.Add(groupPoint);
			}
			if (wd.pageVectorNOW.Count != workData.pageVectorNOW.Count)
			{
				MessageBox.Show("getWordDataFrameFirst,error");
			}
			mLog.WriteLog("a=" + wd.pageVectorNOW.Count, "b=" + workData.pageVectorNOW.Count);
			copyPoint(workData, wd);
		}
		cncPoint cncPoint3 = wd.pageVectorNOW[0].Points[1];
		double num2 = 5.0;
		double num3 = 0.0;
		int num4 = wd.pageVectorNOW[0].Points.Count - 1;
		for (int k = 0; k < num4; k++)
		{
			cncPoint cncPoint4 = wd.pageVectorNOW[0].Points[k];
			cncPoint cncPoint5 = wd.pageVectorNOW[0].Points[k + 1];
			num3 += Math.Sqrt((cncPoint4.X - cncPoint5.X) * (cncPoint4.X - cncPoint5.X) + (cncPoint4.Y - cncPoint5.Y) * (cncPoint4.Y - cncPoint5.Y));
			if (num3 > num2)
			{
				cncPoint3.X = cncPoint5.X;
				cncPoint3.Y = cncPoint5.Y;
				break;
			}
		}
		cncPoint cncPoint6 = wd.pageVectorNOW[0].Points[0];
		num4 = 1;
		do
		{
			bool flag = true;
			double num5 = cncPoint3.X;
			double num6 = cncPoint3.Y;
			double fXCen = cncPoint6.X;
			double fYCen = cncPoint6.Y;
			double fNewXPos = num5;
			double fNewYPos = num6;
			RotatePoint_double(num5, num6, fXCen, fYCen, 30 * num4, out fNewXPos, out fNewYPos);
			cncPoint cncPoint7 = new cncPoint();
			cncPoint7.X = fNewXPos;
			cncPoint7.Y = fNewYPos;
			if (!IsPointInsideShape(cncPoint7, wd.pageVectorNOW[0]))
			{
				cncPoint3.X = cncPoint7.X;
				cncPoint3.Y = cncPoint7.Y;
				break;
			}
			num4++;
		}
		while (num4 < 12);
		writeGcode_G00(sw, cncPoint3.X, cncPoint3.Y);
	}

	private void RotatePoint_double(double fXPos, double fYPos, double fXCen, double fYCen, double fAngle, out double fNewXPos, out double fNewYPos)
	{
		double num = fAngle / 180.0 * Math.PI;
		fNewXPos = Convert.ToSingle((fXPos - fXCen) * Math.Cos(num) - (fYPos - fYCen) * Math.Sin(num) + fXCen);
		fNewYPos = Convert.ToSingle((fXPos - fXCen) * Math.Sin(num) + (fYPos - fYCen) * Math.Cos(num) + fYCen);
		if (Math.Abs(fNewXPos) < 1E-06)
		{
			fNewXPos = 0.0;
		}
		if (Math.Abs(fNewYPos) < 1E-06)
		{
			fNewYPos = 0.0;
		}
	}

	private bool IsOddItem(StreamWriter sw, int n)
	{
		if (!mWorkD.pri.pri.bHeadTear)
		{
			return false;
		}
		int num = (int)(mWorkD.cal.let.dbHeightShell / mWorkD.cal.let.dbHeightLayer);
		if (n % 2 == 1 && n < num)
		{
			return true;
		}
		return false;
	}

	private bool connectWordProcess(StreamWriter sw, WorkData wd, WorkData rect, WorkData wd_new, int n, double h)
	{
		if (!mWorkD.cal.con.bUsed)
		{
			return false;
		}
		if (mWorkD.cal.con.bType)
		{
			return connectWordProcess_rhombus(sw, wd, rect, wd_new, n, h);
		}
		WorkData workData = new WorkData();
		workData.pageVectorNOW = new List<GroupPoint>();
		WorkData workData2 = new WorkData();
		workData2.pageVectorNOW = new List<GroupPoint>();
		for (int i = 0; i < rect.pageVectorNOW.Count; i++)
		{
			GroupPoint groupPoint = new GroupPoint();
			for (int j = 0; j < rect.pageVectorNOW[i].Points.Count; j++)
			{
				cncPoint cncPoint2 = new cncPoint();
				cncPoint2.X = rect.pageVectorNOW[i].Points[j].X;
				cncPoint2.Y = rect.pageVectorNOW[i].Points[j].Y;
				groupPoint.Points.Add(cncPoint2);
			}
			workData2.pageVectorNOW.Add(groupPoint);
		}
		double dbWidth = mWorkD.cal.con.dbWidth;
		double dbHeight = mWorkD.cal.con.dbHeight;
		double dbHeightLow = mWorkD.cal.con.dbHeightLow;
		double num = h * (double)n;
		if (!mWorkD.cal.let.bPrintDir)
		{
			if (num > dbHeight + dbHeightLow)
			{
				return false;
			}
		}
		else
		{
			double num2 = mWorkD.cal.let.dbHeightShell - mWorkD.cal.con.dbHeight - mWorkD.cal.con.dbHeightLow;
			if (num2 > 0.0 && num < num2)
			{
				return false;
			}
		}
		double num3 = Math.Abs(dbHeight / h) + 1.0;
		double num4 = dbWidth / 2.0 / num3;
		int num5 = (int)(dbHeightLow / h);
		if (!mWorkD.cal.let.bPrintDir)
		{
			if (num > dbHeightLow && num4 > 0.001)
			{
				for (int i = 0; i < workData2.pageVectorNOW.Count; i++)
				{
					cncPoint cncPoint3 = new cncPoint();
					cncPoint cncPoint4 = new cncPoint();
					cncPoint cncPoint5 = new cncPoint();
					cncPoint cncPoint6 = new cncPoint();
					cncPoint3.X = workData2.pageVectorNOW[i].Points[0].X;
					cncPoint3.Y = workData2.pageVectorNOW[i].Points[0].Y;
					cncPoint4.X = workData2.pageVectorNOW[i].Points[3].X;
					cncPoint4.Y = workData2.pageVectorNOW[i].Points[3].Y;
					cncPoint5.X = workData2.pageVectorNOW[i].Points[1].X;
					cncPoint5.Y = workData2.pageVectorNOW[i].Points[1].Y;
					cncPoint6.X = workData2.pageVectorNOW[i].Points[2].X;
					cncPoint6.Y = workData2.pageVectorNOW[i].Points[2].Y;
					double num6 = cncPoint4.X - cncPoint3.X;
					double num7 = cncPoint4.Y - cncPoint3.Y;
					double num8 = Math.Sqrt(num6 * num6 + num7 * num7) / 2.0 / num4;
					double num9 = num6 / 2.0 / num8;
					double num10 = num7 / 2.0 / num8;
					cncPoint3.X += num9 * (((double)(n - num5) < num8) ? ((double)(n - num5)) : num8);
					cncPoint3.Y += num10 * (((double)(n - num5) < num8) ? ((double)(n - num5)) : num8);
					cncPoint4.X -= num9 * (((double)(n - num5) < num8) ? ((double)(n - num5)) : num8);
					cncPoint4.Y -= num10 * (((double)(n - num5) < num8) ? ((double)(n - num5)) : num8);
					num6 = cncPoint6.X - cncPoint5.X;
					num7 = cncPoint6.Y - cncPoint5.Y;
					num8 = Math.Sqrt(num6 * num6 + num7 * num7) / 2.0 / num4;
					num9 = num6 / 2.0 / num8;
					num10 = num7 / 2.0 / num8;
					cncPoint5.X += num9 * (((double)(n - num5) < num8) ? ((double)(n - num5)) : num8);
					cncPoint5.Y += num10 * (((double)(n - num5) < num8) ? ((double)(n - num5)) : num8);
					cncPoint6.X -= num9 * (((double)(n - num5) < num8) ? ((double)(n - num5)) : num8);
					cncPoint6.Y -= num10 * (((double)(n - num5) < num8) ? ((double)(n - num5)) : num8);
					workData2.pageVectorNOW[i].Points[0].X = cncPoint3.X;
					workData2.pageVectorNOW[i].Points[0].Y = cncPoint3.Y;
					workData2.pageVectorNOW[i].Points[3].X = cncPoint4.X;
					workData2.pageVectorNOW[i].Points[3].Y = cncPoint4.Y;
					workData2.pageVectorNOW[i].Points[1].X = cncPoint5.X;
					workData2.pageVectorNOW[i].Points[1].Y = cncPoint5.Y;
					workData2.pageVectorNOW[i].Points[2].X = cncPoint6.X;
					workData2.pageVectorNOW[i].Points[2].Y = cncPoint6.Y;
					workData2.pageVectorNOW[i].Points[4].X = workData2.pageVectorNOW[i].Points[0].X;
					workData2.pageVectorNOW[i].Points[4].Y = workData2.pageVectorNOW[i].Points[0].Y;
					if (i == 0)
					{
						mLog.WriteLog("x1=" + workData2.pageVectorNOW[i].Points[0].X, "  y1= " + workData2.pageVectorNOW[i].Points[0].Y);
					}
				}
			}
		}
		else
		{
			dbHeightLow = mWorkD.cal.let.dbHeightShell - mWorkD.cal.con.dbHeightLow;
			num5 = (int)((mWorkD.cal.let.dbHeightShell - mWorkD.cal.con.dbHeight - mWorkD.cal.con.dbHeightLow) / h);
			if (num < dbHeightLow && num4 > 0.001)
			{
				for (int i = 0; i < workData2.pageVectorNOW.Count; i++)
				{
					cncPoint cncPoint3 = new cncPoint();
					cncPoint cncPoint4 = new cncPoint();
					cncPoint cncPoint5 = new cncPoint();
					cncPoint cncPoint6 = new cncPoint();
					cncPoint cncPoint7 = new cncPoint();
					cncPoint cncPoint8 = new cncPoint();
					cncPoint3.X = workData2.pageVectorNOW[i].Points[0].X;
					cncPoint3.Y = workData2.pageVectorNOW[i].Points[0].Y;
					cncPoint4.X = workData2.pageVectorNOW[i].Points[3].X;
					cncPoint4.Y = workData2.pageVectorNOW[i].Points[3].Y;
					cncPoint5.X = workData2.pageVectorNOW[i].Points[1].X;
					cncPoint5.Y = workData2.pageVectorNOW[i].Points[1].Y;
					cncPoint6.X = workData2.pageVectorNOW[i].Points[2].X;
					cncPoint6.Y = workData2.pageVectorNOW[i].Points[2].Y;
					cncPoint7.X = (cncPoint3.X + cncPoint4.X) / 2.0;
					cncPoint7.Y = (cncPoint3.Y + cncPoint4.Y) / 2.0;
					cncPoint8.X = (cncPoint5.X + cncPoint6.X) / 2.0;
					cncPoint8.Y = (cncPoint5.Y + cncPoint6.Y) / 2.0;
					double num6 = cncPoint4.X - cncPoint3.X;
					double num7 = cncPoint4.Y - cncPoint3.Y;
					double num8 = Math.Sqrt(num6 * num6 + num7 * num7) / 2.0 / num4;
					double num9 = num6 / 2.0 / num8;
					double num10 = num7 / 2.0 / num8;
					cncPoint3.X = cncPoint7.X - num9 * (((double)(n - num5) < num8) ? ((double)(n - num5)) : num8);
					cncPoint3.Y = cncPoint7.Y - num10 * (((double)(n - num5) < num8) ? ((double)(n - num5)) : num8);
					cncPoint4.X = cncPoint7.X + num9 * (((double)(n - num5) < num8) ? ((double)(n - num5)) : num8);
					cncPoint4.Y = cncPoint7.Y + num10 * (((double)(n - num5) < num8) ? ((double)(n - num5)) : num8);
					if (n == num5)
					{
						cncPoint3.X = cncPoint7.X - num9 * 0.5;
						cncPoint3.Y = cncPoint7.Y - num10 * 0.5;
						cncPoint4.X = cncPoint7.X + num9 * 0.5;
						cncPoint4.Y = cncPoint7.Y + num10 * 0.5;
					}
					num6 = cncPoint6.X - cncPoint5.X;
					num7 = cncPoint6.Y - cncPoint5.Y;
					num8 = Math.Sqrt(num6 * num6 + num7 * num7) / 2.0 / num4;
					num9 = num6 / 2.0 / num8;
					num10 = num7 / 2.0 / num8;
					cncPoint5.X = cncPoint8.X - num9 * (((double)(n - num5) < num8) ? ((double)(n - num5)) : num8);
					cncPoint5.Y = cncPoint8.Y - num10 * (((double)(n - num5) < num8) ? ((double)(n - num5)) : num8);
					cncPoint6.X = cncPoint8.X + num9 * (((double)(n - num5) < num8) ? ((double)(n - num5)) : num8);
					cncPoint6.Y = cncPoint8.Y + num10 * (((double)(n - num5) < num8) ? ((double)(n - num5)) : num8);
					if (n == num5)
					{
						cncPoint5.X = cncPoint8.X - num9 * 0.5;
						cncPoint5.Y = cncPoint8.Y - num10 * 0.5;
						cncPoint6.X = cncPoint8.X + num9 * 0.5;
						cncPoint6.Y = cncPoint8.Y + num10 * 0.5;
					}
					workData2.pageVectorNOW[i].Points[0].X = cncPoint3.X;
					workData2.pageVectorNOW[i].Points[0].Y = cncPoint3.Y;
					workData2.pageVectorNOW[i].Points[3].X = cncPoint4.X;
					workData2.pageVectorNOW[i].Points[3].Y = cncPoint4.Y;
					workData2.pageVectorNOW[i].Points[1].X = cncPoint5.X;
					workData2.pageVectorNOW[i].Points[1].Y = cncPoint5.Y;
					workData2.pageVectorNOW[i].Points[2].X = cncPoint6.X;
					workData2.pageVectorNOW[i].Points[2].Y = cncPoint6.Y;
					workData2.pageVectorNOW[i].Points[4].X = workData2.pageVectorNOW[i].Points[0].X;
					workData2.pageVectorNOW[i].Points[4].Y = workData2.pageVectorNOW[i].Points[0].Y;
					if (i == 0)
					{
						mLog.WriteLog("x1=" + workData2.pageVectorNOW[i].Points[0].X, "  y1= " + workData2.pageVectorNOW[i].Points[0].Y);
					}
				}
			}
		}
		int num11 = 0;
		int num12 = 0;
		subjects = new List<List<IntPoint>>();
		clips = new List<List<IntPoint>>();
		subjects.Clear();
		clips.Clear();
		num11 = wd_new.pageVectorNOW.Count;
		for (int k = 0; k < num11; k++)
		{
			num12 = wd_new.pageVectorNOW[k].Points.Count - 1;
			if (num12 <= 0)
			{
				return false;
			}
			List<IntPoint> list = new List<IntPoint>(num12);
			List<IntPoint> list2 = new List<IntPoint>(num12);
			for (int l = 0; l < num12; l++)
			{
				cncPoint cncPoint9 = wd_new.pageVectorNOW[k].Points[l];
				IntPoint item = new IntPoint
				{
					X = (long)(cncPoint9.X * (double)scale),
					Y = (long)(cncPoint9.Y * (double)scale)
				};
				list.Add(item);
				list2.Add(item);
			}
			subjects.Add(list);
			clips.Add(list2);
		}
		num11 = workData2.pageVectorNOW.Count;
		for (int k = 0; k < num11; k++)
		{
			num12 = workData2.pageVectorNOW[k].Points.Count - 1;
			if (num12 <= 0)
			{
				return false;
			}
			List<IntPoint> list = new List<IntPoint>(num12);
			List<IntPoint> list2 = new List<IntPoint>(num12);
			for (int l = 0; l < num12; l++)
			{
				cncPoint cncPoint9 = workData2.pageVectorNOW[k].Points[l];
				IntPoint item = new IntPoint
				{
					X = (long)(cncPoint9.X * (double)scale),
					Y = (long)(cncPoint9.Y * (double)scale)
				};
				list.Add(item);
				list2.Add(item);
			}
			subjects.Add(list);
			clips.Add(list2);
		}
		if (subjects.Count > 0)
		{
			List<List<IntPoint>> list3 = new List<List<IntPoint>>();
			Clipper clipper = new Clipper();
			clipper.AddPaths(subjects, PolyType.ptSubject, closed: true);
			clipper.AddPaths(clips, PolyType.ptClip, closed: true);
			if (solution == null)
			{
				solution = new List<List<IntPoint>>();
			}
			solution.Clear();
			if (clipper.Execute(GetClipType(), solution, GetPolyFillType(), GetPolyFillType()))
			{
				list3 = new List<List<IntPoint>>(solution);
				foreach (List<IntPoint> item2 in list3)
				{
					GroupPoint groupPoint = new GroupPoint();
					PolygonToPointFArray1(item2, scale, groupPoint);
					num12 = Enumerable.Count(item2);
					if (num12 > 2)
					{
						workData.pageVectorNOW.Add(groupPoint);
					}
				}
			}
		}
		dasanWorkPoint(workData, wd_new);
		deleteSamePoint(wd_new);
		findStartPos_2(sw, mWorkD, wd_new);
		return true;
	}

	private bool connectWordProcess_rhombus(StreamWriter sw, WorkData wd, WorkData rect, WorkData wd_new, int n, double h)
	{
		WorkData workData = new WorkData();
		workData.pageVectorNOW = new List<GroupPoint>();
		WorkData workData2 = new WorkData();
		workData2.pageVectorNOW = new List<GroupPoint>();
		for (int i = 0; i < rect.pageVectorNOW.Count; i++)
		{
			GroupPoint groupPoint = new GroupPoint();
			for (int j = 0; j < rect.pageVectorNOW[i].Points.Count; j++)
			{
				cncPoint cncPoint2 = new cncPoint();
				cncPoint2.X = rect.pageVectorNOW[i].Points[j].X;
				cncPoint2.Y = rect.pageVectorNOW[i].Points[j].Y;
				groupPoint.Points.Add(cncPoint2);
			}
			workData2.pageVectorNOW.Add(groupPoint);
		}
		double dbWidth = mWorkD.cal.con.dbWidth;
		double num = mWorkD.cal.con.dbHeight / 2.0;
		double dbHeightLow = mWorkD.cal.con.dbHeightLow;
		double num2 = dbHeightLow + num;
		double num3 = num2 + num;
		double num4 = h * (double)n;
		if (num4 < dbHeightLow || num4 > num3)
		{
			return false;
		}
		double num5 = Math.Abs(num / h) + 1.0;
		double num6 = dbWidth / 2.0 / num5;
		int num7 = (int)(dbHeightLow / h);
		int num8 = (int)(num2 / h);
		if (num4 < num2 && num6 > 0.001)
		{
			for (int i = 0; i < workData2.pageVectorNOW.Count; i++)
			{
				cncPoint cncPoint3 = new cncPoint();
				cncPoint cncPoint4 = new cncPoint();
				cncPoint cncPoint5 = new cncPoint();
				cncPoint cncPoint6 = new cncPoint();
				cncPoint cncPoint7 = new cncPoint();
				cncPoint cncPoint8 = new cncPoint();
				cncPoint3.X = workData2.pageVectorNOW[i].Points[0].X;
				cncPoint3.Y = workData2.pageVectorNOW[i].Points[0].Y;
				cncPoint4.X = workData2.pageVectorNOW[i].Points[3].X;
				cncPoint4.Y = workData2.pageVectorNOW[i].Points[3].Y;
				cncPoint5.X = workData2.pageVectorNOW[i].Points[1].X;
				cncPoint5.Y = workData2.pageVectorNOW[i].Points[1].Y;
				cncPoint6.X = workData2.pageVectorNOW[i].Points[2].X;
				cncPoint6.Y = workData2.pageVectorNOW[i].Points[2].Y;
				cncPoint7.X = (cncPoint3.X + cncPoint4.X) / 2.0;
				cncPoint7.Y = (cncPoint3.Y + cncPoint4.Y) / 2.0;
				cncPoint8.X = (cncPoint5.X + cncPoint6.X) / 2.0;
				cncPoint8.Y = (cncPoint5.Y + cncPoint6.Y) / 2.0;
				double num9 = cncPoint4.X - cncPoint3.X;
				double num10 = cncPoint4.Y - cncPoint3.Y;
				double num11 = Math.Sqrt(num9 * num9 + num10 * num10) / 2.0 / num6;
				double num12 = num9 / 2.0 / num11;
				double num13 = num10 / 2.0 / num11;
				cncPoint3.X = cncPoint7.X - num12 * (((double)(n - num7) < num11) ? ((double)(n - num7)) : num11);
				cncPoint3.Y = cncPoint7.Y - num13 * (((double)(n - num7) < num11) ? ((double)(n - num7)) : num11);
				cncPoint4.X = cncPoint7.X + num12 * (((double)(n - num7) < num11) ? ((double)(n - num7)) : num11);
				cncPoint4.Y = cncPoint7.Y + num13 * (((double)(n - num7) < num11) ? ((double)(n - num7)) : num11);
				if (n == num7)
				{
					cncPoint3.X = cncPoint7.X - num12 * 0.5;
					cncPoint3.Y = cncPoint7.Y - num13 * 0.5;
					cncPoint4.X = cncPoint7.X + num12 * 0.5;
					cncPoint4.Y = cncPoint7.Y + num13 * 0.5;
				}
				num9 = cncPoint6.X - cncPoint5.X;
				num10 = cncPoint6.Y - cncPoint5.Y;
				num11 = Math.Sqrt(num9 * num9 + num10 * num10) / 2.0 / num6;
				num12 = num9 / 2.0 / num11;
				num13 = num10 / 2.0 / num11;
				cncPoint5.X = cncPoint8.X - num12 * (((double)(n - num7) < num11) ? ((double)(n - num7)) : num11);
				cncPoint5.Y = cncPoint8.Y - num13 * (((double)(n - num7) < num11) ? ((double)(n - num7)) : num11);
				cncPoint6.X = cncPoint8.X + num12 * (((double)(n - num7) < num11) ? ((double)(n - num7)) : num11);
				cncPoint6.Y = cncPoint8.Y + num13 * (((double)(n - num7) < num11) ? ((double)(n - num7)) : num11);
				if (n == num7)
				{
					cncPoint5.X = cncPoint8.X - num12 * 0.5;
					cncPoint5.Y = cncPoint8.Y - num13 * 0.5;
					cncPoint6.X = cncPoint8.X + num12 * 0.5;
					cncPoint6.Y = cncPoint8.Y + num13 * 0.5;
				}
				workData2.pageVectorNOW[i].Points[0].X = cncPoint3.X;
				workData2.pageVectorNOW[i].Points[0].Y = cncPoint3.Y;
				workData2.pageVectorNOW[i].Points[3].X = cncPoint4.X;
				workData2.pageVectorNOW[i].Points[3].Y = cncPoint4.Y;
				workData2.pageVectorNOW[i].Points[1].X = cncPoint5.X;
				workData2.pageVectorNOW[i].Points[1].Y = cncPoint5.Y;
				workData2.pageVectorNOW[i].Points[2].X = cncPoint6.X;
				workData2.pageVectorNOW[i].Points[2].Y = cncPoint6.Y;
				workData2.pageVectorNOW[i].Points[4].X = workData2.pageVectorNOW[i].Points[0].X;
				workData2.pageVectorNOW[i].Points[4].Y = workData2.pageVectorNOW[i].Points[0].Y;
			}
		}
		else if (num4 > num2 && num4 <= num3 && num6 > 0.001)
		{
			for (int i = 0; i < workData2.pageVectorNOW.Count; i++)
			{
				cncPoint cncPoint3 = new cncPoint();
				cncPoint cncPoint4 = new cncPoint();
				cncPoint cncPoint5 = new cncPoint();
				cncPoint cncPoint6 = new cncPoint();
				cncPoint3.X = workData2.pageVectorNOW[i].Points[0].X;
				cncPoint3.Y = workData2.pageVectorNOW[i].Points[0].Y;
				cncPoint4.X = workData2.pageVectorNOW[i].Points[3].X;
				cncPoint4.Y = workData2.pageVectorNOW[i].Points[3].Y;
				cncPoint5.X = workData2.pageVectorNOW[i].Points[1].X;
				cncPoint5.Y = workData2.pageVectorNOW[i].Points[1].Y;
				cncPoint6.X = workData2.pageVectorNOW[i].Points[2].X;
				cncPoint6.Y = workData2.pageVectorNOW[i].Points[2].Y;
				double num9 = cncPoint4.X - cncPoint3.X;
				double num10 = cncPoint4.Y - cncPoint3.Y;
				double num11 = Math.Sqrt(num9 * num9 + num10 * num10) / 2.0 / num6;
				double num12 = num9 / 2.0 / num11;
				double num13 = num10 / 2.0 / num11;
				cncPoint3.X += num12 * (((double)(n - num8) < num11) ? ((double)(n - num8)) : num11);
				cncPoint3.Y += num13 * (((double)(n - num8) < num11) ? ((double)(n - num8)) : num11);
				cncPoint4.X -= num12 * (((double)(n - num8) < num11) ? ((double)(n - num8)) : num11);
				cncPoint4.Y -= num13 * (((double)(n - num8) < num11) ? ((double)(n - num8)) : num11);
				num9 = cncPoint6.X - cncPoint5.X;
				num10 = cncPoint6.Y - cncPoint5.Y;
				num11 = Math.Sqrt(num9 * num9 + num10 * num10) / 2.0 / num6;
				num12 = num9 / 2.0 / num11;
				num13 = num10 / 2.0 / num11;
				cncPoint5.X += num12 * (((double)(n - num8) < num11) ? ((double)(n - num8)) : num11);
				cncPoint5.Y += num13 * (((double)(n - num8) < num11) ? ((double)(n - num8)) : num11);
				cncPoint6.X -= num12 * (((double)(n - num8) < num11) ? ((double)(n - num8)) : num11);
				cncPoint6.Y -= num13 * (((double)(n - num8) < num11) ? ((double)(n - num8)) : num11);
				workData2.pageVectorNOW[i].Points[0].X = cncPoint3.X;
				workData2.pageVectorNOW[i].Points[0].Y = cncPoint3.Y;
				workData2.pageVectorNOW[i].Points[3].X = cncPoint4.X;
				workData2.pageVectorNOW[i].Points[3].Y = cncPoint4.Y;
				workData2.pageVectorNOW[i].Points[1].X = cncPoint5.X;
				workData2.pageVectorNOW[i].Points[1].Y = cncPoint5.Y;
				workData2.pageVectorNOW[i].Points[2].X = cncPoint6.X;
				workData2.pageVectorNOW[i].Points[2].Y = cncPoint6.Y;
				workData2.pageVectorNOW[i].Points[4].X = workData2.pageVectorNOW[i].Points[0].X;
				workData2.pageVectorNOW[i].Points[4].Y = workData2.pageVectorNOW[i].Points[0].Y;
			}
		}
		int num14 = 0;
		int num15 = 0;
		subjects = new List<List<IntPoint>>();
		clips = new List<List<IntPoint>>();
		subjects.Clear();
		clips.Clear();
		num14 = wd_new.pageVectorNOW.Count;
		for (int k = 0; k < num14; k++)
		{
			num15 = wd_new.pageVectorNOW[k].Points.Count - 1;
			if (num15 <= 0)
			{
				return false;
			}
			List<IntPoint> list = new List<IntPoint>(num15);
			List<IntPoint> list2 = new List<IntPoint>(num15);
			for (int l = 0; l < num15; l++)
			{
				cncPoint cncPoint9 = wd_new.pageVectorNOW[k].Points[l];
				IntPoint item = new IntPoint
				{
					X = (long)(cncPoint9.X * (double)scale),
					Y = (long)(cncPoint9.Y * (double)scale)
				};
				list.Add(item);
				list2.Add(item);
			}
			subjects.Add(list);
			clips.Add(list2);
		}
		num14 = workData2.pageVectorNOW.Count;
		for (int k = 0; k < num14; k++)
		{
			num15 = workData2.pageVectorNOW[k].Points.Count - 1;
			if (num15 <= 0)
			{
				return false;
			}
			List<IntPoint> list = new List<IntPoint>(num15);
			List<IntPoint> list2 = new List<IntPoint>(num15);
			for (int l = 0; l < num15; l++)
			{
				cncPoint cncPoint9 = workData2.pageVectorNOW[k].Points[l];
				IntPoint item = new IntPoint
				{
					X = (long)(cncPoint9.X * (double)scale),
					Y = (long)(cncPoint9.Y * (double)scale)
				};
				list.Add(item);
				list2.Add(item);
			}
			subjects.Add(list);
			clips.Add(list2);
		}
		if (subjects.Count > 0)
		{
			List<List<IntPoint>> list3 = new List<List<IntPoint>>();
			Clipper clipper = new Clipper();
			clipper.AddPaths(subjects, PolyType.ptSubject, closed: true);
			clipper.AddPaths(clips, PolyType.ptClip, closed: true);
			if (solution == null)
			{
				solution = new List<List<IntPoint>>();
			}
			solution.Clear();
			if (clipper.Execute(GetClipType(), solution, GetPolyFillType(), GetPolyFillType()))
			{
				list3 = new List<List<IntPoint>>(solution);
				foreach (List<IntPoint> item2 in list3)
				{
					GroupPoint groupPoint = new GroupPoint();
					PolygonToPointFArray1(item2, scale, groupPoint);
					num15 = Enumerable.Count(item2);
					if (num15 > 2)
					{
						workData.pageVectorNOW.Add(groupPoint);
					}
				}
			}
		}
		dasanWorkPoint(workData, wd_new);
		deleteSamePoint(wd_new);
		findStartPos_2(sw, mWorkD, wd_new);
		return true;
	}

	private void fillLineSeparateExtruder(StreamWriter sw, WorkData wd, int n, int fill_type = 0, bool start = true, bool cur_extruder = false)
	{
		if (0 == fill_type)
		{
			if (mWorkD.cal.bot.iExtruder < 1 || mWorkD.cal.bot.iExtruder > 3)
			{
				return;
			}
		}
		else if (1 == fill_type)
		{
			if (mWorkD.cal.bot.iExtruder2 < 1 || mWorkD.cal.bot.iExtruder2 > 3)
			{
				return;
			}
		}
		else if (mWorkD.cal.pan.iExtruder < 1 || mWorkD.cal.pan.iExtruder > 3)
		{
			return;
		}
		if (start)
		{
			mWorkD.cur.iExtruderPre = mWorkD.cur.iGlueNo + 1;
			int iGlueNo = mWorkD.cal.bot.iExtruder;
			if (1 == fill_type)
			{
				iGlueNo = mWorkD.cal.bot.iExtruder2;
			}
			else if (2 == fill_type)
			{
				iGlueNo = mWorkD.cal.pan.iExtruder;
			}
			if (cur_extruder)
			{
				iGlueNo = mWorkD.cur.iExtruderPre;
			}
			extruderProcess(sw, iGlueNo, n, mWorkD.cal.let.dbHeightLayer, wd.pageVectorNOW[0].Points[0].X, wd.pageVectorNOW[0].Points[0].Y, 2);
		}
		else
		{
			extruderProcess(sw, mWorkD.cur.iExtruderPre, n, mWorkD.cal.let.dbHeightLayer, wd.pageVectorNOW[0].Points[0].X, wd.pageVectorNOW[0].Points[0].Y, 3);
		}
	}

	private double getLineDistance(cncPoint a, cncPoint b, cncPoint p)
	{
		cncPoint cncPoint2 = new cncPoint(b.X - a.X, b.Y - a.Y);
		cncPoint cncPoint3 = new cncPoint(p.X - a.X, p.Y - a.Y);
		double num = Math.Sqrt(cncPoint2.X * cncPoint2.X + cncPoint2.Y * cncPoint2.Y);
		double result = 0.0;
		if (num < 0.001)
		{
			return result;
		}
		return (cncPoint2.X * cncPoint3.X + cncPoint2.Y * cncPoint3.Y) / num;
	}

	private bool fillLineProcess(StreamWriter sw, WorkData wd_old, int n, WorkData wd_org, WorkData wd_cur, int flower_n = 0)
	{
		if (!mWorkD.cal.bot.bUsed)
		{
			return false;
		}
		if (mWorkD.cal.bot.dbHeight < 0.01)
		{
			return false;
		}
		if (n < flower_n)
		{
			return false;
		}
		int num = (int)((mWorkD.cal.bot.dbHeight + 0.01) / mWorkD.cal.let.dbHeightLayer);
		num += flower_n;
		if (num < n)
		{
			return false;
		}
		if (wd_old.pageVectorNOW == null)
		{
			return false;
		}
		if (wd_old.pageVectorNOW.Count < 1)
		{
			return false;
		}
		if (wd_org.pageVectorNOW.Count < 1)
		{
			return false;
		}
		if (wd_old.pageVectorNOW[0].nDYIndex != wd_org.pageVectorNOW[0].nDYIndex)
		{
			return false;
		}
		fillLineSeparateExtruder(sw, wd_org, n);
		WorkData workData = new WorkData();
		workData.pageVectorNOW = new List<GroupPoint>();
		WorkData workData2 = new WorkData();
		workData2.pageVectorNOW = new List<GroupPoint>();
		WorkData workData3 = new WorkData();
		workData3.pageVectorNOW = new List<GroupPoint>();
		for (int i = 0; i < wd_old.pageVectorNOW.Count; i++)
		{
			GroupPoint groupPoint = new GroupPoint();
			groupPoint.Selected = wd_old.pageVectorNOW[i].Selected;
			groupPoint.IndividualPoints = wd_old.pageVectorNOW[i].IndividualPoints;
			groupPoint.nDYIndex = wd_old.pageVectorNOW[i].nDYIndex;
			groupPoint.nTCFlag = wd_old.pageVectorNOW[i].nTCFlag;
			for (int j = 0; j < wd_old.pageVectorNOW[i].Points.Count; j++)
			{
				cncPoint cncPoint2 = new cncPoint();
				cncPoint2.X = wd_old.pageVectorNOW[i].Points[j].X;
				cncPoint2.Y = wd_old.pageVectorNOW[i].Points[j].Y;
				cncPoint2.Gvalue = wd_old.pageVectorNOW[i].Points[j].Gvalue;
				cncPoint2.Svalue = wd_old.pageVectorNOW[i].Points[j].Svalue;
				cncPoint2.Fvalue = wd_old.pageVectorNOW[i].Points[j].Fvalue;
				cncPoint2.Pvalue = wd_old.pageVectorNOW[i].Points[j].Pvalue;
				cncPoint2.Bright = wd_old.pageVectorNOW[i].Points[j].Bright;
				cncPoint2.Selected = wd_old.pageVectorNOW[i].Points[j].Selected;
				cncPoint2.nDYIndex = wd_old.pageVectorNOW[i].Points[j].nDYIndex;
				cncPoint2.nTCIndex = 0;
				groupPoint.Points.Add(cncPoint2);
			}
			workData.pageVectorNOW.Add(groupPoint);
		}
		for (int k = 0; k < workData.pageVectorNOW.Count; k++)
		{
			int count = workData.pageVectorNOW[k].Points.Count;
			if (count < 2)
			{
				MessageBox.Show("填充的直线段少于3个点");
				return false;
			}
			for (int num2 = count; num2 > 2; num2--)
			{
				workData.pageVectorNOW[k].Points.RemoveAt(count - 1);
			}
		}
		bool flag = false;
		for (int k = 0; k < workData.pageVectorNOW.Count; k++)
		{
			for (int num2 = 0; num2 < workData.pageVectorNOW.Count; num2++)
			{
				int count2 = workData.pageVectorNOW[k].Points.Count;
				int count3 = workData.pageVectorNOW[num2].Points.Count;
				if (k == num2 || count2 <= 0 || count3 <= 0)
				{
					continue;
				}
				double num3 = workData.pageVectorNOW[k].Points[0].X;
				double num4 = workData.pageVectorNOW[k].Points[0].Y;
				double num5 = workData.pageVectorNOW[k].Points[1].X;
				double num6 = workData.pageVectorNOW[k].Points[1].Y;
				double num7 = workData.pageVectorNOW[num2].Points[0].X;
				double num8 = workData.pageVectorNOW[num2].Points[0].Y;
				double num9 = workData.pageVectorNOW[num2].Points[1].X;
				double num10 = workData.pageVectorNOW[num2].Points[1].Y;
				double num11 = Math.Abs(num7 - num3);
				double num12 = Math.Abs(num8 - num4);
				double num13 = Math.Abs(num9 - num5);
				double num14 = Math.Abs(num10 - num6);
				if (num11 < 0.0001 && num12 < 0.0001 && num13 < 0.0001 && num14 < 0.0001)
				{
					workData.pageVectorNOW[num2].Points.Clear();
					flag = true;
					continue;
				}
				num11 = Math.Abs(num9 - num3);
				num12 = Math.Abs(num10 - num4);
				num13 = Math.Abs(num7 - num5);
				num14 = Math.Abs(num8 - num6);
				if (num11 < 0.0001 && num12 < 0.0001 && num13 < 0.0001 && num14 < 0.0001)
				{
					workData.pageVectorNOW[num2].Points.Clear();
					flag = true;
				}
			}
		}
		if (flag)
		{
			for (int i = 0; i < workData.pageVectorNOW.Count; i++)
			{
				GroupPoint groupPoint = new GroupPoint();
				groupPoint.Selected = workData.pageVectorNOW[i].Selected;
				groupPoint.IndividualPoints = workData.pageVectorNOW[i].IndividualPoints;
				groupPoint.nDYIndex = workData.pageVectorNOW[i].nDYIndex;
				groupPoint.nTCFlag = workData.pageVectorNOW[i].nTCFlag;
				if (workData.pageVectorNOW[i].Points.Count > 0)
				{
					for (int j = 0; j < workData.pageVectorNOW[i].Points.Count; j++)
					{
						cncPoint cncPoint2 = new cncPoint();
						cncPoint2.X = workData.pageVectorNOW[i].Points[j].X;
						cncPoint2.Y = workData.pageVectorNOW[i].Points[j].Y;
						cncPoint2.Gvalue = workData.pageVectorNOW[i].Points[j].Gvalue;
						cncPoint2.Svalue = workData.pageVectorNOW[i].Points[j].Svalue;
						cncPoint2.Fvalue = workData.pageVectorNOW[i].Points[j].Fvalue;
						cncPoint2.Pvalue = workData.pageVectorNOW[i].Points[j].Pvalue;
						cncPoint2.Bright = workData.pageVectorNOW[i].Points[j].Bright;
						cncPoint2.Selected = workData.pageVectorNOW[i].Points[j].Selected;
						cncPoint2.nDYIndex = workData.pageVectorNOW[i].Points[j].nDYIndex;
						cncPoint2.nTCIndex = 0;
						groupPoint.Points.Add(cncPoint2);
					}
					workData3.pageVectorNOW.Add(groupPoint);
				}
			}
			workData.pageVectorNOW.Clear();
			for (int i = 0; i < workData3.pageVectorNOW.Count; i++)
			{
				GroupPoint groupPoint = new GroupPoint();
				groupPoint.Selected = workData3.pageVectorNOW[i].Selected;
				groupPoint.IndividualPoints = workData3.pageVectorNOW[i].IndividualPoints;
				groupPoint.nDYIndex = workData3.pageVectorNOW[i].nDYIndex;
				groupPoint.nTCFlag = workData3.pageVectorNOW[i].nTCFlag;
				for (int j = 0; j < workData3.pageVectorNOW[i].Points.Count; j++)
				{
					cncPoint cncPoint2 = new cncPoint();
					cncPoint2.X = workData3.pageVectorNOW[i].Points[j].X;
					cncPoint2.Y = workData3.pageVectorNOW[i].Points[j].Y;
					cncPoint2.Gvalue = workData3.pageVectorNOW[i].Points[j].Gvalue;
					cncPoint2.Svalue = workData3.pageVectorNOW[i].Points[j].Svalue;
					cncPoint2.Fvalue = workData3.pageVectorNOW[i].Points[j].Fvalue;
					cncPoint2.Pvalue = workData3.pageVectorNOW[i].Points[j].Pvalue;
					cncPoint2.Bright = workData3.pageVectorNOW[i].Points[j].Bright;
					cncPoint2.Selected = workData3.pageVectorNOW[i].Points[j].Selected;
					cncPoint2.nDYIndex = workData3.pageVectorNOW[i].Points[j].nDYIndex;
					cncPoint2.nTCIndex = 0;
					groupPoint.Points.Add(cncPoint2);
				}
				workData.pageVectorNOW.Add(groupPoint);
			}
		}
		GroupPoint groupPoint2 = new GroupPoint();
		int index = 0;
		int index2 = 0;
		int index3 = 1;
		cncPoint cncPoint3 = new cncPoint();
		cncPoint cncPoint4 = new cncPoint();
		cncPoint3.X = workData.pageVectorNOW[index].Points[0].X;
		cncPoint3.Y = workData.pageVectorNOW[index].Points[0].Y;
		cncPoint4.X = workData.pageVectorNOW[index].Points[1].X;
		cncPoint4.Y = workData.pageVectorNOW[index].Points[1].Y;
		groupPoint2.Points.Add(cncPoint3);
		groupPoint2.Points.Add(cncPoint4);
		cncPoint3.nTCIndex = 1;
		workData.pageVectorNOW[index].nTCFlag = 0;
		for (int i = 0; i < workData.pageVectorNOW.Count; i++)
		{
			double num15 = 999999.0;
			double num11 = 0.0;
			double num12 = 0.0;
			double num3 = workData.pageVectorNOW[index].Points[index3].X;
			double num4 = workData.pageVectorNOW[index].Points[index3].Y;
			for (int j = 0; j < workData.pageVectorNOW.Count; j++)
			{
				if (workData.pageVectorNOW[j].nTCFlag != 1 || i == j)
				{
					continue;
				}
				double num5 = workData.pageVectorNOW[j].Points[0].X;
				double num6 = workData.pageVectorNOW[j].Points[0].Y;
				double num7 = workData.pageVectorNOW[j].Points[1].X;
				double num8 = workData.pageVectorNOW[j].Points[1].Y;
				num11 = Math.Sqrt((num5 - num3) * (num5 - num3) + (num6 - num4) * (num6 - num4));
				num12 = Math.Sqrt((num7 - num3) * (num7 - num3) + (num8 - num4) * (num8 - num4));
				if (num15 > num11 || num15 > num12)
				{
					if (num11 < num12)
					{
						num15 = num11;
						index2 = 0;
						index3 = 1;
					}
					else
					{
						num15 = num12;
						index2 = 1;
						index3 = 0;
					}
					index = j;
				}
			}
			if (num15 < 99999.0)
			{
				cncPoint cncPoint5 = new cncPoint();
				cncPoint cncPoint6 = new cncPoint();
				cncPoint5.X = workData.pageVectorNOW[index].Points[index2].X;
				cncPoint5.Y = workData.pageVectorNOW[index].Points[index2].Y;
				cncPoint6.X = workData.pageVectorNOW[index].Points[index3].X;
				cncPoint6.Y = workData.pageVectorNOW[index].Points[index3].Y;
				groupPoint2.Points.Add(cncPoint5);
				groupPoint2.Points.Add(cncPoint6);
				cncPoint5.nTCIndex = 1;
				workData.pageVectorNOW[index].nTCFlag = 0;
			}
		}
		workData.pageVectorNOW.Clear();
		workData.pageVectorNOW.Add(groupPoint2);
		for (int i = 0; i < workData.pageVectorNOW.Count; i++)
		{
			for (int j = 3; j < workData.pageVectorNOW[i].Points.Count; j++)
			{
				if (workData.pageVectorNOW[i].Points[j].nTCIndex != 1)
				{
					continue;
				}
				cncPoint cncPoint7 = new cncPoint();
				cncPoint cncPoint8 = new cncPoint();
				cncPoint cncPoint9 = new cncPoint();
				cncPoint cncPoint10 = new cncPoint();
				cncPoint cncPoint11 = new cncPoint();
				double num5 = workData.pageVectorNOW[i].Points[j - 1].X;
				double num6 = workData.pageVectorNOW[i].Points[j - 1].Y;
				double num7 = workData.pageVectorNOW[i].Points[j].X;
				double num8 = workData.pageVectorNOW[i].Points[j].Y;
				cncPoint p = new cncPoint(num5, num6);
				cncPoint p2 = new cncPoint(num7, num8);
				double num11 = Math.Sqrt((num5 - num7) * (num5 - num7) + (num6 - num8) * (num6 - num8));
				double num16 = (num7 - num5) / 6.0;
				double num17 = (num8 - num6) / 6.0;
				cncPoint8.X = num5 + num16 * 1.0;
				cncPoint8.Y = num6 + num17 * 1.0;
				cncPoint9.X = num5 + num16 * 2.0;
				cncPoint9.Y = num6 + num17 * 2.0;
				cncPoint10.X = num5 + num16 * 4.0;
				cncPoint10.Y = num6 + num17 * 4.0;
				cncPoint11.X = num5 + num16 * 5.0;
				cncPoint11.Y = num6 + num17 * 5.0;
				cncPoint7.X = (num5 + num7) / 2.0;
				cncPoint7.Y = (num6 + num8) / 2.0;
				bool[] array = new bool[6];
				for (int k = 0; k < 6; k++)
				{
					array[k] = false;
				}
				int num18 = -1;
				for (int k = 0; k < mWorkDG.pageVectorNOW.Count; k++)
				{
					array[0] = IsPointInsideShape(p, mWorkDG.pageVectorNOW[k]);
					array[1] = IsPointInsideShape(p2, mWorkDG.pageVectorNOW[k]);
					if (!mWorkDG.pageVectorNOW[k].IndividualPoints && !mWorkDG.pageVectorNOW[k].Selected && array[0] && array[1])
					{
						num18 = k;
						break;
					}
				}
				for (int k = 0; k < 6; k++)
				{
					array[k] = true;
				}
				if (num18 < 0)
				{
					array[5] = false;
				}
				else
				{
					for (int k = 0; k < mWorkDG.pageVectorNOW.Count; k++)
					{
						array[0] = IsPointInsideShape(cncPoint7, mWorkDG.pageVectorNOW[k]);
						array[1] = IsPointInsideShape(cncPoint8, mWorkDG.pageVectorNOW[k]);
						array[2] = IsPointInsideShape(cncPoint9, mWorkDG.pageVectorNOW[k]);
						array[3] = IsPointInsideShape(cncPoint10, mWorkDG.pageVectorNOW[k]);
						array[4] = IsPointInsideShape(cncPoint11, mWorkDG.pageVectorNOW[k]);
						if (k != num18)
						{
							if (array[0] || array[1] || array[2] || array[3] || array[4])
							{
								array[5] = false;
								break;
							}
						}
						else if (!array[0] || !array[1] || !array[2] || !array[3] || !array[4])
						{
							array[5] = false;
							break;
						}
					}
					if (array[5] && mWorkTC3.pageVectorNOW.Count > 0)
					{
						for (int k = 0; k < mWorkTC3.pageVectorNOW.Count; k++)
						{
							array[0] = IsPointInsideShape(cncPoint7, mWorkTC3.pageVectorNOW[k]);
							array[1] = IsPointInsideShape(cncPoint8, mWorkTC3.pageVectorNOW[k]);
							array[2] = IsPointInsideShape(cncPoint9, mWorkTC3.pageVectorNOW[k]);
							array[3] = IsPointInsideShape(cncPoint10, mWorkTC3.pageVectorNOW[k]);
							array[4] = IsPointInsideShape(cncPoint11, mWorkTC3.pageVectorNOW[k]);
							if (array[0] || array[1] || array[2] || array[3] || array[4])
							{
								array[5] = false;
								break;
							}
						}
					}
				}
				if (!array[5])
				{
					workData.pageVectorNOW[i].Points[j].nTCIndex = 2;
				}
				else if (mWorkD.cal.bot.iType > 0)
				{
					if (mWorkD.cal.pan.bUsedFill)
					{
						mWorkD.cal.bot.dbDistance = mWorkD.cup.TCBJDis;
					}
					else if (mWorkD.cal.bot.bGridUsed)
					{
						mWorkD.cal.bot.dbDistance = mWorkD.cup.TCBJDisMB;
					}
					else if (mWorkD.cal.bot.bBottUsed)
					{
						mWorkD.cal.bot.dbDistance = mWorkD.cup.TCBJDisDB;
					}
					if (num11 > mWorkD.cal.bot.dbDistance * 2.0)
					{
						workData.pageVectorNOW[i].Points[j].nTCIndex = 2;
					}
				}
				else
				{
					workData.pageVectorNOW[i].Points[j].nTCIndex = 2;
				}
			}
			GroupPoint groupPoint3 = new GroupPoint();
			for (int j = 0; j < workData.pageVectorNOW[i].Points.Count; j++)
			{
				if (workData.pageVectorNOW[i].Points[j].nTCIndex != 2)
				{
					cncPoint cncPoint8 = new cncPoint();
					cncPoint8.X = workData.pageVectorNOW[i].Points[j].X;
					cncPoint8.Y = workData.pageVectorNOW[i].Points[j].Y;
					groupPoint3.Points.Add(cncPoint8);
					continue;
				}
				GroupPoint groupPoint4 = new GroupPoint();
				for (int l = 0; l < groupPoint3.Points.Count; l++)
				{
					cncPoint cncPoint9 = new cncPoint();
					cncPoint9.X = groupPoint3.Points[l].X;
					cncPoint9.Y = groupPoint3.Points[l].Y;
					groupPoint4.Points.Add(cncPoint9);
				}
				workData2.pageVectorNOW.Add(groupPoint4);
				groupPoint3.Points.Clear();
				cncPoint cncPoint10 = new cncPoint();
				cncPoint10.X = workData.pageVectorNOW[i].Points[j].X;
				cncPoint10.Y = workData.pageVectorNOW[i].Points[j].Y;
				groupPoint3.Points.Add(cncPoint10);
			}
			GroupPoint groupPoint5 = new GroupPoint();
			for (int l = 0; l < groupPoint3.Points.Count; l++)
			{
				cncPoint cncPoint11 = new cncPoint();
				cncPoint11.X = groupPoint3.Points[l].X;
				cncPoint11.Y = groupPoint3.Points[l].Y;
				groupPoint5.Points.Add(cncPoint11);
			}
			workData2.pageVectorNOW.Add(groupPoint5);
		}
		for (int i = 0; i < mWorkTC3.pageVectorNOW.Count; i++)
		{
			GroupPoint groupPoint3 = new GroupPoint();
			groupPoint3.Selected = mWorkTC3.pageVectorNOW[i].Selected;
			groupPoint3.IndividualPoints = mWorkTC3.pageVectorNOW[i].IndividualPoints;
			groupPoint3.nDYIndex = mWorkTC3.pageVectorNOW[i].nDYIndex;
			groupPoint3.nTCFlag = mWorkTC3.pageVectorNOW[i].nTCFlag;
			for (int j = 0; j < mWorkTC3.pageVectorNOW[i].Points.Count; j++)
			{
				cncPoint cncPoint2 = new cncPoint();
				cncPoint2.X = mWorkTC3.pageVectorNOW[i].Points[j].X;
				cncPoint2.Y = mWorkTC3.pageVectorNOW[i].Points[j].Y;
				cncPoint2.Gvalue = mWorkTC3.pageVectorNOW[i].Points[j].Gvalue;
				cncPoint2.Svalue = mWorkTC3.pageVectorNOW[i].Points[j].Svalue;
				cncPoint2.Fvalue = mWorkTC3.pageVectorNOW[i].Points[j].Fvalue;
				cncPoint2.Pvalue = mWorkTC3.pageVectorNOW[i].Points[j].Pvalue;
				cncPoint2.Bright = mWorkTC3.pageVectorNOW[i].Points[j].Bright;
				cncPoint2.Selected = mWorkTC3.pageVectorNOW[i].Points[j].Selected;
				cncPoint2.nDYIndex = mWorkTC3.pageVectorNOW[i].Points[j].nDYIndex;
				cncPoint2.nTCIndex = mWorkTC3.pageVectorNOW[i].Points[j].nTCIndex;
				groupPoint3.Points.Add(cncPoint2);
			}
			workData2.pageVectorNOW.Add(groupPoint3);
		}
		if (!mWorkD.cal.bot.bGridUsed)
		{
			double dbInWidth = mWorkD.cal.bot.dbInWidth;
			bool union = true;
			if (mWorkTC3.pageVectorNOW.Count > 0)
			{
				WorkData workData4 = new WorkData();
				workData4.pageVectorNOW = new List<GroupPoint>();
				extraPoint(sw, mWorkTC3, dbInWidth, union, workData4);
				printfAll_NOT_CCW(workData4);
				printfAll_Y_DEC(workData4, n, mWorkD.cal.let.dbHeightLayer);
				copyPoint(workData4, workData2, copy: false);
			}
			WorkData workData5 = new WorkData();
			workData5.pageVectorNOW = new List<GroupPoint>();
			extraPoint(sw, wd_cur, 0.0 - dbInWidth, union, workData5);
			printfAll_NOT_CCW(workData5);
			printfAll_Y_DEC(workData5, n, mWorkD.cal.let.dbHeightLayer);
			copyPoint(workData2, workData3);
			copyPoint(workData5, workData2);
			copyPoint(workData3, workData2, copy: false);
		}
		if (n == 0)
		{
			mWorkD.cur.iSpeedWork = mWorkD.pri.pri.iSpeedFirstLayer;
		}
		else if (mWorkD.cur.nPanFillStart1 == 1)
		{
			mWorkD.cur.iSpeedWork = mWorkD.pri.pri.iSpeedFirstLayer;
		}
		else
		{
			mWorkD.cur.iSpeedWork = mWorkD.cal.bot.iSpeed;
		}
		bool[] array2 = new bool[8];
		for (int k = 0; k < 8; k++)
		{
			array2[k] = true;
		}
		double num19 = mWorkD.cur.dbPosCur[0];
		double num20 = mWorkD.cur.dbPosCur[1];
		double num21 = 0.0;
		double num22 = 0.0;
		double num23 = 0.0;
		double num24 = 0.0;
		double num25 = 0.0;
		double num26 = 10.0;
		int count4 = workData2.pageVectorNOW.Count;
		if (count4 <= 0)
		{
			return false;
		}
		for (int k = 0; k < count4; k++)
		{
			num21 = num19;
			num22 = num20;
			num19 = workData2.pageVectorNOW[k].Points[0].X;
			num20 = workData2.pageVectorNOW[k].Points[0].Y;
			if (array2[mWorkD.cur.iGlueNo])
			{
				num25 = Math.Sqrt((num19 - num21) * (num19 - num21) + (num20 - num22) * (num20 - num22));
				num26 = 10.0;
				if (num25 > num26)
				{
					num25 = num26 / num25;
					num23 = num21 + num25 * (num19 - num21);
					num24 = num22 + num25 * (num20 - num22);
				}
				else
				{
					num23 = num21 + num26;
					num24 = num22 + num26;
				}
				mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] -= mWorkD.pri.glu.dbDisGlueBack;
				sw.WriteLine("G1 F" + mWorkD.pri.pri.iSpeedGlueBack + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
				sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + (mWorkD.cal.let.dbHeightLayer * (double)(n + 1) + mWorkD.pri.pri.dbHeightIdleSta));
				sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + (mWorkD.cal.let.dbHeightLayer * (double)(n + 1) + mWorkD.pri.pri.dbHeightIdle));
				writeGcode_G00(sw, num19, num20);
				sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " X" + num19 + " Y" + num20 + " Z" + mWorkD.cal.let.dbHeightLayer * (double)(n + 1));
				mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += mWorkD.pri.glu.dbDisGlueBack;
				sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " X" + num19 + " Y" + num20);
				sw.WriteLine("G1 F" + mWorkD.pri.pri.iSpeedGlueAhead + " X" + num19 + " Y" + num20 + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
				num25 = Math.Sqrt((num19 - num21) * (num19 - num21) + (num20 - num22) * (num20 - num22));
				double num27 = mWorkD.pri.glu.dbCompensateNear[mWorkD.cur.iGlueNo];
				int num28 = (int)(num25 / mWorkD.pri.glu.dbCompensateDis[mWorkD.cur.iGlueNo]);
				num27 += mWorkD.pri.glu.dbCompensateFar[mWorkD.cur.iGlueNo] * (double)num28;
				mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += num27;
				sw.WriteLine("G1 F" + mWorkD.pri.pri.iSpeedGlueAhead + " Z" + mWorkD.cal.let.dbHeightLayer * (double)(n + 1) + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
			}
			else
			{
				sw.WriteLine(";start printf");
				sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " X" + num19 + " Y" + num20);
				sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + (mWorkD.cal.let.dbHeightLayer * (double)(n + 1) + mWorkD.pri.pri.dbHeightIdle));
				sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " X" + num19 + " Y" + num20);
				sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + mWorkD.cal.let.dbHeightLayer * (double)(n + 1));
			}
			sw.WriteLine("G1 F" + mWorkD.cur.iSpeedWork + " X" + num19 + " Y" + num20);
			int count5 = workData2.pageVectorNOW[k].Points.Count;
			int countEarlyOff = getCountEarlyOff(workData2, k);
			for (int num2 = 1; num2 < count5; num2++)
			{
				num21 = num19;
				num22 = num20;
				num19 = workData2.pageVectorNOW[k].Points[num2].X;
				num20 = workData2.pageVectorNOW[k].Points[num2].Y;
				mWorkD.cur.dbPosCur[0] = num19;
				mWorkD.cur.dbPosCur[1] = num20;
				num25 = Math.Sqrt((num19 - num21) * (num19 - num21) + (num20 - num22) * (num20 - num22));
				if (!(Math.Abs(num25) < 0.001))
				{
					double num29 = mWorkD.cur.iSpeedWork;
					double num30 = mWorkD.pri.pri.iSpeedGlueAhead;
					double dbGlueWidth = mWorkD.cal.bot.dbGlueWidth;
					double num31 = mWorkD.cal.bot.dbGlueWidth / mWorkD.cal.let.dbThicknessOrigin;
					if (num2 < countEarlyOff)
					{
						mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += getCurGlueDistance(mWorkD.cur.iSpeedWork, num25 * num31, dbGlueWidth);
					}
					sw.WriteLine("G1 X" + num19 + " Y" + num20 + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
				}
			}
			array2[mWorkD.cur.iGlueNo] = true;
		}
		fillLineSeparateExtruder(sw, wd_org, n, 0, start: false);
		return true;
	}

	private bool fillLineProcess_2(StreamWriter sw, WorkData wd_old, int n, WorkData wd_org, WorkData wd_cur, int flower_n = 0)
	{
		if (!mWorkD.cal.bot.bUsed)
		{
			return false;
		}
		if (mWorkD.cal.bot.dbHeight2 < 0.01)
		{
			return false;
		}
		if (n < flower_n)
		{
			return false;
		}
		int num = 0;
		if (mWorkD.cal.bot.dbHeight > 0.01)
		{
			num = (int)((mWorkD.cal.bot.dbHeight + 0.01) / mWorkD.cal.let.dbHeightLayer) + 1;
		}
		num += flower_n;
		if (num == 0)
		{
			int num2 = (int)((mWorkD.cal.bot.dbHeight2 + 0.01) / mWorkD.cal.let.dbHeightLayer);
			if (num2 < n)
			{
				return false;
			}
		}
		else
		{
			if (num > n)
			{
				return false;
			}
			int num2 = (int)((mWorkD.cal.bot.dbHeight2 + 0.01) / mWorkD.cal.let.dbHeightLayer);
			if (num2 + num < n)
			{
				return false;
			}
		}
		if (wd_old.pageVectorNOW == null)
		{
			return false;
		}
		if (wd_old.pageVectorNOW.Count < 1)
		{
			return false;
		}
		if (wd_org.pageVectorNOW.Count < 1)
		{
			return false;
		}
		if (wd_old.pageVectorNOW[0].nDYIndex != wd_org.pageVectorNOW[0].nDYIndex)
		{
			return false;
		}
		fillLineSeparateExtruder(sw, wd_org, n, 1);
		WorkData workData = new WorkData();
		workData.pageVectorNOW = new List<GroupPoint>();
		WorkData workData2 = new WorkData();
		workData2.pageVectorNOW = new List<GroupPoint>();
		WorkData workData3 = new WorkData();
		workData3.pageVectorNOW = new List<GroupPoint>();
		for (int i = 0; i < wd_old.pageVectorNOW.Count; i++)
		{
			GroupPoint groupPoint = new GroupPoint();
			groupPoint.Selected = wd_old.pageVectorNOW[i].Selected;
			groupPoint.IndividualPoints = wd_old.pageVectorNOW[i].IndividualPoints;
			groupPoint.nDYIndex = wd_old.pageVectorNOW[i].nDYIndex;
			groupPoint.nTCFlag = wd_old.pageVectorNOW[i].nTCFlag;
			for (int j = 0; j < wd_old.pageVectorNOW[i].Points.Count; j++)
			{
				cncPoint cncPoint2 = new cncPoint();
				cncPoint2.X = wd_old.pageVectorNOW[i].Points[j].X;
				cncPoint2.Y = wd_old.pageVectorNOW[i].Points[j].Y;
				cncPoint2.Gvalue = wd_old.pageVectorNOW[i].Points[j].Gvalue;
				cncPoint2.Svalue = wd_old.pageVectorNOW[i].Points[j].Svalue;
				cncPoint2.Fvalue = wd_old.pageVectorNOW[i].Points[j].Fvalue;
				cncPoint2.Pvalue = wd_old.pageVectorNOW[i].Points[j].Pvalue;
				cncPoint2.Bright = wd_old.pageVectorNOW[i].Points[j].Bright;
				cncPoint2.Selected = wd_old.pageVectorNOW[i].Points[j].Selected;
				cncPoint2.nDYIndex = wd_old.pageVectorNOW[i].Points[j].nDYIndex;
				cncPoint2.nTCIndex = 0;
				groupPoint.Points.Add(cncPoint2);
			}
			workData.pageVectorNOW.Add(groupPoint);
		}
		for (int k = 0; k < workData.pageVectorNOW.Count; k++)
		{
			int count = workData.pageVectorNOW[k].Points.Count;
			if (count < 2)
			{
				MessageBox.Show("填充的直线段少于3个点");
				return false;
			}
			for (int num3 = count; num3 > 2; num3--)
			{
				workData.pageVectorNOW[k].Points.RemoveAt(count - 1);
			}
		}
		bool flag = false;
		for (int k = 0; k < workData.pageVectorNOW.Count; k++)
		{
			for (int num3 = 0; num3 < workData.pageVectorNOW.Count; num3++)
			{
				int count2 = workData.pageVectorNOW[k].Points.Count;
				int count3 = workData.pageVectorNOW[num3].Points.Count;
				if (k == num3 || count2 <= 0 || count3 <= 0)
				{
					continue;
				}
				double num4 = workData.pageVectorNOW[k].Points[0].X;
				double num5 = workData.pageVectorNOW[k].Points[0].Y;
				double num6 = workData.pageVectorNOW[k].Points[1].X;
				double num7 = workData.pageVectorNOW[k].Points[1].Y;
				double num8 = workData.pageVectorNOW[num3].Points[0].X;
				double num9 = workData.pageVectorNOW[num3].Points[0].Y;
				double num10 = workData.pageVectorNOW[num3].Points[1].X;
				double num11 = workData.pageVectorNOW[num3].Points[1].Y;
				double num12 = Math.Abs(num8 - num4);
				double num13 = Math.Abs(num9 - num5);
				double num14 = Math.Abs(num10 - num6);
				double num15 = Math.Abs(num11 - num7);
				if (num12 < 0.0001 && num13 < 0.0001 && num14 < 0.0001 && num15 < 0.0001)
				{
					workData.pageVectorNOW[num3].Points.Clear();
					flag = true;
					continue;
				}
				num12 = Math.Abs(num10 - num4);
				num13 = Math.Abs(num11 - num5);
				num14 = Math.Abs(num8 - num6);
				num15 = Math.Abs(num9 - num7);
				if (num12 < 0.0001 && num13 < 0.0001 && num14 < 0.0001 && num15 < 0.0001)
				{
					workData.pageVectorNOW[num3].Points.Clear();
					flag = true;
				}
			}
		}
		if (flag)
		{
			for (int i = 0; i < workData.pageVectorNOW.Count; i++)
			{
				GroupPoint groupPoint = new GroupPoint();
				groupPoint.Selected = workData.pageVectorNOW[i].Selected;
				groupPoint.IndividualPoints = workData.pageVectorNOW[i].IndividualPoints;
				groupPoint.nDYIndex = workData.pageVectorNOW[i].nDYIndex;
				groupPoint.nTCFlag = workData.pageVectorNOW[i].nTCFlag;
				if (workData.pageVectorNOW[i].Points.Count > 0)
				{
					for (int j = 0; j < workData.pageVectorNOW[i].Points.Count; j++)
					{
						cncPoint cncPoint2 = new cncPoint();
						cncPoint2.X = workData.pageVectorNOW[i].Points[j].X;
						cncPoint2.Y = workData.pageVectorNOW[i].Points[j].Y;
						cncPoint2.Gvalue = workData.pageVectorNOW[i].Points[j].Gvalue;
						cncPoint2.Svalue = workData.pageVectorNOW[i].Points[j].Svalue;
						cncPoint2.Fvalue = workData.pageVectorNOW[i].Points[j].Fvalue;
						cncPoint2.Pvalue = workData.pageVectorNOW[i].Points[j].Pvalue;
						cncPoint2.Bright = workData.pageVectorNOW[i].Points[j].Bright;
						cncPoint2.Selected = workData.pageVectorNOW[i].Points[j].Selected;
						cncPoint2.nDYIndex = workData.pageVectorNOW[i].Points[j].nDYIndex;
						cncPoint2.nTCIndex = 0;
						groupPoint.Points.Add(cncPoint2);
					}
					workData3.pageVectorNOW.Add(groupPoint);
				}
			}
			workData.pageVectorNOW.Clear();
			for (int i = 0; i < workData3.pageVectorNOW.Count; i++)
			{
				GroupPoint groupPoint = new GroupPoint();
				groupPoint.Selected = workData3.pageVectorNOW[i].Selected;
				groupPoint.IndividualPoints = workData3.pageVectorNOW[i].IndividualPoints;
				groupPoint.nDYIndex = workData3.pageVectorNOW[i].nDYIndex;
				groupPoint.nTCFlag = workData3.pageVectorNOW[i].nTCFlag;
				for (int j = 0; j < workData3.pageVectorNOW[i].Points.Count; j++)
				{
					cncPoint cncPoint2 = new cncPoint();
					cncPoint2.X = workData3.pageVectorNOW[i].Points[j].X;
					cncPoint2.Y = workData3.pageVectorNOW[i].Points[j].Y;
					cncPoint2.Gvalue = workData3.pageVectorNOW[i].Points[j].Gvalue;
					cncPoint2.Svalue = workData3.pageVectorNOW[i].Points[j].Svalue;
					cncPoint2.Fvalue = workData3.pageVectorNOW[i].Points[j].Fvalue;
					cncPoint2.Pvalue = workData3.pageVectorNOW[i].Points[j].Pvalue;
					cncPoint2.Bright = workData3.pageVectorNOW[i].Points[j].Bright;
					cncPoint2.Selected = workData3.pageVectorNOW[i].Points[j].Selected;
					cncPoint2.nDYIndex = workData3.pageVectorNOW[i].Points[j].nDYIndex;
					cncPoint2.nTCIndex = 0;
					groupPoint.Points.Add(cncPoint2);
				}
				workData.pageVectorNOW.Add(groupPoint);
			}
		}
		GroupPoint groupPoint2 = new GroupPoint();
		int index = 0;
		int index2 = 0;
		int index3 = 1;
		cncPoint cncPoint3 = new cncPoint();
		cncPoint cncPoint4 = new cncPoint();
		cncPoint3.X = workData.pageVectorNOW[index].Points[0].X;
		cncPoint3.Y = workData.pageVectorNOW[index].Points[0].Y;
		cncPoint4.X = workData.pageVectorNOW[index].Points[1].X;
		cncPoint4.Y = workData.pageVectorNOW[index].Points[1].Y;
		groupPoint2.Points.Add(cncPoint3);
		groupPoint2.Points.Add(cncPoint4);
		cncPoint3.nTCIndex = 1;
		workData.pageVectorNOW[index].nTCFlag = 0;
		for (int i = 0; i < workData.pageVectorNOW.Count; i++)
		{
			double num16 = 999999.0;
			double num12 = 0.0;
			double num13 = 0.0;
			double num4 = workData.pageVectorNOW[index].Points[index3].X;
			double num5 = workData.pageVectorNOW[index].Points[index3].Y;
			for (int j = 0; j < workData.pageVectorNOW.Count; j++)
			{
				if (workData.pageVectorNOW[j].nTCFlag != 1 || i == j)
				{
					continue;
				}
				double num6 = workData.pageVectorNOW[j].Points[0].X;
				double num7 = workData.pageVectorNOW[j].Points[0].Y;
				double num8 = workData.pageVectorNOW[j].Points[1].X;
				double num9 = workData.pageVectorNOW[j].Points[1].Y;
				num12 = Math.Sqrt((num6 - num4) * (num6 - num4) + (num7 - num5) * (num7 - num5));
				num13 = Math.Sqrt((num8 - num4) * (num8 - num4) + (num9 - num5) * (num9 - num5));
				if (num16 > num12 || num16 > num13)
				{
					if (num12 < num13)
					{
						num16 = num12;
						index2 = 0;
						index3 = 1;
					}
					else
					{
						num16 = num13;
						index2 = 1;
						index3 = 0;
					}
					index = j;
				}
			}
			if (num16 < 99999.0)
			{
				cncPoint cncPoint5 = new cncPoint();
				cncPoint cncPoint6 = new cncPoint();
				cncPoint5.X = workData.pageVectorNOW[index].Points[index2].X;
				cncPoint5.Y = workData.pageVectorNOW[index].Points[index2].Y;
				cncPoint6.X = workData.pageVectorNOW[index].Points[index3].X;
				cncPoint6.Y = workData.pageVectorNOW[index].Points[index3].Y;
				groupPoint2.Points.Add(cncPoint5);
				groupPoint2.Points.Add(cncPoint6);
				cncPoint5.nTCIndex = 1;
				workData.pageVectorNOW[index].nTCFlag = 0;
			}
		}
		workData.pageVectorNOW.Clear();
		workData.pageVectorNOW.Add(groupPoint2);
		for (int i = 0; i < workData.pageVectorNOW.Count; i++)
		{
			for (int j = 3; j < workData.pageVectorNOW[i].Points.Count; j++)
			{
				if (workData.pageVectorNOW[i].Points[j].nTCIndex != 1)
				{
					continue;
				}
				cncPoint cncPoint7 = new cncPoint();
				cncPoint cncPoint8 = new cncPoint();
				cncPoint cncPoint9 = new cncPoint();
				cncPoint cncPoint10 = new cncPoint();
				cncPoint cncPoint11 = new cncPoint();
				double num6 = workData.pageVectorNOW[i].Points[j - 1].X;
				double num7 = workData.pageVectorNOW[i].Points[j - 1].Y;
				double num8 = workData.pageVectorNOW[i].Points[j].X;
				double num9 = workData.pageVectorNOW[i].Points[j].Y;
				cncPoint p = new cncPoint(num6, num7);
				cncPoint p2 = new cncPoint(num8, num9);
				double num12 = Math.Sqrt((num6 - num8) * (num6 - num8) + (num7 - num9) * (num7 - num9));
				double num17 = (num8 - num6) / 6.0;
				double num18 = (num9 - num7) / 6.0;
				cncPoint8.X = num6 + num17 * 1.0;
				cncPoint8.Y = num7 + num18 * 1.0;
				cncPoint9.X = num6 + num17 * 2.0;
				cncPoint9.Y = num7 + num18 * 2.0;
				cncPoint10.X = num6 + num17 * 4.0;
				cncPoint10.Y = num7 + num18 * 4.0;
				cncPoint11.X = num6 + num17 * 5.0;
				cncPoint11.Y = num7 + num18 * 5.0;
				cncPoint7.X = (num6 + num8) / 2.0;
				cncPoint7.Y = (num7 + num9) / 2.0;
				bool[] array = new bool[6];
				for (int k = 0; k < 6; k++)
				{
					array[k] = false;
				}
				int num19 = -1;
				for (int k = 0; k < mWorkDG.pageVectorNOW.Count; k++)
				{
					array[0] = IsPointInsideShape(p, mWorkDG.pageVectorNOW[k]);
					array[1] = IsPointInsideShape(p2, mWorkDG.pageVectorNOW[k]);
					if (!mWorkDG.pageVectorNOW[k].IndividualPoints && !mWorkDG.pageVectorNOW[k].Selected && array[0] && array[1])
					{
						num19 = k;
						break;
					}
				}
				for (int k = 0; k < 6; k++)
				{
					array[k] = true;
				}
				if (num19 < 0)
				{
					array[5] = false;
				}
				else
				{
					for (int k = 0; k < mWorkDG.pageVectorNOW.Count; k++)
					{
						if (k != num19)
						{
							array[0] = IsPointInsideShape(cncPoint7, mWorkDG.pageVectorNOW[k]);
							array[1] = IsPointInsideShape(cncPoint8, mWorkDG.pageVectorNOW[k]);
							array[2] = IsPointInsideShape(cncPoint9, mWorkDG.pageVectorNOW[k]);
							array[3] = IsPointInsideShape(cncPoint10, mWorkDG.pageVectorNOW[k]);
							array[4] = IsPointInsideShape(cncPoint11, mWorkDG.pageVectorNOW[k]);
							if (array[0] || array[1] || array[2] || array[3] || array[4])
							{
								array[5] = false;
								break;
							}
						}
					}
					if (array[5] && mWorkTC3.pageVectorNOW.Count > 0)
					{
						for (int k = 0; k < mWorkTC3.pageVectorNOW.Count; k++)
						{
							array[0] = IsPointInsideShape(cncPoint7, mWorkTC3.pageVectorNOW[k]);
							array[1] = IsPointInsideShape(cncPoint8, mWorkTC3.pageVectorNOW[k]);
							array[2] = IsPointInsideShape(cncPoint9, mWorkTC3.pageVectorNOW[k]);
							array[3] = IsPointInsideShape(cncPoint10, mWorkTC3.pageVectorNOW[k]);
							array[4] = IsPointInsideShape(cncPoint11, mWorkTC3.pageVectorNOW[k]);
							if (array[0] || array[1] || array[2] || array[3] || array[4])
							{
								array[5] = false;
								break;
							}
						}
					}
				}
				if (!array[5])
				{
					workData.pageVectorNOW[i].Points[j].nTCIndex = 2;
				}
				else if (mWorkD.cal.bot.iType2 > 0)
				{
					if (mWorkD.cal.pan.bUsedFill)
					{
						mWorkD.cal.bot.dbDistance2 = mWorkD.cup.TCBJDis2;
					}
					else if (mWorkD.cal.bot.bGridUsed)
					{
						mWorkD.cal.bot.dbDistance2 = mWorkD.cup.TCBJDis2MB;
					}
					else if (mWorkD.cal.bot.bBottUsed)
					{
						mWorkD.cal.bot.dbDistance2 = mWorkD.cup.TCBJDis2DB;
					}
					if (num12 > mWorkD.cal.bot.dbDistance2 * 2.0)
					{
						workData.pageVectorNOW[i].Points[j].nTCIndex = 2;
					}
				}
				else
				{
					workData.pageVectorNOW[i].Points[j].nTCIndex = 2;
				}
			}
			GroupPoint groupPoint3 = new GroupPoint();
			for (int j = 0; j < workData.pageVectorNOW[i].Points.Count; j++)
			{
				if (workData.pageVectorNOW[i].Points[j].nTCIndex != 2)
				{
					cncPoint cncPoint8 = new cncPoint();
					cncPoint8.X = workData.pageVectorNOW[i].Points[j].X;
					cncPoint8.Y = workData.pageVectorNOW[i].Points[j].Y;
					groupPoint3.Points.Add(cncPoint8);
					continue;
				}
				GroupPoint groupPoint4 = new GroupPoint();
				for (int l = 0; l < groupPoint3.Points.Count; l++)
				{
					cncPoint cncPoint9 = new cncPoint();
					cncPoint9.X = groupPoint3.Points[l].X;
					cncPoint9.Y = groupPoint3.Points[l].Y;
					groupPoint4.Points.Add(cncPoint9);
				}
				workData2.pageVectorNOW.Add(groupPoint4);
				groupPoint3.Points.Clear();
				cncPoint cncPoint10 = new cncPoint();
				cncPoint10.X = workData.pageVectorNOW[i].Points[j].X;
				cncPoint10.Y = workData.pageVectorNOW[i].Points[j].Y;
				groupPoint3.Points.Add(cncPoint10);
			}
			GroupPoint groupPoint5 = new GroupPoint();
			for (int l = 0; l < groupPoint3.Points.Count; l++)
			{
				cncPoint cncPoint11 = new cncPoint();
				cncPoint11.X = groupPoint3.Points[l].X;
				cncPoint11.Y = groupPoint3.Points[l].Y;
				groupPoint5.Points.Add(cncPoint11);
			}
			workData2.pageVectorNOW.Add(groupPoint5);
		}
		for (int i = 0; i < mWorkTC3.pageVectorNOW.Count; i++)
		{
			GroupPoint groupPoint3 = new GroupPoint();
			groupPoint3.Selected = mWorkTC3.pageVectorNOW[i].Selected;
			groupPoint3.IndividualPoints = mWorkTC3.pageVectorNOW[i].IndividualPoints;
			groupPoint3.nDYIndex = mWorkTC3.pageVectorNOW[i].nDYIndex;
			groupPoint3.nTCFlag = mWorkTC3.pageVectorNOW[i].nTCFlag;
			for (int j = 0; j < mWorkTC3.pageVectorNOW[i].Points.Count; j++)
			{
				cncPoint cncPoint2 = new cncPoint();
				cncPoint2.X = mWorkTC3.pageVectorNOW[i].Points[j].X;
				cncPoint2.Y = mWorkTC3.pageVectorNOW[i].Points[j].Y;
				cncPoint2.Gvalue = mWorkTC3.pageVectorNOW[i].Points[j].Gvalue;
				cncPoint2.Svalue = mWorkTC3.pageVectorNOW[i].Points[j].Svalue;
				cncPoint2.Fvalue = mWorkTC3.pageVectorNOW[i].Points[j].Fvalue;
				cncPoint2.Pvalue = mWorkTC3.pageVectorNOW[i].Points[j].Pvalue;
				cncPoint2.Bright = mWorkTC3.pageVectorNOW[i].Points[j].Bright;
				cncPoint2.Selected = mWorkTC3.pageVectorNOW[i].Points[j].Selected;
				cncPoint2.nDYIndex = mWorkTC3.pageVectorNOW[i].Points[j].nDYIndex;
				cncPoint2.nTCIndex = mWorkTC3.pageVectorNOW[i].Points[j].nTCIndex;
				groupPoint3.Points.Add(cncPoint2);
			}
			workData2.pageVectorNOW.Add(groupPoint3);
		}
		if (!mWorkD.cal.bot.bGridUsed)
		{
			double dbInWidth = mWorkD.cal.bot.dbInWidth2;
			bool union = true;
			if (mWorkTC3.pageVectorNOW.Count > 0)
			{
				WorkData workData4 = new WorkData();
				workData4.pageVectorNOW = new List<GroupPoint>();
				extraPoint(sw, mWorkTC3, dbInWidth, union, workData4);
				printfAll_NOT_CCW(workData4);
				printfAll_Y_DEC(workData4, n, mWorkD.cal.let.dbHeightLayer);
				copyPoint(workData4, workData2, copy: false);
			}
			WorkData workData5 = new WorkData();
			workData5.pageVectorNOW = new List<GroupPoint>();
			extraPoint(sw, wd_cur, 0.0 - dbInWidth, union, workData5);
			printfAll_NOT_CCW(workData5);
			printfAll_Y_DEC(workData5, n, mWorkD.cal.let.dbHeightLayer);
			copyPoint(workData2, workData3);
			copyPoint(workData5, workData2);
			copyPoint(workData3, workData2, copy: false);
		}
		if (n == 0)
		{
			mWorkD.cur.iSpeedWork = mWorkD.pri.pri.iSpeedFirstLayer;
		}
		else if (mWorkD.cur.nPanFillStart2 == 1)
		{
			mWorkD.cur.iSpeedWork = mWorkD.pri.pri.iSpeedFirstLayer;
		}
		else
		{
			mWorkD.cur.iSpeedWork = mWorkD.cal.bot.iSpeed2;
		}
		bool[] array2 = new bool[8];
		for (int k = 0; k < 8; k++)
		{
			array2[k] = true;
		}
		double num20 = mWorkD.cur.dbPosCur[0];
		double num21 = mWorkD.cur.dbPosCur[1];
		double num22 = 0.0;
		double num23 = 0.0;
		double num24 = 0.0;
		double num25 = 0.0;
		double num26 = 0.0;
		double num27 = 10.0;
		int count4 = workData2.pageVectorNOW.Count;
		if (count4 <= 0)
		{
			return false;
		}
		for (int k = 0; k < count4; k++)
		{
			num22 = num20;
			num23 = num21;
			num20 = workData2.pageVectorNOW[k].Points[0].X;
			num21 = workData2.pageVectorNOW[k].Points[0].Y;
			if (array2[mWorkD.cur.iGlueNo])
			{
				num26 = Math.Sqrt((num20 - num22) * (num20 - num22) + (num21 - num23) * (num21 - num23));
				num27 = 10.0;
				if (num26 > num27)
				{
					num26 = num27 / num26;
					num24 = num22 + num26 * (num20 - num22);
					num25 = num23 + num26 * (num21 - num23);
				}
				else
				{
					num24 = num22 + num27;
					num25 = num23 + num27;
				}
				mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] -= mWorkD.pri.glu.dbDisGlueBack;
				sw.WriteLine("G1 F" + mWorkD.pri.pri.iSpeedGlueBack + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
				sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + (mWorkD.cal.let.dbHeightLayer * (double)(n + 1) + mWorkD.pri.pri.dbHeightIdleSta));
				sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + (mWorkD.cal.let.dbHeightLayer * (double)(n + 1) + mWorkD.pri.pri.dbHeightIdle));
				writeGcode_G00(sw, num20, num21);
				sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " X" + num20 + " Y" + num21 + " Z" + mWorkD.cal.let.dbHeightLayer * (double)(n + 1));
				mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += mWorkD.pri.glu.dbDisGlueBack;
				sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " X" + num20 + " Y" + num21);
				sw.WriteLine("G1 F" + mWorkD.pri.pri.iSpeedGlueAhead + " X" + num20 + " Y" + num21 + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
				num26 = Math.Sqrt((num20 - num22) * (num20 - num22) + (num21 - num23) * (num21 - num23));
				double num28 = mWorkD.pri.glu.dbCompensateNear[mWorkD.cur.iGlueNo];
				int num29 = (int)(num26 / mWorkD.pri.glu.dbCompensateDis[mWorkD.cur.iGlueNo]);
				num28 += mWorkD.pri.glu.dbCompensateFar[mWorkD.cur.iGlueNo] * (double)num29;
				mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += num28;
				sw.WriteLine("G1 F" + mWorkD.pri.pri.iSpeedGlueAhead + " Z" + mWorkD.cal.let.dbHeightLayer * (double)(n + 1) + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
			}
			else
			{
				sw.WriteLine(";start printf");
				sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " X" + num20 + " Y" + num21);
				sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + (mWorkD.cal.let.dbHeightLayer * (double)(n + 1) + mWorkD.pri.pri.dbHeightIdle));
				sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " X" + num20 + " Y" + num21);
				sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + mWorkD.cal.let.dbHeightLayer * (double)(n + 1));
			}
			sw.WriteLine("G1 F" + mWorkD.cur.iSpeedWork + " X" + num20 + " Y" + num21);
			int count5 = workData2.pageVectorNOW[k].Points.Count;
			int countEarlyOff = getCountEarlyOff(workData2, k);
			for (int num3 = 1; num3 < count5; num3++)
			{
				num22 = num20;
				num23 = num21;
				num20 = workData2.pageVectorNOW[k].Points[num3].X;
				num21 = workData2.pageVectorNOW[k].Points[num3].Y;
				mWorkD.cur.dbPosCur[0] = num20;
				mWorkD.cur.dbPosCur[1] = num21;
				num26 = Math.Sqrt((num20 - num22) * (num20 - num22) + (num21 - num23) * (num21 - num23));
				if (!(Math.Abs(num26) < 0.001))
				{
					double num30 = mWorkD.cur.iSpeedWork;
					double num31 = mWorkD.pri.pri.iSpeedGlueAhead;
					double dbGlueWidth = mWorkD.cal.bot.dbGlueWidth2;
					double num32 = mWorkD.cal.bot.dbGlueWidth2 / mWorkD.cal.let.dbThicknessOrigin;
					if (num3 < countEarlyOff)
					{
						mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += getCurGlueDistance(mWorkD.cur.iSpeedWork, num26 * num32, dbGlueWidth);
					}
					sw.WriteLine("G1 X" + num20 + " Y" + num21 + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
				}
			}
			array2[mWorkD.cur.iGlueNo] = true;
		}
		fillLineSeparateExtruder(sw, wd_org, n, 1, start: false);
		return true;
	}

	private void extruderProcess(StreamWriter sw, int iGlueNo, int n, double h, double dbStandbyPosX, double dbStandbyPosY, int iNozzle_1 = 0)
	{
		double num = 20.0;
		double num2 = 20.0;
		if (mWorkD.cal.let.iNumPreSide > 0)
		{
			num = mWorkD.cur.dbNozzleClearPosX[iNozzle_1];
			num2 = mWorkD.cur.dbNozzleClearPosY[iNozzle_1];
		}
		mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] -= mWorkD.pri.glu.dbDisGlueBack;
		sw.WriteLine("G1 F" + mWorkD.pri.pri.iSpeedGlueBack + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
		sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + (h * (double)(n + 1) + mWorkD.pri.pri.dbHeightIdleSta));
		sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + (h * (double)(n + 1) + mWorkD.pri.pri.dbHeightIdle));
		sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " X" + (num - 10.0) + " Y" + (num2 - 10.0) + " Z" + ((double)n * h + 2.0));
		if (mWorkD.cur.iGlueNo + 1 != iGlueNo)
		{
			sw.WriteLine(";extruder switch");
			sw.WriteLine("G92 E0");
			sw.WriteLine("G91");
			mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] = mWorkD.pri.glu.dbDisColorBack;
			sw.WriteLine("G1 F" + mWorkD.pri.glu.iSpeedColorBack + " E-" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
			mWorkD.cur.iGlueNo = iGlueNo - 1;
			if (iGlueNo < 3)
			{
				sw.WriteLine("M104 S" + mWorkD.pri.pri.iT0 + " T0");
			}
			else
			{
				sw.WriteLine("M104 S" + mWorkD.pri.pri.iT1 + " T0");
			}
			sw.WriteLine("T" + mWorkD.cur.iGlueNo);
			sw.WriteLine("G92 E0");
			sw.WriteLine("G90");
			mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] = 0.0;
			mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += mWorkD.pri.glu.dbDisColorBack;
			sw.WriteLine("G1 F" + mWorkD.cur.iSpeedWork + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
			mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += mWorkD.pri.glu.dbCompensateColor;
			sw.WriteLine("G1 F" + mWorkD.cur.iSpeedWork + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
		}
		double num3 = 150.0;
		double num4 = -20.0;
		if (iNozzle_1 > 1)
		{
			num3 = 20.0;
			num4 = -150.0;
		}
		double num5 = num;
		double num6 = num2;
		double num7 = mWorkD.pri.pri.iSpeedWork;
		double num8 = mWorkD.pri.pri.iSpeedGlueAhead;
		double dbGlueWidth = mWorkD.cal.let.dbThicknessOrigin + mWorkD.cal.let.dbThicknessCompensate;
		mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += getCurGlueDistance(mWorkD.cur.iSpeedWork, num3, dbGlueWidth);
		double num9 = 4800.0;
		if (n == 0)
		{
			num9 = (double)mWorkD.cur.iSpeedWork * 1.5;
		}
		sw.WriteLine("G1 F" + num9 + " X" + num5 + " Y" + num6 + " Z" + h * (double)(n + 1));
		double num10 = num5 + num3;
		double num11 = num6;
		mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += getCurGlueDistance(mWorkD.cur.iSpeedWork, num3, dbGlueWidth);
		sw.WriteLine("G1 X" + num10 + " Y" + num11 + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
		double num12 = num10;
		double num13 = num6 + num4;
		mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += getCurGlueDistance(mWorkD.cur.iSpeedWork, num4, dbGlueWidth);
		sw.WriteLine("G1 X" + num12 + " Y" + num13 + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
		double num14 = num5;
		double num15 = num13;
		mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += getCurGlueDistance(mWorkD.cur.iSpeedWork, num3, dbGlueWidth);
		sw.WriteLine("G1 X" + num14 + " Y" + num15 + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
		mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += getCurGlueDistance(mWorkD.cur.iSpeedWork, num4, dbGlueWidth);
		sw.WriteLine("G1 X" + num5 + " Y" + num6 + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
		double num16 = 0.0;
		double num17 = 0.0;
		double num18 = 60.0;
		double num19 = num3 / num18;
		if (iNozzle_1 > 1)
		{
			num19 = num4 / num18;
			for (int i = 0; (double)i < num18; i++)
			{
				double num20 = num6 + num19 * (double)(i + 1);
				double d = Math.Sqrt(num19 * num19 + num3 * num3);
				mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += getCurGlueDistance(mWorkD.cur.iSpeedWork, d, dbGlueWidth);
				if (i % 2 == 0)
				{
					sw.WriteLine("G1 X" + num12 + " Y" + num20 + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
				}
				else
				{
					sw.WriteLine("G1 X" + num5 + " Y" + num20 + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
				}
				if ((double)(i + 1) == num18)
				{
					num16 = num12;
					num17 = num20;
				}
			}
		}
		else
		{
			for (int i = 0; (double)i < num18; i++)
			{
				double num21 = num5 + num19 * (double)(i + 1);
				double d = Math.Sqrt(num19 * num19 + num4 * num4);
				mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += getCurGlueDistance(mWorkD.cur.iSpeedWork, d, dbGlueWidth);
				if (i % 2 == 0)
				{
					sw.WriteLine("G1 X" + num21 + " Y" + num13 + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
				}
				else
				{
					sw.WriteLine("G1 X" + num21 + " Y" + num6 + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
				}
				if ((double)(i + 1) == num18)
				{
					num16 = num21;
					num17 = num13;
				}
			}
		}
		mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] -= mWorkD.pri.glu.dbDisGlueBack;
		sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " X" + num16 + " Y" + num17 + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
		sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + (h * (double)(n + 1) + mWorkD.pri.pri.dbHeightIdleSta));
		sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + (h * (double)(n + 1) + mWorkD.pri.pri.dbHeightIdle));
		sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " X" + dbStandbyPosX + " Y" + dbStandbyPosY);
		mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += mWorkD.pri.glu.dbDisGlueBack;
	}

	private void extruderProcess_123(StreamWriter sw, int iGlueNo, int n, double h, double dbStandbyPosX, double dbStandbyPosY, int iNozzle_1 = 0)
	{
		double num = 20.0;
		double num2 = 20.0;
		if (mWorkD.cal.let.iNumPreSide > 0)
		{
			num = mWorkD.cur.dbNozzleClearPosX[iNozzle_1 % 2];
			num2 = mWorkD.cur.dbNozzleClearPosY[iNozzle_1 % 2];
		}
		if (iNozzle_1 > 1)
		{
			num2 = ((iNozzle_1 % 2 != 0) ? (num2 - 30.0) : (num2 + 30.0));
		}
		mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] -= mWorkD.pri.glu.dbDisGlueBack;
		sw.WriteLine("G1 F" + mWorkD.pri.pri.iSpeedGlueBack + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
		sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + (h * (double)(n + 1) + mWorkD.pri.pri.dbHeightIdleSta));
		sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + (h * (double)(n + 1) + mWorkD.pri.pri.dbHeightIdle));
		if (iNozzle_1 % 2 == 0)
		{
			sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " X" + (num - 10.0) + " Y" + (num2 - 10.0) + " Z" + ((double)n * h + 2.0));
		}
		else
		{
			sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " X" + (num + 10.0) + " Y" + (num2 + 10.0) + " Z" + ((double)n * h + 2.0));
		}
		if (mWorkD.cur.iGlueNo + 1 != iGlueNo)
		{
			sw.WriteLine(";extruder switch");
			sw.WriteLine("G92 E0");
			sw.WriteLine("G91");
			mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] = mWorkD.pri.glu.dbDisColorBack;
			sw.WriteLine("G1 F" + mWorkD.pri.glu.iSpeedColorBack + " E-" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
			mWorkD.cur.iGlueNo = iGlueNo - 1;
			if (iGlueNo < 3)
			{
				sw.WriteLine("M104 S" + mWorkD.pri.pri.iT0 + " T0");
			}
			else
			{
				sw.WriteLine("M104 S" + mWorkD.pri.pri.iT1 + " T0");
			}
			sw.WriteLine("T" + mWorkD.cur.iGlueNo);
			sw.WriteLine("G92 E0");
			sw.WriteLine("G90");
			mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] = 0.0;
			mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += mWorkD.pri.glu.dbDisColorBack;
			sw.WriteLine("G1 F" + mWorkD.cur.iSpeedWork + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
			mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += mWorkD.pri.glu.dbCompensateColor;
			sw.WriteLine("G1 F" + mWorkD.cur.iSpeedWork + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
		}
		double num3 = 150.0;
		double num4 = -20.0;
		if (iNozzle_1 % 2 == 1)
		{
			num3 = -150.0;
			num4 = 20.0;
		}
		double num5 = num;
		double num6 = num2;
		double num7 = mWorkD.pri.pri.iSpeedWork;
		double num8 = mWorkD.pri.pri.iSpeedGlueAhead;
		double dbGlueWidth = mWorkD.cal.let.dbThicknessOrigin + mWorkD.cal.let.dbThicknessCompensate;
		mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += getCurGlueDistance(mWorkD.cur.iSpeedWork, num3, dbGlueWidth);
		double num9 = 6000.0;
		if (n == 0)
		{
			num9 = (double)mWorkD.cur.iSpeedWork * 1.5;
		}
		sw.WriteLine("G1 F" + num9 + " X" + num5 + " Y" + num6 + " Z" + h * (double)(n + 1));
		double num10 = num5 + num3;
		double num11 = num6;
		mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += getCurGlueDistance(mWorkD.cur.iSpeedWork, num3, dbGlueWidth);
		sw.WriteLine("G1 X" + num10 + " Y" + num11 + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
		double num12 = num10;
		double num13 = num6 + num4;
		mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += getCurGlueDistance(mWorkD.cur.iSpeedWork, num4, dbGlueWidth);
		sw.WriteLine("G1 X" + num12 + " Y" + num13 + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
		double num14 = num5;
		double num15 = num13;
		mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += getCurGlueDistance(mWorkD.cur.iSpeedWork, num3, dbGlueWidth);
		sw.WriteLine("G1 X" + num14 + " Y" + num15 + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
		mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += getCurGlueDistance(mWorkD.cur.iSpeedWork, num4, dbGlueWidth);
		sw.WriteLine("G1 X" + num5 + " Y" + num6 + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
		double num16 = 0.0;
		double num17 = 0.0;
		double num18 = 50.0;
		double num19 = num3 / num18;
		for (int i = 0; (double)i < num18; i++)
		{
			double num20 = num5 + num19 * (double)(i + 1);
			double d = Math.Sqrt(num19 * num19 + num4 * num4);
			mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += getCurGlueDistance(mWorkD.cur.iSpeedWork, d, dbGlueWidth);
			if (i % 2 == 0)
			{
				sw.WriteLine("G1 X" + num20 + " Y" + num13 + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
			}
			else
			{
				sw.WriteLine("G1 X" + num20 + " Y" + num6 + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
			}
			if ((double)(i + 1) == num18)
			{
				num16 = num20;
				num17 = num13;
			}
		}
		mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] -= mWorkD.pri.glu.dbDisGlueBack;
		sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " X" + num16 + " Y" + num17 + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
		sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + (h * (double)(n + 1) + 0.1));
		sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + (h * (double)(n + 1) + mWorkD.pri.pri.dbHeightIdle));
		sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " X" + dbStandbyPosX + " Y" + dbStandbyPosY);
		mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += mWorkD.pri.glu.dbDisGlueBack;
	}

	private void extruderProcess_old(StreamWriter sw, int iGlueNo, int n, double h, double dbStandbyPosX, double dbStandbyPosY, int iNozzle_1 = 0)
	{
		double num = 20.0;
		double num2 = 20.0;
		if (iNozzle_1 != 0)
		{
			num += 130.0;
		}
		mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] -= mWorkD.pri.glu.dbDisGlueBack;
		sw.WriteLine("G1 F" + mWorkD.pri.pri.iSpeedGlueBack + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
		sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + (h * (double)(n + 1) + mWorkD.pri.pri.dbHeightIdleSta));
		sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + (h * (double)(n + 1) + mWorkD.pri.pri.dbHeightIdle));
		sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " X" + (num - 5.0) + " Y" + (num2 - 5.0) + " Z" + ((double)n * h + 2.0));
		if (mWorkD.cur.iGlueNo + 1 != iGlueNo)
		{
			sw.WriteLine(";extruder switch");
			sw.WriteLine("G92 E0");
			sw.WriteLine("G91");
			mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] = mWorkD.pri.glu.dbDisColorBack;
			sw.WriteLine("G1 F" + mWorkD.pri.glu.iSpeedColorBack + " E-" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
			mWorkD.cur.iGlueNo = iGlueNo - 1;
			if (iGlueNo < 3)
			{
				sw.WriteLine("M104 S" + mWorkD.pri.pri.iT0 + " T0");
			}
			else
			{
				sw.WriteLine("M104 S" + mWorkD.pri.pri.iT1 + " T0");
			}
			sw.WriteLine("T" + mWorkD.cur.iGlueNo);
			sw.WriteLine("G92 E0");
			sw.WriteLine("G90");
			mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] = 0.0;
			mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += mWorkD.pri.glu.dbDisColorBack;
			sw.WriteLine("G1 F" + mWorkD.cur.iSpeedWork + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
			mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += mWorkD.pri.glu.dbCompensateColor;
			sw.WriteLine("G1 F" + mWorkD.cur.iSpeedWork + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
		}
		double num3 = 100.0;
		double num4 = -20.0;
		double num5 = num;
		double num6 = num2;
		double num7 = mWorkD.pri.pri.iSpeedWork;
		double num8 = mWorkD.pri.pri.iSpeedGlueAhead;
		double dbGlueWidth = mWorkD.cal.let.dbThicknessOrigin + mWorkD.cal.let.dbThicknessCompensate;
		mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += getCurGlueDistance(mWorkD.cur.iSpeedWork, num3, dbGlueWidth);
		double num9 = 6000.0;
		if (n == 0)
		{
			num9 = (double)mWorkD.cur.iSpeedWork * 1.2;
		}
		sw.WriteLine("G1 F" + num9 + " X" + num5 + " Y" + num6 + " Z" + h * (double)(n + 1));
		double num10 = num5 + num3;
		double num11 = num6;
		mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += getCurGlueDistance(mWorkD.cur.iSpeedWork, num3, dbGlueWidth);
		sw.WriteLine("G1 X" + num10 + " Y" + num11 + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
		double num12 = num10;
		double num13 = num6 + num4;
		mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += getCurGlueDistance(mWorkD.cur.iSpeedWork, num4, dbGlueWidth);
		sw.WriteLine("G1 X" + num12 + " Y" + num13 + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
		double num14 = num5;
		double num15 = num13;
		mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += getCurGlueDistance(mWorkD.cur.iSpeedWork, num3, dbGlueWidth);
		sw.WriteLine("G1 X" + num14 + " Y" + num15 + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
		mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += getCurGlueDistance(mWorkD.cur.iSpeedWork, num4, dbGlueWidth);
		sw.WriteLine("G1 X" + num5 + " Y" + num6 + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
		double num16 = 0.0;
		double num17 = 0.0;
		double num18 = 120.0;
		double num19 = num3 / num18;
		for (int i = 0; (double)i < num18; i++)
		{
			double num20 = num5 + num19 * (double)(i + 1);
			double d = Math.Sqrt(num19 * num19 + num4 * num4);
			mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += getCurGlueDistance(mWorkD.cur.iSpeedWork, d, dbGlueWidth);
			if (i % 2 == 0)
			{
				sw.WriteLine("G1 X" + num20 + " Y" + num13 + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
			}
			else
			{
				sw.WriteLine("G1 X" + num20 + " Y" + num6 + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
			}
			if ((double)(i + 1) == num18)
			{
				num16 = num20;
				num17 = num13;
			}
		}
		mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] -= mWorkD.pri.glu.dbDisGlueBack;
		sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " X" + num16 + " Y" + num17 + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
		sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + (h * (double)(n + 1) + mWorkD.pri.pri.dbHeightIdleSta));
		sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + (h * (double)(n + 1) + mWorkD.pri.pri.dbHeightIdle));
		sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " X" + dbStandbyPosX + " Y" + dbStandbyPosY);
		mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += mWorkD.pri.glu.dbDisGlueBack;
	}

	private void nozzle2Process(StreamWriter sw, WorkData wd, int n, double h)
	{
		if (!mWorkD.cal.col.bNozzleUsed || mWorkD.cur.iNozzle2CurN == n)
		{
			return;
		}
		mWorkD.cur.iNozzle2CurN = n;
		WorkData workData = new WorkData();
		workData.pageVectorNOW = new List<GroupPoint>();
		double num = 0.0;
		double num2 = 0.0;
		if (mWorkD.cal.let.iThichnessCount > 1)
		{
			num = mWorkD.cal.let.dbThichnessOffset + (mWorkD.cal.let.dbThicknessOrigin + mWorkD.cal.let.dbThicknessCompensate) * (double)mWorkD.cal.let.iThichnessCount;
		}
		num2 = mWorkD.cal.col.dbGlueWidth;
		int iGlueNo = mWorkD.cur.iGlueNo + 1;
		for (int i = 0; i < mWorkD.cal.col.iNozzleCount; i++)
		{
			bool union = true;
			double num3 = num2 * (double)i + (num + mWorkD.cal.col.dbNozzleOffset);
			if (Math.Abs(num3) < 0.001)
			{
				copyPoint(wd, workData);
			}
			else
			{
				extraPoint(sw, wd, num3, union, workData);
				printfAll_NOT_CCW(workData);
				printfAll_Y_DEC(workData, n, h);
			}
			if (mWorkD.cur.iGlueNo != 1)
			{
				extruderProcess(sw, 3, n, h, workData.pageVectorNOW[0].Points[0].X, workData.pageVectorNOW[0].Points[0].Y, 1);
			}
			else
			{
				extruderProcess(sw, 2, n, h, workData.pageVectorNOW[0].Points[0].X, workData.pageVectorNOW[0].Points[0].Y, 1);
			}
			if (n == 0)
			{
				mWorkD.cur.iSpeedWork = mWorkD.pri.pri.iSpeedFirstLayer;
			}
			else
			{
				mWorkD.cur.iSpeedWork = mWorkD.cal.col.iSpeed;
			}
			bool[] array = new bool[8];
			for (int j = 0; j < 8; j++)
			{
				array[j] = true;
			}
			double num4 = mWorkD.cur.dbPosCur[0];
			double num5 = mWorkD.cur.dbPosCur[1];
			double num6 = 0.0;
			double num7 = 0.0;
			double num8 = 0.0;
			double num9 = 0.0;
			double num10 = 0.0;
			double num11 = 10.0;
			int count = workData.pageVectorNOW.Count;
			if (count <= 0)
			{
				return;
			}
			for (int j = 0; j < count; j++)
			{
				num6 = num4;
				num7 = num5;
				num4 = workData.pageVectorNOW[j].Points[0].X;
				num5 = workData.pageVectorNOW[j].Points[0].Y;
				if (array[mWorkD.cur.iGlueNo])
				{
					num10 = Math.Sqrt((num4 - num6) * (num4 - num6) + (num5 - num7) * (num5 - num7));
					num11 = 10.0;
					if (num10 > num11)
					{
						num10 = num11 / num10;
						num8 = num6 + num10 * (num4 - num6);
						num9 = num7 + num10 * (num5 - num7);
					}
					else
					{
						num8 = num6 + num11;
						num9 = num7 + num11;
					}
					mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] -= mWorkD.pri.glu.dbDisGlueBack;
					sw.WriteLine("G1 F" + mWorkD.pri.pri.iSpeedGlueBack + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
					sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + (mWorkD.cal.let.dbHeightLayer * (double)(n + 1) + mWorkD.pri.pri.dbHeightIdleSta));
					sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + (mWorkD.cal.let.dbHeightLayer * (double)(n + 1) + mWorkD.pri.pri.dbHeightIdle));
					writeGcode_G00(sw, num4, num5);
					sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " X" + num4 + " Y" + num5 + " Z" + mWorkD.cal.let.dbHeightLayer * (double)(n + 1));
					mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += mWorkD.pri.glu.dbDisGlueBack;
					sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " X" + num4 + " Y" + num5);
					sw.WriteLine("G1 F" + mWorkD.pri.pri.iSpeedGlueAhead + " X" + num4 + " Y" + num5 + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
					num10 = Math.Sqrt((num4 - num6) * (num4 - num6) + (num5 - num7) * (num5 - num7));
					double num12 = mWorkD.pri.glu.dbCompensateNear[mWorkD.cur.iGlueNo];
					int num13 = (int)(num10 / mWorkD.pri.glu.dbCompensateDis[mWorkD.cur.iGlueNo]);
					num12 += mWorkD.pri.glu.dbCompensateFar[mWorkD.cur.iGlueNo] * (double)num13;
					mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += num12;
					sw.WriteLine("G1 F" + mWorkD.pri.pri.iSpeedGlueAhead + " Z" + mWorkD.cal.let.dbHeightLayer * (double)(n + 1) + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
				}
				else
				{
					sw.WriteLine(";start printf");
					sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " X" + num4 + " Y" + num5);
					sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + (mWorkD.cal.let.dbHeightLayer * (double)(n + 1) + mWorkD.pri.pri.dbHeightIdle));
					sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " X" + num4 + " Y" + num5);
					sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + mWorkD.cal.let.dbHeightLayer * (double)(n + 1));
				}
				sw.WriteLine("G1 F" + mWorkD.cur.iSpeedWork + " X" + num4 + " Y" + num5);
				int count2 = workData.pageVectorNOW[j].Points.Count;
				int countEarlyOff = getCountEarlyOff(workData, j);
				for (int k = 1; k < count2; k++)
				{
					num6 = num4;
					num7 = num5;
					num4 = workData.pageVectorNOW[j].Points[k].X;
					num5 = workData.pageVectorNOW[j].Points[k].Y;
					mWorkD.cur.dbPosCur[0] = num4;
					mWorkD.cur.dbPosCur[1] = num5;
					num10 = Math.Sqrt((num4 - num6) * (num4 - num6) + (num5 - num7) * (num5 - num7));
					if (!(Math.Abs(num10) < 0.001))
					{
						double num14 = mWorkD.cur.iSpeedWork;
						double num15 = mWorkD.pri.pri.iSpeedGlueAhead;
						double dbGlueWidth = mWorkD.cal.col.dbGlueWidth;
						if (k < countEarlyOff)
						{
							mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += getCurGlueDistance(mWorkD.cur.iSpeedWork, num10, dbGlueWidth);
						}
						sw.WriteLine("G1 X" + num4 + " Y" + num5 + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
					}
				}
				array[mWorkD.cur.iGlueNo] = true;
			}
		}
		extruderProcess(sw, iGlueNo, n, h, wd.pageVectorNOW[0].Points[0].X, wd.pageVectorNOW[0].Points[0].Y);
	}

	private void boardPauseProcess(StreamWriter sw, int n, double h)
	{
		if (mWorkD.cal.sur.bUsedBoard && !((double)n * h < mWorkD.cal.sur.dbBoardHeight))
		{
			sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z60");
			sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " X" + mWorkD.cal.sur.dbBoardPosX + " Y" + mWorkD.cal.sur.dbBoardPosY);
			sw.WriteLine("G4 P10000");
			sw.WriteLine("M880");
		}
	}

	private bool panelProcess(StreamWriter sw, WorkData wd, WorkData wd_cur, int n, double h)
	{
		int num = 0;
		if (mWorkD.cal.pan.bUsedFlower && mWorkD.cal.pan.dbHeight > 0.01)
		{
			num = (int)(mWorkD.cal.pan.dbHeight / h) + 1;
		}
		if (num <= n)
		{
			if (mWorkD.cal.pan.bUsedFill)
			{
				mWorkD.cal.bot.bUsed = true;
				if (mWorkD.cal.bot.dbHeight > 0.01)
				{
					mWorkD.cur.nPanFillStart1++;
					if (n % 2 == 0)
					{
						fillLineProcess(sw, mWorkTC1, n, mWorkDG, wd_cur, num);
					}
					else
					{
						fillLineProcess(sw, mWorkTC2, n, mWorkDG, wd_cur, num);
					}
				}
				if (mWorkD.cal.bot.dbHeight2 > 0.01)
				{
					mWorkD.cur.nPanFillStart2++;
					if (n % 3 == 0)
					{
						mWorkD.cur.bFillSwitch2 = !mWorkD.cur.bFillSwitch2;
					}
					if (mWorkD.cur.bFillSwitch2)
					{
						fillLineProcess_2(sw, mWorkTC4, n, mWorkDG, wd_cur, num);
					}
					else
					{
						fillLineProcess_2(sw, mWorkTC5, n, mWorkDG, wd_cur, num);
					}
				}
				mWorkD.cal.bot.bUsed = false;
			}
			return true;
		}
		if (wd.pageVectorNOW.Count < 1)
		{
			return false;
		}
		WorkData workData = new WorkData();
		workData.pageVectorNOW = new List<GroupPoint>();
		int num2 = (int)((mWorkD.cal.pan.dbHeight - mWorkD.cal.pan.dbThickBot + h) / h);
		double num3 = 0.0;
		if (num2 > 0)
		{
			num3 = mWorkD.cal.pan.dbWidth / (double)num2;
		}
		bool union = true;
		double num4 = 0.0;
		if (mWorkD.cal.pan.bLineSide)
		{
			num4 = 0.0;
		}
		else
		{
			int num5 = 0;
			if (mWorkD.cal.pan.dbThickBot > 0.01)
			{
				num5 = (int)((mWorkD.cal.pan.dbThickBot + h) / h);
			}
			num4 = ((n >= num5) ? (0.0 - num3 * (double)(n - num5)) : 0.0);
		}
		if (Math.Abs(num4) < 0.001)
		{
			copyPoint(wd, workData);
		}
		else
		{
			extraPoint(sw, wd, num4, union, workData);
			printfAll_NOT_CCW(workData);
			printfAll_Y_DEC(workData, n, h);
		}
		fillLineSeparateExtruder(sw, mWorkDG, n, 2);
		if (n == 0)
		{
			mWorkD.cur.iSpeedWork = mWorkD.pri.pri.iSpeedFirstLayer;
		}
		else
		{
			mWorkD.cur.iSpeedWork = mWorkD.cal.pan.iSpeed;
		}
		bool[] array = new bool[8];
		for (int i = 0; i < 8; i++)
		{
			array[i] = true;
		}
		double num6 = mWorkD.cur.dbPosCur[0];
		double num7 = mWorkD.cur.dbPosCur[1];
		double num8 = 0.0;
		double num9 = 0.0;
		double num10 = 0.0;
		double num11 = 0.0;
		double num12 = 0.0;
		double num13 = 10.0;
		int count = workData.pageVectorNOW.Count;
		if (count <= 0)
		{
			return false;
		}
		for (int i = 0; i < count; i++)
		{
			num8 = num6;
			num9 = num7;
			num6 = workData.pageVectorNOW[i].Points[0].X;
			num7 = workData.pageVectorNOW[i].Points[0].Y;
			if (array[mWorkD.cur.iGlueNo])
			{
				num12 = Math.Sqrt((num6 - num8) * (num6 - num8) + (num7 - num9) * (num7 - num9));
				num13 = 10.0;
				if (num12 > num13)
				{
					num12 = num13 / num12;
					num10 = num8 + num12 * (num6 - num8);
					num11 = num9 + num12 * (num7 - num9);
				}
				else
				{
					num10 = num8 + num13;
					num11 = num9 + num13;
				}
				mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] -= mWorkD.pri.glu.dbDisGlueBack;
				sw.WriteLine("G1 F" + mWorkD.pri.pri.iSpeedGlueBack + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
				sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + (mWorkD.cal.let.dbHeightLayer * (double)(n + 1) + mWorkD.pri.pri.dbHeightIdleSta));
				sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + (mWorkD.cal.let.dbHeightLayer * (double)(n + 1) + mWorkD.pri.pri.dbHeightIdle));
				writeGcode_G00(sw, num6, num7);
				sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " X" + num6 + " Y" + num7 + " Z" + mWorkD.cal.let.dbHeightLayer * (double)(n + 1));
				mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += mWorkD.pri.glu.dbDisGlueBack;
				sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " X" + num6 + " Y" + num7);
				sw.WriteLine("G1 F" + mWorkD.pri.pri.iSpeedGlueAhead + " X" + num6 + " Y" + num7 + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
				num12 = Math.Sqrt((num6 - num8) * (num6 - num8) + (num7 - num9) * (num7 - num9));
				double num14 = mWorkD.pri.glu.dbCompensateNear[mWorkD.cur.iGlueNo];
				int num15 = (int)(num12 / mWorkD.pri.glu.dbCompensateDis[mWorkD.cur.iGlueNo]);
				num14 += mWorkD.pri.glu.dbCompensateFar[mWorkD.cur.iGlueNo] * (double)num15;
				mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += num14;
				sw.WriteLine("G1 F" + mWorkD.pri.pri.iSpeedGlueAhead + " Z" + mWorkD.cal.let.dbHeightLayer * (double)(n + 1) + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
			}
			else
			{
				sw.WriteLine(";start printf");
				sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " X" + num6 + " Y" + num7);
				sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + (mWorkD.cal.let.dbHeightLayer * (double)(n + 1) + mWorkD.pri.pri.dbHeightIdle));
				sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " X" + num6 + " Y" + num7);
				sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + mWorkD.cal.let.dbHeightLayer * (double)(n + 1));
			}
			sw.WriteLine("G1 F" + mWorkD.cur.iSpeedWork + " X" + num6 + " Y" + num7);
			int count2 = workData.pageVectorNOW[i].Points.Count;
			int countEarlyOff = getCountEarlyOff(workData, i);
			for (int j = 1; j < count2; j++)
			{
				num8 = num6;
				num9 = num7;
				num6 = workData.pageVectorNOW[i].Points[j].X;
				num7 = workData.pageVectorNOW[i].Points[j].Y;
				mWorkD.cur.dbPosCur[0] = num6;
				mWorkD.cur.dbPosCur[1] = num7;
				num12 = Math.Sqrt((num6 - num8) * (num6 - num8) + (num7 - num9) * (num7 - num9));
				if (!(Math.Abs(num12) < 0.001))
				{
					double num16 = mWorkD.cur.iSpeedWork;
					double num17 = mWorkD.pri.pri.iSpeedGlueAhead;
					double dbGlueWidth = mWorkD.cal.pan.dbGlueWidth;
					if (j < countEarlyOff)
					{
						mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += getCurGlueDistance(mWorkD.cur.iSpeedWork, num12, dbGlueWidth);
					}
					sw.WriteLine("G1 X" + num6 + " Y" + num7 + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
				}
			}
			array[mWorkD.cur.iGlueNo] = true;
		}
		fillLineSeparateExtruder(sw, mWorkDG, n, 2, start: false);
		return true;
	}

	private void updateCoor(StreamWriter sw, WorkData wd, int n, double h, WorkData wd_new, ref double outCurOffset)
	{
		if (wd_new.pageVectorNOW == null)
		{
			wd_new.pageVectorNOW = new List<GroupPoint>();
		}
		else
		{
			wd_new.pageVectorNOW.Clear();
		}
		for (int i = 0; i < wd.pageVectorNOW.Count; i++)
		{
			GroupPoint groupPoint = new GroupPoint();
			for (int j = 0; j < wd.pageVectorNOW[i].Points.Count; j++)
			{
				cncPoint cncPoint2 = new cncPoint();
				cncPoint2.X = wd.pageVectorNOW[i].Points[j].X;
				cncPoint2.Y = wd.pageVectorNOW[i].Points[j].Y;
				groupPoint.Points.Add(cncPoint2);
			}
			wd_new.pageVectorNOW.Add(groupPoint);
		}
		double dbWidthSide = mWorkD.cal.let.dbWidthSide;
		double dbHeightTop = mWorkD.cal.let.dbHeightTop;
		double dbHeightLow = mWorkD.cal.let.dbHeightLow;
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = mWorkD.cal.let.dbHeightShell - dbHeightTop - dbHeightLow;
		if (num4 > 0.001)
		{
			num2 = Math.Abs(num4 / h) + 1.0;
			num = dbWidthSide / num2;
		}
		int num5 = (int)(dbHeightLow / h) + 1;
		bool union = true;
		double num6 = (double)n * h;
		if (!mWorkD.cal.let.bPrintDir)
		{
			if (num6 <= dbHeightLow)
			{
				num3 = num * num2;
			}
			else
			{
				num5 = (int)(dbHeightLow / h) + 1;
				num3 = ((!(num6 > num4 + dbHeightLow)) ? (num * ((num2 - (double)(n - num5) > 0.0) ? (num2 - (double)(n - num5)) : 0.0)) : 0.0);
			}
		}
		else
		{
			dbHeightTop = mWorkD.cal.let.dbHeightLow;
			dbHeightLow = mWorkD.cal.let.dbHeightTop;
			num5 = (int)(dbHeightLow / h) + 1;
			if (num6 >= dbHeightLow)
			{
				num3 = ((!(num6 > num4 + dbHeightLow)) ? (num * (double)((n - num5 > 0) ? (n - num5) : 0)) : (num * num2));
			}
		}
		if (mWorkD.cal.let.iSideLineSel == 2)
		{
			int index = ((n < mWorkSpecial.pageVectorNOW[1].Points.Count) ? n : (mWorkSpecial.pageVectorNOW[1].Points.Count - 1));
			num3 = ((!mWorkD.cal.let.bPrintDir) ? mWorkSpecial.pageVectorNOW[3].Points[index].X : mWorkSpecial.pageVectorNOW[2].Points[index].X);
		}
		extraPoint(sw, mWorkD, num3, union, wd_new);
		outCurOffset = num3;
		if (mWorkD.cal.let.dbHeightPin > 0.1)
		{
			WorkData workData = new WorkData();
			workData.pageVectorNOW = new List<GroupPoint>();
			for (int i = 0; i < mWorkPin.pageVectorNOW.Count; i++)
			{
				GroupPoint groupPoint = new GroupPoint();
				for (int j = 0; j < mWorkPin.pageVectorNOW[i].Points.Count; j++)
				{
					cncPoint cncPoint2 = new cncPoint();
					cncPoint2.X = mWorkPin.pageVectorNOW[i].Points[j].X;
					cncPoint2.Y = mWorkPin.pageVectorNOW[i].Points[j].Y;
					groupPoint.Points.Add(cncPoint2);
				}
				workData.pageVectorNOW.Add(groupPoint);
			}
			dbWidthSide = mWorkD.cal.let.dbWidthSidePin;
			num2 = Math.Abs(mWorkD.cal.let.dbHeightPin / mWorkD.cal.let.dbHeightLayer) + 1.0;
			num = dbWidthSide / num2;
			num6 = (double)n * h;
			num3 = num * (double)n;
			if (mWorkD.cal.let.bPrintDir)
			{
				num3 = num * ((num2 - (double)n > 0.0) ? (num2 - (double)n) : 0.0);
			}
			if (num6 < mWorkD.cal.let.dbHeightPin)
			{
				extraPoint(sw, mWorkPin, num3, union, workData);
				for (int i = 0; i < workData.pageVectorNOW.Count; i++)
				{
					GroupPoint groupPoint = new GroupPoint();
					for (int j = 0; j < workData.pageVectorNOW[i].Points.Count; j++)
					{
						cncPoint cncPoint2 = new cncPoint();
						cncPoint2.X = workData.pageVectorNOW[i].Points[j].X;
						cncPoint2.Y = workData.pageVectorNOW[i].Points[j].Y;
						groupPoint.Points.Add(cncPoint2);
					}
					wd_new.pageVectorNOW.Add(groupPoint);
				}
			}
		}
		judgeWordDirectToRect(wd_new);
		connectWordProcess(sw, mWorkD, mWorkRect, wd_new, n, h);
	}

	private void separateWorkPoint(StreamWriter sw, WorkData wd)
	{
		for (int i = 0; i < wd.pageVectorNOW.Count; i++)
		{
			if (!wd.pageVectorNOW[i].Selected)
			{
				continue;
			}
			GroupPoint groupPoint = new GroupPoint();
			for (int j = 0; j < wd.pageVectorNOW[i].Points.Count - 1; j++)
			{
				cncPoint cncPoint2 = new cncPoint();
				cncPoint cncPoint3 = new cncPoint();
				cncPoint cncPoint4 = new cncPoint();
				cncPoint2.X = wd.pageVectorNOW[i].Points[(j == 0) ? (wd.pageVectorNOW[i].Points.Count - 2) : (j - 1)].X;
				cncPoint2.Y = wd.pageVectorNOW[i].Points[(j == 0) ? (wd.pageVectorNOW[i].Points.Count - 2) : (j - 1)].Y;
				cncPoint3.X = wd.pageVectorNOW[i].Points[j].X;
				cncPoint3.Y = wd.pageVectorNOW[i].Points[j].Y;
				cncPoint4.X = wd.pageVectorNOW[i].Points[j + 1].X;
				cncPoint4.Y = wd.pageVectorNOW[i].Points[j + 1].Y;
				double angle = getAngle(cncPoint2, cncPoint3);
				double angle2 = getAngle(cncPoint3, cncPoint4);
				float value = (float)((angle2 - angle) * 180.0 / 3.1415926);
				if ((double)Math.Abs(value) > 0.01)
				{
					groupPoint.Points.Add(cncPoint3);
					mLog.WriteLog("rect fr=" + value, " ");
				}
			}
			cncPoint cncPoint5 = new cncPoint();
			cncPoint5.X = groupPoint.Points[0].X;
			cncPoint5.Y = groupPoint.Points[0].Y;
			groupPoint.Points.Add(cncPoint5);
			mLog.WriteLog("mG.Points.Count=" + groupPoint.Points.Count, "  wd.pageVectorNOW[k1].Points.Count= " + wd.pageVectorNOW[i].Points.Count);
			for (int k = 0; k < groupPoint.Points.Count; k++)
			{
				mLog.WriteLog("x0=" + groupPoint.Points[k].X, " y0=" + groupPoint.Points[k].Y);
			}
			if (groupPoint.Points.Count >= 5 && groupPoint.Points.Count <= wd.pageVectorNOW[i].Points.Count)
			{
				for (int k = 0; k < 5; k++)
				{
					wd.pageVectorNOW[i].Points[k].X = groupPoint.Points[k].X;
					wd.pageVectorNOW[i].Points[k].Y = groupPoint.Points[k].Y;
				}
				for (int k = wd.pageVectorNOW[i].Points.Count; k > 5; k--)
				{
					wd.pageVectorNOW[i].Points.RemoveAt(k - 1);
				}
			}
		}
		if (mWorkD.pageVectorNOW == null)
		{
			mWorkD.pageVectorNOW = new List<GroupPoint>();
		}
		else
		{
			mWorkD.pageVectorNOW.Clear();
		}
		if (mWorkRect.pageVectorNOW == null)
		{
			mWorkRect.pageVectorNOW = new List<GroupPoint>();
		}
		else
		{
			mWorkRect.pageVectorNOW.Clear();
		}
		if (mWorkRectSupport.pageVectorNOW == null)
		{
			mWorkRectSupport.pageVectorNOW = new List<GroupPoint>();
		}
		else
		{
			mWorkRectSupport.pageVectorNOW.Clear();
		}
		if (mWorkPin.pageVectorNOW == null)
		{
			mWorkPin.pageVectorNOW = new List<GroupPoint>();
		}
		else
		{
			mWorkPin.pageVectorNOW.Clear();
		}
		if (mWorkFrame.pageVectorNOW == null)
		{
			mWorkFrame.pageVectorNOW = new List<GroupPoint>();
		}
		else
		{
			mWorkFrame.pageVectorNOW.Clear();
		}
		for (int i = 0; i < wd.pageVectorNOW.Count; i++)
		{
			if (!wd.pageVectorNOW[i].Selected)
			{
				GroupPoint groupPoint = new GroupPoint();
				for (int j = 0; j < wd.pageVectorNOW[i].Points.Count; j++)
				{
					cncPoint cncPoint6 = new cncPoint();
					cncPoint6.X = wd.pageVectorNOW[i].Points[j].X;
					cncPoint6.Y = wd.pageVectorNOW[i].Points[j].Y;
					groupPoint.Points.Add(cncPoint6);
				}
				if (mWorkD.cal.let.dbHeightPin > 0.1 && wd.pageVectorNOW[i].IndividualPoints)
				{
					mWorkPin.pageVectorNOW.Add(groupPoint);
				}
				else
				{
					mWorkD.pageVectorNOW.Add(groupPoint);
				}
				if (!wd.pageVectorNOW[i].IndividualPoints)
				{
					mWorkFrame.pageVectorNOW.Add(groupPoint);
				}
			}
			else if (mWorkD.cal.con.bUsed)
			{
				if (IsCCW(wd.pageVectorNOW[i]))
				{
					reverseWorkPoint(wd, i);
					mLog.WriteLog("连襟方框 " + i, "  是逆向，重新修改为顺向 ");
				}
				judgeWidthToRect(wd.pageVectorNOW[i]);
				GroupPoint groupPoint2 = new GroupPoint();
				for (int j = 0; j < wd.pageVectorNOW[i].Points.Count; j++)
				{
					cncPoint cncPoint2 = new cncPoint();
					cncPoint2.X = wd.pageVectorNOW[i].Points[j].X;
					cncPoint2.Y = wd.pageVectorNOW[i].Points[j].Y;
					groupPoint2.Points.Add(cncPoint2);
				}
				mWorkRect.pageVectorNOW.Add(groupPoint2);
				mLog.WriteLog("RectSupport=" + mWorkRect.pageVectorNOW.Count, " ");
				GroupPoint groupPoint3 = new GroupPoint();
				for (int j = 0; j < wd.pageVectorNOW[i].Points.Count; j++)
				{
					cncPoint cncPoint3 = new cncPoint();
					cncPoint3.X = wd.pageVectorNOW[i].Points[j].X;
					cncPoint3.Y = wd.pageVectorNOW[i].Points[j].Y;
					groupPoint3.Points.Add(cncPoint3);
					mLog.WriteLog("x=" + cncPoint3.X, " y=" + cncPoint3.Y);
				}
				mWorkRectSupport.pageVectorNOW.Add(groupPoint3);
			}
		}
		calculateRectSupport(sw);
	}

	private bool IsCCW(WorkData wd)
	{
		bool[] array = new bool[1000];
		for (int i = 0; i < 1000; i++)
		{
			array[i] = false;
		}
		for (int j = 0; j < wd.pageVectorNOW.Count; j++)
		{
			if (wd.pageVectorNOW[j].Selected)
			{
				continue;
			}
			int count = wd.pageVectorNOW[j].Points.Count;
			int num = 0;
			cncPoint cncPoint2 = new cncPoint();
			cncPoint cncPoint3 = new cncPoint();
			cncPoint cncPoint4 = new cncPoint();
			cncPoint2.X = wd.pageVectorNOW[j].Points[0].X;
			for (int k = 1; k < count - 1; k++)
			{
				if (cncPoint2.X > wd.pageVectorNOW[j].Points[k].X)
				{
					num = k;
					cncPoint2.X = wd.pageVectorNOW[j].Points[k].X;
				}
			}
			int num2 = num - 1;
			if (num2 < 0)
			{
				num2 = count - 2;
			}
			int num3 = num + 1;
			if (num3 >= count)
			{
				num3 = 1;
			}
			double num4 = wd.pageVectorNOW[j].Points[num].X - wd.pageVectorNOW[j].Points[num2].X;
			double num5 = wd.pageVectorNOW[j].Points[num].Y - wd.pageVectorNOW[j].Points[num2].Y;
			double num6 = wd.pageVectorNOW[j].Points[num3].X - wd.pageVectorNOW[j].Points[num].X;
			double num7 = wd.pageVectorNOW[j].Points[num3].Y - wd.pageVectorNOW[j].Points[num].Y;
			double num8 = num4 * num7 - num6 * num5;
			if (Math.Abs(num8) < 1E-06)
			{
				if (wd.pageVectorNOW[j].Points[num2].Y > wd.pageVectorNOW[j].Points[num3].Y)
				{
					array[j] = true;
				}
				else
				{
					array[j] = false;
				}
			}
			else if (num8 > 0.0)
			{
				array[j] = true;
			}
			else
			{
				array[j] = false;
			}
		}
		return false;
	}

	private bool IsCCW(GroupPoint mG)
	{
		bool flag = false;
		int count = mG.Points.Count;
		int num = 0;
		if (count < 3)
		{
			mLog.WriteLog("IsCCW n<3", "");
			return false;
		}
		cncPoint cncPoint2 = new cncPoint();
		cncPoint cncPoint3 = new cncPoint();
		cncPoint cncPoint4 = new cncPoint();
		cncPoint2.X = mG.Points[0].X;
		for (int i = 1; i < count - 1; i++)
		{
			if (cncPoint2.X > mG.Points[i].X)
			{
				num = i;
				cncPoint2.X = mG.Points[i].X;
			}
		}
		int num2 = num - 1;
		if (num2 < 0)
		{
			num2 = count - 2;
		}
		int num3 = num + 1;
		if (num3 >= count)
		{
			num3 = 1;
		}
		cncPoint3.X = mG.Points[num2].X;
		cncPoint3.Y = mG.Points[num2].Y;
		cncPoint2.X = mG.Points[num].X;
		cncPoint2.Y = mG.Points[num].Y;
		cncPoint4.X = mG.Points[num3].X;
		cncPoint4.Y = mG.Points[num3].Y;
		double num4 = mG.Points[num].X - mG.Points[num2].X;
		double num5 = mG.Points[num].Y - mG.Points[num2].Y;
		double num6 = mG.Points[num3].X - mG.Points[num].X;
		double num7 = mG.Points[num3].Y - mG.Points[num].Y;
		double num8 = num4 * num7 - num6 * num5;
		return (Math.Abs(num8) < 1E-06) ? ((mG.Points[num2].Y > mG.Points[num3].Y) ? true : false) : (num8 > 0.0);
	}

	private void judgeWidthToRect(GroupPoint mG)
	{
		if (mG.Points.Count < 5)
		{
			MessageBox.Show("连襟方框计算不够5个点");
			return;
		}
		cncPoint cncPoint2 = new cncPoint();
		cncPoint cncPoint3 = new cncPoint();
		cncPoint cncPoint4 = new cncPoint();
		cncPoint2.X = mG.Points[0].X;
		cncPoint2.Y = mG.Points[0].Y;
		cncPoint3.X = mG.Points[3].X;
		cncPoint3.Y = mG.Points[3].Y;
		cncPoint4.X = mG.Points[1].X;
		cncPoint4.Y = mG.Points[1].Y;
		double num = Math.Sqrt((cncPoint3.X - cncPoint2.X) * (cncPoint3.X - cncPoint2.X) + (cncPoint3.Y - cncPoint2.Y) * (cncPoint3.Y - cncPoint2.Y));
		double num2 = Math.Abs(mWorkD.cal.con.dbWidth);
		if (Math.Abs(num - num2) > 0.01)
		{
			int num3 = mG.Points.Count - 1;
			for (int i = 0; i < num3; i++)
			{
				mG.Points[i].X = mG.Points[i + 1].X;
				mG.Points[i].Y = mG.Points[i + 1].Y;
			}
			mG.Points[num3].X = mG.Points[0].X;
			mG.Points[num3].Y = mG.Points[0].Y;
			double num4 = Math.Sqrt((cncPoint4.X - cncPoint2.X) * (cncPoint4.X - cncPoint2.X) + (cncPoint4.Y - cncPoint2.Y) * (cncPoint4.Y - cncPoint2.Y));
			if (Math.Abs(num4 - num2) > 0.01)
			{
				mLog.WriteLog("long = " + num, "width = " + num4);
				MessageBox.Show("连襟宽度设置与实际不匹配,请重新设置");
			}
		}
	}

	private void judgeDirToRect(WorkData wd)
	{
		for (int i = 0; i < mWorkRect.pageVectorNOW.Count; i++)
		{
			bool flag = false;
			cncPoint cncPoint2 = new cncPoint();
			cncPoint cncPoint3 = new cncPoint();
			cncPoint2.X = mWorkRect.pageVectorNOW[i].Points[0].X;
			cncPoint2.Y = mWorkRect.pageVectorNOW[i].Points[0].Y;
			cncPoint3.X = mWorkRect.pageVectorNOW[i].Points[2].X;
			cncPoint3.Y = mWorkRect.pageVectorNOW[i].Points[2].Y;
			for (int j = 0; j < wd.pageVectorNOW.Count; j++)
			{
				if (IsPointInsideShape(cncPoint2, wd.pageVectorNOW[j]))
				{
					if (IsCCW(wd.pageVectorNOW[j]))
					{
						reverseWorkPoint(wd, j);
						mLog.WriteLog("与连襟方框 " + i, "  相连的字框1是逆向，重新修改为顺向 ");
					}
					break;
				}
			}
			for (int j = 0; j < wd.pageVectorNOW.Count; j++)
			{
				if (IsPointInsideShape(cncPoint3, wd.pageVectorNOW[j]))
				{
					if (IsCCW(wd.pageVectorNOW[j]))
					{
						reverseWorkPoint(wd, j);
						mLog.WriteLog("与连襟方框 " + i, "  相连的字框2是逆向，重新修改为顺向 ");
					}
					break;
				}
			}
		}
	}

	private void judgeWordDirectToRect(WorkData wd)
	{
		for (int i = 0; i < mWorkRect.pageVectorNOW.Count; i++)
		{
			bool[] array = new bool[2] { false, false };
			int num = 0;
			int[] array2 = new int[2] { -1, -1 };
			cncPoint cncPoint2 = new cncPoint();
			cncPoint cncPoint3 = new cncPoint();
			cncPoint pIntersect = new cncPoint();
			cncPoint cncPoint4 = new cncPoint();
			cncPoint2.X = mWorkRect.pageVectorNOW[i].Points[0].X;
			cncPoint2.Y = mWorkRect.pageVectorNOW[i].Points[0].Y;
			cncPoint3.X = mWorkRect.pageVectorNOW[i].Points[1].X;
			cncPoint3.Y = mWorkRect.pageVectorNOW[i].Points[1].Y;
			for (int j = 0; j < wd.pageVectorNOW.Count; j++)
			{
				bool flag = IsCCW(wd.pageVectorNOW[j]);
				for (int k = 0; k < wd.pageVectorNOW[j].Points.Count - 1; k++)
				{
					cncPoint cncPoint5 = new cncPoint();
					cncPoint cncPoint6 = new cncPoint();
					cncPoint5.X = wd.pageVectorNOW[j].Points[k].X;
					cncPoint5.Y = wd.pageVectorNOW[j].Points[k].Y;
					cncPoint6.X = wd.pageVectorNOW[j].Points[k + 1].X;
					cncPoint6.Y = wd.pageVectorNOW[j].Points[k + 1].Y;
					array[num] = IsLineIntersect(cncPoint2, cncPoint3, cncPoint5, cncPoint6, ref pIntersect);
					if (array[num])
					{
						array2[num] = j;
						num++;
						break;
					}
				}
				if (num >= 2)
				{
					break;
				}
			}
			if (num < 2)
			{
				mLog.WriteLog("与连襟方框 " + i, "  不相连，或者寻找出错");
				continue;
			}
			cncPoint4.X = (mWorkRect.pageVectorNOW[i].Points[0].X + mWorkRect.pageVectorNOW[i].Points[2].X) / 2.0;
			cncPoint4.Y = (mWorkRect.pageVectorNOW[i].Points[0].Y + mWorkRect.pageVectorNOW[i].Points[2].Y) / 2.0;
			array[0] = IsPointInsideShape(cncPoint4, wd.pageVectorNOW[array2[0]]);
			array[1] = IsPointInsideShape(cncPoint4, wd.pageVectorNOW[array2[1]]);
			if (!array[0] && !array[1])
			{
				mLog.WriteLog("与连襟方框 " + i, "  相连的是一字框二字框");
				if (IsCCW(wd.pageVectorNOW[array2[0]]))
				{
					reverseWorkPoint(wd, array2[0]);
					mLog.WriteLog("与连襟方框 " + i, "  相连的字框1是逆向，重新修改为顺向 ");
				}
				if (IsCCW(wd.pageVectorNOW[array2[1]]))
				{
					reverseWorkPoint(wd, array2[1]);
					mLog.WriteLog("与连襟方框 " + i, "  相连的字框2是逆向，重新修改为顺向 ");
				}
			}
			else if (array[0] && !array[1])
			{
				mLog.WriteLog("与连襟方框 " + i, "  相连的是一字框二字芯");
				if (!IsCCW(wd.pageVectorNOW[array2[0]]))
				{
					reverseWorkPoint(wd, array2[0]);
					mLog.WriteLog("与连襟方框 " + i, "  相连的字框1是顺向，重新修改为逆向 ");
				}
				if (IsCCW(wd.pageVectorNOW[array2[1]]))
				{
					reverseWorkPoint(wd, array2[1]);
					mLog.WriteLog("与连襟方框 " + i, "  相连的字芯2是逆向，重新修改为顺向 ");
				}
			}
			else if (!array[0] && array[1])
			{
				mLog.WriteLog("与连襟方框 " + i, "  相连的是一字芯二字框");
				if (IsCCW(wd.pageVectorNOW[array2[0]]))
				{
					reverseWorkPoint(wd, array2[0]);
					mLog.WriteLog("与连襟方框 " + i, "  相连的字芯1是逆向，重新修改为顺向 ");
				}
				if (!IsCCW(wd.pageVectorNOW[array2[1]]))
				{
					reverseWorkPoint(wd, array2[1]);
					mLog.WriteLog("与连襟方框 " + i, "  相连的字框2是顺向，重新修改为逆向 ");
				}
			}
		}
	}

	private bool IsLineIntersect(cncPoint a, cncPoint b, cncPoint c, cncPoint d, ref cncPoint pIntersect)
	{
		double num = (a.X - c.X) * (b.Y - c.Y) - (a.Y - c.Y) * (b.X - c.X);
		double num2 = (a.X - d.X) * (b.Y - d.Y) - (a.Y - d.Y) * (b.X - d.X);
		if (num * num2 >= 0.0)
		{
			return false;
		}
		double num3 = (c.X - a.X) * (d.Y - a.Y) - (c.Y - a.Y) * (d.X - a.X);
		double num4 = num3 + num - num2;
		if (num3 * num4 >= 0.0)
		{
			return false;
		}
		double num5 = num3 / (num2 - num);
		double num6 = num5 * (b.X - a.X);
		double num7 = num5 * (b.Y - a.Y);
		pIntersect.X = a.X + num6;
		pIntersect.Y = a.Y + num7;
		return true;
	}

	private void judgeWordDataPin(WorkData wd)
	{
		int[] array = new int[1000];
		for (int i = 0; i < 1000; i++)
		{
			array[i] = 0;
		}
		for (int j = 0; j < wd.pageVectorNOW.Count; j++)
		{
			for (int k = 0; k < wd.pageVectorNOW.Count; k++)
			{
				if (j == k || wd.pageVectorNOW[j].Selected)
				{
					continue;
				}
				bool flag = false;
				for (int l = 0; l < wd.pageVectorNOW[j].Points.Count; l++)
				{
					cncPoint cncPoint2 = new cncPoint();
					cncPoint2.X = wd.pageVectorNOW[j].Points[l].X;
					cncPoint2.Y = wd.pageVectorNOW[j].Points[l].Y;
					flag = IsPointInsideShape(cncPoint2, wd.pageVectorNOW[k]);
					if (!flag)
					{
						break;
					}
				}
				if (flag)
				{
					array[j]++;
				}
			}
			if (wd.pageVectorNOW[j].Selected)
			{
				continue;
			}
			if (array[j] % 2 == 1)
			{
				wd.pageVectorNOW[j].IndividualPoints = true;
				if (!IsCCW(wd.pageVectorNOW[j]))
				{
					reverseWorkPoint(wd, j);
				}
			}
			else
			{
				wd.pageVectorNOW[j].IndividualPoints = false;
				if (IsCCW(wd.pageVectorNOW[j]))
				{
					reverseWorkPoint(wd, j);
				}
			}
		}
	}

	private void calculateRectSupport(StreamWriter sw)
	{
		if (!mWorkD.cal.con.bType && !mWorkD.cal.let.bPrintDir)
		{
			return;
		}
		for (int i = 0; i < mWorkRectSupport.pageVectorNOW.Count; i++)
		{
			bool[] array = new bool[2] { false, false };
			bool[] array2 = new bool[2] { false, false };
			int num = 0;
			int[] array3 = new int[2] { -1, -1 };
			cncPoint cncPoint2 = new cncPoint();
			cncPoint cncPoint3 = new cncPoint();
			cncPoint pIntersect = new cncPoint();
			cncPoint cncPoint4 = new cncPoint();
			cncPoint2.X = mWorkRectSupport.pageVectorNOW[i].Points[0].X;
			cncPoint2.Y = mWorkRectSupport.pageVectorNOW[i].Points[0].Y;
			cncPoint3.X = mWorkRectSupport.pageVectorNOW[i].Points[1].X;
			cncPoint3.Y = mWorkRectSupport.pageVectorNOW[i].Points[1].Y;
			for (int j = 0; j < mWorkDG.pageVectorNOW.Count; j++)
			{
				for (int k = 0; k < mWorkDG.pageVectorNOW[j].Points.Count - 1; k++)
				{
					cncPoint cncPoint5 = new cncPoint();
					cncPoint cncPoint6 = new cncPoint();
					cncPoint5.X = mWorkDG.pageVectorNOW[j].Points[k].X;
					cncPoint5.Y = mWorkDG.pageVectorNOW[j].Points[k].Y;
					cncPoint6.X = mWorkDG.pageVectorNOW[j].Points[k + 1].X;
					cncPoint6.Y = mWorkDG.pageVectorNOW[j].Points[k + 1].Y;
					array2[num] = IsLineIntersect(cncPoint2, cncPoint3, cncPoint5, cncPoint6, ref pIntersect);
					if (array2[num])
					{
						array3[num] = j;
						num++;
						break;
					}
				}
				if (num >= 2)
				{
					break;
				}
			}
			if (num < 1)
			{
				MessageBox.Show("连襟支撑找相连的方框寻找出错");
			}
			else if (num == 1)
			{
				cncPoint4.X = (mWorkRectSupport.pageVectorNOW[i].Points[0].X + mWorkRectSupport.pageVectorNOW[i].Points[2].X) / 2.0;
				cncPoint4.Y = (mWorkRectSupport.pageVectorNOW[i].Points[0].Y + mWorkRectSupport.pageVectorNOW[i].Points[2].Y) / 2.0;
				array[0] = IsPointInsideShape(cncPoint4, mWorkDG.pageVectorNOW[array3[0]]);
				array3[1] = array3[0];
				array[1] = array[0];
			}
			else
			{
				cncPoint4.X = (mWorkRectSupport.pageVectorNOW[i].Points[0].X + mWorkRectSupport.pageVectorNOW[i].Points[2].X) / 2.0;
				cncPoint4.Y = (mWorkRectSupport.pageVectorNOW[i].Points[0].Y + mWorkRectSupport.pageVectorNOW[i].Points[2].Y) / 2.0;
				array[0] = IsPointInsideShape(cncPoint4, mWorkDG.pageVectorNOW[array3[0]]);
				array[1] = IsPointInsideShape(cncPoint4, mWorkDG.pageVectorNOW[array3[1]]);
			}
			double num2 = 1.0;
			cncPoint cncPoint7 = new cncPoint();
			cncPoint cncPoint8 = new cncPoint();
			cncPoint cncPoint9 = new cncPoint();
			cncPoint cncPoint10 = new cncPoint();
			cncPoint7.X = mWorkRectSupport.pageVectorNOW[i].Points[0].X;
			cncPoint7.Y = mWorkRectSupport.pageVectorNOW[i].Points[0].Y;
			cncPoint8.X = mWorkRectSupport.pageVectorNOW[i].Points[1].X;
			cncPoint8.Y = mWorkRectSupport.pageVectorNOW[i].Points[1].Y;
			cncPoint9.X = mWorkRectSupport.pageVectorNOW[i].Points[2].X;
			cncPoint9.Y = mWorkRectSupport.pageVectorNOW[i].Points[2].Y;
			cncPoint10.X = mWorkRectSupport.pageVectorNOW[i].Points[3].X;
			cncPoint10.Y = mWorkRectSupport.pageVectorNOW[i].Points[3].Y;
			bool[] array4 = new bool[8];
			for (int j = 0; j < 8; j++)
			{
				array4[j] = true;
			}
			bool flag = false;
			bool flag2 = false;
			int num3 = 0;
			double num4 = cncPoint8.X - cncPoint7.X;
			double num5 = cncPoint8.Y - cncPoint7.Y;
			double num6 = Math.Sqrt(num4 * num4 + num5 * num5) / num2;
			double num7 = num4 / num6;
			double num8 = num5 / num6;
			double num9 = cncPoint10.X - cncPoint9.X;
			double num10 = cncPoint10.Y - cncPoint9.Y;
			double num11 = Math.Sqrt(num9 * num9 + num10 * num10) / num2;
			double num12 = num9 / num11;
			double num13 = num10 / num11;
			do
			{
				bool flag3 = true;
				cncPoint7.X += num7;
				cncPoint7.Y += num8;
				cncPoint8.X -= num7;
				cncPoint8.Y -= num8;
				cncPoint9.X += num12;
				cncPoint9.Y += num13;
				cncPoint10.X -= num12;
				cncPoint10.Y -= num13;
				array4[0] = IsPointInsideShape(cncPoint7, mWorkDG.pageVectorNOW[array3[0]]);
				array4[1] = IsPointInsideShape(cncPoint8, mWorkDG.pageVectorNOW[array3[0]]);
				array4[2] = IsPointInsideShape(cncPoint9, mWorkDG.pageVectorNOW[array3[0]]);
				array4[3] = IsPointInsideShape(cncPoint10, mWorkDG.pageVectorNOW[array3[0]]);
				array4[4] = IsPointInsideShape(cncPoint7, mWorkDG.pageVectorNOW[array3[1]]);
				array4[5] = IsPointInsideShape(cncPoint8, mWorkDG.pageVectorNOW[array3[1]]);
				array4[6] = IsPointInsideShape(cncPoint9, mWorkDG.pageVectorNOW[array3[1]]);
				array4[7] = IsPointInsideShape(cncPoint10, mWorkDG.pageVectorNOW[array3[1]]);
				if (array[0])
				{
					if (array4[0] && array4[1] && array4[2] && array4[3])
					{
						flag = true;
					}
				}
				else if (!array4[0] && !array4[1] && !array4[2] && !array4[3])
				{
					flag = true;
				}
				if (array[1])
				{
					if (array4[4] && array4[5] && array4[6] && array4[7])
					{
						flag2 = true;
					}
				}
				else if (!array4[4] && !array4[5] && !array4[6] && !array4[7])
				{
					flag2 = true;
				}
				num3++;
				if ((double)num3 > num6 || (double)num3 > num11)
				{
					MessageBox.Show("连襟支撑方框寻找出错");
					break;
				}
			}
			while (!flag || !flag2);
			if (!flag || !flag2)
			{
				continue;
			}
			num3 = 0;
			flag = true;
			flag2 = true;
			while (true)
			{
				bool flag3 = true;
				cncPoint7.X -= num7;
				cncPoint7.Y -= num8;
				cncPoint10.X += num12;
				cncPoint10.Y += num13;
				array4[0] = IsPointInsideShape(cncPoint7, mWorkDG.pageVectorNOW[array3[0]]);
				array4[1] = IsPointInsideShape(cncPoint8, mWorkDG.pageVectorNOW[array3[0]]);
				array4[2] = IsPointInsideShape(cncPoint9, mWorkDG.pageVectorNOW[array3[0]]);
				array4[3] = IsPointInsideShape(cncPoint10, mWorkDG.pageVectorNOW[array3[0]]);
				array4[4] = IsPointInsideShape(cncPoint7, mWorkDG.pageVectorNOW[array3[1]]);
				array4[5] = IsPointInsideShape(cncPoint8, mWorkDG.pageVectorNOW[array3[1]]);
				array4[6] = IsPointInsideShape(cncPoint9, mWorkDG.pageVectorNOW[array3[1]]);
				array4[7] = IsPointInsideShape(cncPoint10, mWorkDG.pageVectorNOW[array3[1]]);
				if (array[0])
				{
					if (!array4[0] || !array4[1] || !array4[2] || !array4[3])
					{
						flag = false;
					}
				}
				else if (array4[0] || array4[1] || array4[2] || array4[3])
				{
					flag = false;
				}
				if (array[1])
				{
					if (!array4[4] || !array4[5] || !array4[6] || !array4[7])
					{
						flag2 = false;
					}
				}
				else if (array4[4] || array4[5] || array4[6] || array4[7])
				{
					flag2 = false;
				}
				num3++;
				if ((double)num3 > num6 || (double)num3 > num11)
				{
					MessageBox.Show("连襟支撑方框寻找出错1");
					break;
				}
				if (!flag || !flag2)
				{
					cncPoint7.X += num7;
					cncPoint7.Y += num8;
					cncPoint10.X -= num12;
					cncPoint10.Y -= num13;
					break;
				}
			}
			num3 = 0;
			flag = true;
			flag2 = true;
			while (true)
			{
				bool flag3 = true;
				cncPoint8.X += num7;
				cncPoint8.Y += num8;
				cncPoint9.X -= num12;
				cncPoint9.Y -= num13;
				array4[0] = IsPointInsideShape(cncPoint7, mWorkDG.pageVectorNOW[array3[0]]);
				array4[1] = IsPointInsideShape(cncPoint8, mWorkDG.pageVectorNOW[array3[0]]);
				array4[2] = IsPointInsideShape(cncPoint9, mWorkDG.pageVectorNOW[array3[0]]);
				array4[3] = IsPointInsideShape(cncPoint10, mWorkDG.pageVectorNOW[array3[0]]);
				array4[4] = IsPointInsideShape(cncPoint7, mWorkDG.pageVectorNOW[array3[1]]);
				array4[5] = IsPointInsideShape(cncPoint8, mWorkDG.pageVectorNOW[array3[1]]);
				array4[6] = IsPointInsideShape(cncPoint9, mWorkDG.pageVectorNOW[array3[1]]);
				array4[7] = IsPointInsideShape(cncPoint10, mWorkDG.pageVectorNOW[array3[1]]);
				if (array[0])
				{
					if (!array4[0] || !array4[1] || !array4[2] || !array4[3])
					{
						flag = false;
					}
				}
				else if (array4[0] || array4[1] || array4[2] || array4[3])
				{
					flag = false;
				}
				if (array[1])
				{
					if (!array4[4] || !array4[5] || !array4[6] || !array4[7])
					{
						flag2 = false;
					}
				}
				else if (array4[4] || array4[5] || array4[6] || array4[7])
				{
					flag2 = false;
				}
				num3++;
				if ((double)num3 > num6 || (double)num3 > num11)
				{
					MessageBox.Show("连襟支撑方框寻找出错2");
					break;
				}
				if (!flag || !flag2)
				{
					cncPoint8.X -= num7;
					cncPoint8.Y -= num8;
					cncPoint9.X += num12;
					cncPoint9.Y += num13;
					break;
				}
			}
			double num14 = 0.0;
			if (mWorkD.cal.let.iThichnessCount > 1)
			{
				num14 += mWorkD.cal.let.dbThichnessOffset * (double)(mWorkD.cal.let.iThichnessCount - 1);
			}
			cncPoint7.X += num7 * mWorkD.cal.con.dbOffsetSupport + num14;
			cncPoint7.Y += num8 * mWorkD.cal.con.dbOffsetSupport + num14;
			cncPoint8.X -= num7 * mWorkD.cal.con.dbOffsetSupport + num14;
			cncPoint8.Y -= num8 * mWorkD.cal.con.dbOffsetSupport + num14;
			cncPoint9.X += num12 * mWorkD.cal.con.dbOffsetSupport + num14;
			cncPoint9.Y += num13 * mWorkD.cal.con.dbOffsetSupport + num14;
			cncPoint10.X -= num12 * mWorkD.cal.con.dbOffsetSupport + num14;
			cncPoint10.Y -= num13 * mWorkD.cal.con.dbOffsetSupport + num14;
			if (!mWorkD.cal.let.bPrintDir)
			{
				cncPoint7.X += num7 * mWorkD.cal.let.dbWidthSide;
				cncPoint7.Y += num8 * mWorkD.cal.let.dbWidthSide;
				cncPoint8.X -= num7 * mWorkD.cal.let.dbWidthSide;
				cncPoint8.Y -= num8 * mWorkD.cal.let.dbWidthSide;
				cncPoint9.X += num12 * mWorkD.cal.let.dbWidthSide;
				cncPoint9.Y += num13 * mWorkD.cal.let.dbWidthSide;
				cncPoint10.X -= num12 * mWorkD.cal.let.dbWidthSide;
				cncPoint10.Y -= num13 * mWorkD.cal.let.dbWidthSide;
			}
			mWorkRectSupport.pageVectorNOW[i].Points[0].X = cncPoint7.X;
			mWorkRectSupport.pageVectorNOW[i].Points[0].Y = cncPoint7.Y;
			mWorkRectSupport.pageVectorNOW[i].Points[1].X = cncPoint8.X;
			mWorkRectSupport.pageVectorNOW[i].Points[1].Y = cncPoint8.Y;
			mWorkRectSupport.pageVectorNOW[i].Points[2].X = cncPoint9.X;
			mWorkRectSupport.pageVectorNOW[i].Points[2].Y = cncPoint9.Y;
			mWorkRectSupport.pageVectorNOW[i].Points[3].X = cncPoint10.X;
			mWorkRectSupport.pageVectorNOW[i].Points[3].Y = cncPoint10.Y;
			mWorkRectSupport.pageVectorNOW[i].Points[4].X = mWorkRectSupport.pageVectorNOW[i].Points[0].X;
			mWorkRectSupport.pageVectorNOW[i].Points[4].Y = mWorkRectSupport.pageVectorNOW[i].Points[0].Y;
		}
	}

	private void calculateRectSupport_1()
	{
		if (!mWorkD.cal.con.bType && !mWorkD.cal.let.bPrintDir)
		{
			return;
		}
		for (int i = 0; i < mWorkRectSupport.pageVectorNOW.Count; i++)
		{
			double num = 1.0;
			cncPoint cncPoint2 = new cncPoint();
			cncPoint cncPoint3 = new cncPoint();
			cncPoint cncPoint4 = new cncPoint();
			cncPoint cncPoint5 = new cncPoint();
			cncPoint2.X = mWorkRectSupport.pageVectorNOW[i].Points[0].X;
			cncPoint2.Y = mWorkRectSupport.pageVectorNOW[i].Points[0].Y;
			cncPoint3.X = mWorkRectSupport.pageVectorNOW[i].Points[1].X;
			cncPoint3.Y = mWorkRectSupport.pageVectorNOW[i].Points[1].Y;
			cncPoint4.X = mWorkRectSupport.pageVectorNOW[i].Points[2].X;
			cncPoint4.Y = mWorkRectSupport.pageVectorNOW[i].Points[2].Y;
			cncPoint5.X = mWorkRectSupport.pageVectorNOW[i].Points[3].X;
			cncPoint5.Y = mWorkRectSupport.pageVectorNOW[i].Points[3].Y;
			bool[] array = new bool[4];
			for (int j = 0; j < 4; j++)
			{
				array[j] = true;
			}
			int num2 = 0;
			double num3 = cncPoint3.X - cncPoint2.X;
			double num4 = cncPoint3.Y - cncPoint2.Y;
			double num5 = Math.Sqrt(num3 * num3 + num4 * num4) / num;
			double num6 = num3 / num5;
			double num7 = num4 / num5;
			double num8 = cncPoint5.X - cncPoint4.X;
			double num9 = cncPoint5.Y - cncPoint4.Y;
			double num10 = Math.Sqrt(num8 * num8 + num9 * num9) / num;
			double num11 = num8 / num10;
			double num12 = num9 / num10;
			do
			{
				bool flag = true;
				cncPoint2.X += num6;
				cncPoint2.Y += num7;
				cncPoint3.X -= num6;
				cncPoint3.Y -= num7;
				cncPoint4.X += num11;
				cncPoint4.Y += num12;
				cncPoint5.X -= num11;
				cncPoint5.Y -= num12;
				for (int j = 0; j < mWorkD.pageVectorNOW.Count; j++)
				{
					array[0] = IsPointInsideShape(cncPoint2, mWorkD.pageVectorNOW[j]);
					array[1] = IsPointInsideShape(cncPoint3, mWorkD.pageVectorNOW[j]);
					array[2] = IsPointInsideShape(cncPoint4, mWorkD.pageVectorNOW[j]);
					array[3] = IsPointInsideShape(cncPoint5, mWorkD.pageVectorNOW[j]);
					if (array[0] || array[1] || array[2] || array[3])
					{
						break;
					}
				}
				if (mWorkD.cal.let.dbHeightPin > 0.1)
				{
					for (int j = 0; j < mWorkPin.pageVectorNOW.Count; j++)
					{
						array[0] = IsPointInsideShape(cncPoint2, mWorkPin.pageVectorNOW[j]);
						array[1] = IsPointInsideShape(cncPoint3, mWorkPin.pageVectorNOW[j]);
						array[2] = IsPointInsideShape(cncPoint4, mWorkPin.pageVectorNOW[j]);
						array[3] = IsPointInsideShape(cncPoint5, mWorkPin.pageVectorNOW[j]);
						if (array[0] || array[1] || array[2] || array[3])
						{
							break;
						}
					}
				}
				num2++;
				if ((double)num2 > num5 || (double)num2 > num10)
				{
					MessageBox.Show("连襟支撑方框寻找出错");
					break;
				}
			}
			while (array[0] || array[1] || array[2] || array[3]);
			if (array[0] || array[1] || array[2] || array[3])
			{
				continue;
			}
			num2 = 0;
			while (true)
			{
				bool flag = true;
				cncPoint2.X -= num6;
				cncPoint2.Y -= num7;
				cncPoint5.X += num11;
				cncPoint5.Y += num12;
				for (int j = 0; j < mWorkD.pageVectorNOW.Count; j++)
				{
					array[0] = IsPointInsideShape(cncPoint2, mWorkD.pageVectorNOW[j]);
					array[1] = IsPointInsideShape(cncPoint3, mWorkD.pageVectorNOW[j]);
					array[2] = IsPointInsideShape(cncPoint4, mWorkD.pageVectorNOW[j]);
					array[3] = IsPointInsideShape(cncPoint5, mWorkD.pageVectorNOW[j]);
					if (array[0] || array[1] || array[2] || array[3])
					{
						break;
					}
				}
				if (mWorkD.cal.let.dbHeightPin > 0.1)
				{
					for (int j = 0; j < mWorkPin.pageVectorNOW.Count; j++)
					{
						array[0] = IsPointInsideShape(cncPoint2, mWorkPin.pageVectorNOW[j]);
						array[1] = IsPointInsideShape(cncPoint3, mWorkPin.pageVectorNOW[j]);
						array[2] = IsPointInsideShape(cncPoint4, mWorkPin.pageVectorNOW[j]);
						array[3] = IsPointInsideShape(cncPoint5, mWorkPin.pageVectorNOW[j]);
						if (array[0] || array[1] || array[2] || array[3])
						{
							break;
						}
					}
				}
				num2++;
				if ((double)num2 > num5 || (double)num2 > num10)
				{
					MessageBox.Show("连襟支撑方框寻找出错1");
					break;
				}
				if (array[0] || array[1] || array[2] || array[3])
				{
					cncPoint2.X += num6;
					cncPoint2.Y += num7;
					cncPoint5.X -= num11;
					cncPoint5.Y -= num12;
					break;
				}
			}
			num2 = 0;
			while (true)
			{
				bool flag = true;
				cncPoint3.X += num6;
				cncPoint3.Y += num7;
				cncPoint4.X -= num11;
				cncPoint4.Y -= num12;
				for (int j = 0; j < mWorkD.pageVectorNOW.Count; j++)
				{
					array[0] = IsPointInsideShape(cncPoint2, mWorkD.pageVectorNOW[j]);
					array[1] = IsPointInsideShape(cncPoint3, mWorkD.pageVectorNOW[j]);
					array[2] = IsPointInsideShape(cncPoint4, mWorkD.pageVectorNOW[j]);
					array[3] = IsPointInsideShape(cncPoint5, mWorkD.pageVectorNOW[j]);
					if (array[0] || array[1] || array[2] || array[3])
					{
						break;
					}
				}
				if (mWorkD.cal.let.dbHeightPin > 0.1)
				{
					for (int j = 0; j < mWorkPin.pageVectorNOW.Count; j++)
					{
						array[0] = IsPointInsideShape(cncPoint2, mWorkPin.pageVectorNOW[j]);
						array[1] = IsPointInsideShape(cncPoint3, mWorkPin.pageVectorNOW[j]);
						array[2] = IsPointInsideShape(cncPoint4, mWorkPin.pageVectorNOW[j]);
						array[3] = IsPointInsideShape(cncPoint5, mWorkPin.pageVectorNOW[j]);
						if (array[0] || array[1] || array[2] || array[3])
						{
							break;
						}
					}
				}
				num2++;
				if ((double)num2 > num5 || (double)num2 > num10)
				{
					MessageBox.Show("连襟支撑方框寻找出错2");
					break;
				}
				if (array[0] || array[1] || array[2] || array[3])
				{
					cncPoint3.X -= num6;
					cncPoint3.Y -= num7;
					cncPoint4.X += num11;
					cncPoint4.Y += num12;
					break;
				}
			}
			double num13 = 0.0;
			if (mWorkD.cal.let.iThichnessCount > 1)
			{
				num13 = mWorkD.cal.let.dbThichnessOffset * (double)(mWorkD.cal.let.iThichnessCount - 1);
			}
			cncPoint2.X += num6 * mWorkD.cal.con.dbOffsetSupport + num13;
			cncPoint2.Y += num7 * mWorkD.cal.con.dbOffsetSupport + num13;
			cncPoint3.X -= num6 * mWorkD.cal.con.dbOffsetSupport + num13;
			cncPoint3.Y -= num7 * mWorkD.cal.con.dbOffsetSupport + num13;
			cncPoint4.X += num11 * mWorkD.cal.con.dbOffsetSupport + num13;
			cncPoint4.Y += num12 * mWorkD.cal.con.dbOffsetSupport + num13;
			cncPoint5.X -= num11 * mWorkD.cal.con.dbOffsetSupport + num13;
			cncPoint5.Y -= num12 * mWorkD.cal.con.dbOffsetSupport + num13;
			mWorkRectSupport.pageVectorNOW[i].Points[0].X = cncPoint2.X;
			mWorkRectSupport.pageVectorNOW[i].Points[0].Y = cncPoint2.Y;
			mWorkRectSupport.pageVectorNOW[i].Points[1].X = cncPoint3.X;
			mWorkRectSupport.pageVectorNOW[i].Points[1].Y = cncPoint3.Y;
			mWorkRectSupport.pageVectorNOW[i].Points[2].X = cncPoint4.X;
			mWorkRectSupport.pageVectorNOW[i].Points[2].Y = cncPoint4.Y;
			mWorkRectSupport.pageVectorNOW[i].Points[3].X = cncPoint5.X;
			mWorkRectSupport.pageVectorNOW[i].Points[3].Y = cncPoint5.Y;
			mWorkRectSupport.pageVectorNOW[i].Points[4].X = mWorkRectSupport.pageVectorNOW[i].Points[0].X;
			mWorkRectSupport.pageVectorNOW[i].Points[4].Y = mWorkRectSupport.pageVectorNOW[i].Points[0].Y;
		}
	}

	private bool IsPointInsideShape(cncPoint p, GroupPoint mG)
	{
		int num = 0;
		int num2 = mG.Points.Count - 1;
		int num3 = 1000;
		for (int i = 0; i < num2; i++)
		{
			cncPoint cncPoint2 = new cncPoint();
			cncPoint cncPoint3 = new cncPoint();
			cncPoint2.X = mG.Points[i].X * (double)num3;
			cncPoint2.Y = mG.Points[i].Y * (double)num3;
			cncPoint3.X = mG.Points[(i + 1) % num2].X * (double)num3;
			cncPoint3.Y = mG.Points[(i + 1) % num2].Y * (double)num3;
			int num4 = (int)cncPoint2.X;
			int num5 = (int)cncPoint2.Y;
			int num6 = (int)cncPoint3.X;
			int num7 = (int)cncPoint3.Y;
			cncPoint2.X = (double)num4 / (double)num3;
			cncPoint2.Y = (double)num5 / (double)num3;
			cncPoint3.X = (double)num6 / (double)num3;
			cncPoint3.Y = (double)num7 / (double)num3;
			if (!(Math.Abs(cncPoint2.Y - cncPoint3.Y) < 1E-06) && !(p.Y < Math.Min(cncPoint2.Y, cncPoint3.Y)) && !(p.Y >= Math.Max(cncPoint2.Y, cncPoint3.Y)))
			{
				double num8 = (p.Y - cncPoint2.Y) * (cncPoint3.X - cncPoint2.X) / (cncPoint3.Y - cncPoint2.Y) + cncPoint2.X;
				int num9 = (int)(num8 * (double)num3);
				num8 = (double)num9 / (double)num3;
				if (num8 > p.X)
				{
					num++;
				}
			}
		}
		return num % 2 == 1;
	}

	private bool rectSupportProcess(StreamWriter sw, int n, double h, double inCurOffset)
	{
		if (!mWorkD.cal.con.bUsed)
		{
			return false;
		}
		if (!mWorkD.cal.con.bType && !mWorkD.cal.let.bPrintDir)
		{
			return false;
		}
		if (mWorkRectSupport.pageVectorNOW == null || mWorkRectSupport.pageVectorNOW.Count < 1)
		{
			return false;
		}
		WorkData workData = new WorkData();
		workData.pageVectorNOW = new List<GroupPoint>();
		for (int i = 0; i < mWorkRectSupport.pageVectorNOW.Count; i++)
		{
			GroupPoint groupPoint = new GroupPoint();
			for (int j = 0; j < mWorkRectSupport.pageVectorNOW[i].Points.Count; j++)
			{
				cncPoint cncPoint2 = new cncPoint();
				cncPoint2.X = mWorkRectSupport.pageVectorNOW[i].Points[j].X;
				cncPoint2.Y = mWorkRectSupport.pageVectorNOW[i].Points[j].Y;
				groupPoint.Points.Add(cncPoint2);
			}
			workData.pageVectorNOW.Add(groupPoint);
		}
		double num = mWorkD.cal.let.dbHeightShell - mWorkD.cal.con.dbHeight - mWorkD.cal.con.dbHeightLow;
		if (mWorkD.cal.con.bType)
		{
			num = mWorkD.cal.con.dbHeightLow;
		}
		double num2 = Math.Abs(num / h) + 1.0;
		double num3 = mWorkD.cal.con.dbWidth / 2.0 / num2;
		double num4 = h * (double)(n + 2);
		if (num4 >= num)
		{
			return false;
		}
		for (int i = 0; i < workData.pageVectorNOW.Count; i++)
		{
			cncPoint cncPoint3 = new cncPoint();
			cncPoint cncPoint4 = new cncPoint();
			cncPoint cncPoint5 = new cncPoint();
			cncPoint cncPoint6 = new cncPoint();
			cncPoint3.X = workData.pageVectorNOW[i].Points[0].X;
			cncPoint3.Y = workData.pageVectorNOW[i].Points[0].Y;
			cncPoint4.X = workData.pageVectorNOW[i].Points[3].X;
			cncPoint4.Y = workData.pageVectorNOW[i].Points[3].Y;
			cncPoint5.X = workData.pageVectorNOW[i].Points[1].X;
			cncPoint5.Y = workData.pageVectorNOW[i].Points[1].Y;
			cncPoint6.X = workData.pageVectorNOW[i].Points[2].X;
			cncPoint6.Y = workData.pageVectorNOW[i].Points[2].Y;
			double num5 = cncPoint4.X - cncPoint3.X;
			double num6 = cncPoint4.Y - cncPoint3.Y;
			double num7 = Math.Sqrt(num5 * num5 + num6 * num6) / 2.0 / num3;
			double num8 = num5 / 2.0 / num7;
			double num9 = num6 / 2.0 / num7;
			cncPoint3.X += num8 * (((double)n < num7) ? ((double)n) : num7);
			cncPoint3.Y += num9 * (((double)n < num7) ? ((double)n) : num7);
			cncPoint4.X -= num8 * (((double)n < num7) ? ((double)n) : num7);
			cncPoint4.Y -= num9 * (((double)n < num7) ? ((double)n) : num7);
			num5 = cncPoint6.X - cncPoint5.X;
			num6 = cncPoint6.Y - cncPoint5.Y;
			num7 = Math.Sqrt(num5 * num5 + num6 * num6) / 2.0 / num3;
			num8 = num5 / 2.0 / num7;
			num9 = num6 / 2.0 / num7;
			cncPoint5.X += num8 * (((double)n < num7) ? ((double)n) : num7);
			cncPoint5.Y += num9 * (((double)n < num7) ? ((double)n) : num7);
			cncPoint6.X -= num8 * (((double)n < num7) ? ((double)n) : num7);
			cncPoint6.Y -= num9 * (((double)n < num7) ? ((double)n) : num7);
			num5 = cncPoint5.X - cncPoint3.X;
			num6 = cncPoint5.Y - cncPoint3.Y;
			num7 = Math.Sqrt(num5 * num5 + num6 * num6);
			num8 = num5 / num7;
			num9 = num6 / num7;
			if (!mWorkD.cal.let.bPrintDir)
			{
				cncPoint3.X -= num8 * (mWorkD.cal.let.dbWidthSide - inCurOffset);
				cncPoint3.Y -= num9 * (mWorkD.cal.let.dbWidthSide - inCurOffset);
				cncPoint5.X += num8 * (mWorkD.cal.let.dbWidthSide - inCurOffset);
				cncPoint5.Y += num9 * (mWorkD.cal.let.dbWidthSide - inCurOffset);
			}
			else
			{
				cncPoint3.X += num8 * inCurOffset;
				cncPoint3.Y += num9 * inCurOffset;
				cncPoint5.X -= num8 * inCurOffset;
				cncPoint5.Y -= num9 * inCurOffset;
			}
			num5 = cncPoint6.X - cncPoint4.X;
			num6 = cncPoint6.Y - cncPoint4.Y;
			num7 = Math.Sqrt(num5 * num5 + num6 * num6);
			num8 = num5 / num7;
			num9 = num6 / num7;
			if (!mWorkD.cal.let.bPrintDir)
			{
				cncPoint4.X -= num8 * (mWorkD.cal.let.dbWidthSide - inCurOffset);
				cncPoint4.Y -= num9 * (mWorkD.cal.let.dbWidthSide - inCurOffset);
				cncPoint6.X += num8 * (mWorkD.cal.let.dbWidthSide - inCurOffset);
				cncPoint6.Y += num9 * (mWorkD.cal.let.dbWidthSide - inCurOffset);
			}
			else
			{
				cncPoint4.X += num8 * inCurOffset;
				cncPoint4.Y += num9 * inCurOffset;
				cncPoint6.X -= num8 * inCurOffset;
				cncPoint6.Y -= num9 * inCurOffset;
			}
			workData.pageVectorNOW[i].Points[0].X = cncPoint3.X;
			workData.pageVectorNOW[i].Points[0].Y = cncPoint3.Y;
			workData.pageVectorNOW[i].Points[3].X = cncPoint4.X;
			workData.pageVectorNOW[i].Points[3].Y = cncPoint4.Y;
			workData.pageVectorNOW[i].Points[1].X = cncPoint5.X;
			workData.pageVectorNOW[i].Points[1].Y = cncPoint5.Y;
			workData.pageVectorNOW[i].Points[2].X = cncPoint6.X;
			workData.pageVectorNOW[i].Points[2].Y = cncPoint6.Y;
			workData.pageVectorNOW[i].Points[4].X = workData.pageVectorNOW[i].Points[0].X;
			workData.pageVectorNOW[i].Points[4].Y = workData.pageVectorNOW[i].Points[0].Y;
		}
		if (n == 0)
		{
			mWorkD.cur.iSpeedWork = mWorkD.pri.pri.iSpeedFirstLayer;
		}
		else
		{
			mWorkD.cur.iSpeedWork = mWorkD.pri.pri.iSpeedWork;
		}
		bool[] array = new bool[8];
		for (int k = 0; k < 8; k++)
		{
			array[k] = true;
		}
		double num10 = mWorkD.cur.dbPosCur[0];
		double num11 = mWorkD.cur.dbPosCur[1];
		double num12 = 0.0;
		double num13 = 0.0;
		double num14 = 0.0;
		double num15 = 0.0;
		double num16 = 0.0;
		double num17 = 10.0;
		int count = workData.pageVectorNOW.Count;
		if (count <= 0)
		{
			return false;
		}
		for (int k = 0; k < count; k++)
		{
			num12 = num10;
			num13 = num11;
			num10 = workData.pageVectorNOW[k].Points[0].X;
			num11 = workData.pageVectorNOW[k].Points[0].Y;
			if (array[mWorkD.cur.iGlueNo])
			{
				num16 = Math.Sqrt((num10 - num12) * (num10 - num12) + (num11 - num13) * (num11 - num13));
				num17 = 10.0;
				if (num16 > num17)
				{
					num16 = num17 / num16;
					num14 = num12 + num16 * (num10 - num12);
					num15 = num13 + num16 * (num11 - num13);
				}
				else
				{
					num14 = num12 + num17;
					num15 = num13 + num17;
				}
				mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] -= mWorkD.pri.glu.dbDisGlueBack;
				sw.WriteLine("G1 F" + mWorkD.pri.pri.iSpeedGlueBack + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
				sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + (mWorkD.cal.let.dbHeightLayer * (double)(n + 1) + mWorkD.pri.pri.dbHeightIdleSta));
				sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + (mWorkD.cal.let.dbHeightLayer * (double)(n + 1) + mWorkD.pri.pri.dbHeightIdle));
				writeGcode_G00(sw, num10, num11);
				sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " X" + num10 + " Y" + num11 + " Z" + mWorkD.cal.let.dbHeightLayer * (double)(n + 1));
				mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += mWorkD.pri.glu.dbDisGlueBack;
				sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " X" + num10 + " Y" + num11);
				sw.WriteLine("G1 F" + mWorkD.pri.pri.iSpeedGlueAhead + " X" + num10 + " Y" + num11 + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
				num16 = Math.Sqrt((num10 - num12) * (num10 - num12) + (num11 - num13) * (num11 - num13));
				double num18 = mWorkD.pri.glu.dbCompensateNear[mWorkD.cur.iGlueNo];
				int num19 = (int)(num16 / mWorkD.pri.glu.dbCompensateDis[mWorkD.cur.iGlueNo]);
				num18 += mWorkD.pri.glu.dbCompensateFar[mWorkD.cur.iGlueNo] * (double)num19;
				mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += num18;
				sw.WriteLine("G1 F" + mWorkD.pri.pri.iSpeedGlueAhead + " Z" + mWorkD.cal.let.dbHeightLayer * (double)(n + 1) + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
			}
			else
			{
				sw.WriteLine(";start printf");
				sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " X" + num10 + " Y" + num11);
				sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + (mWorkD.cal.let.dbHeightLayer * (double)(n + 1) + mWorkD.pri.pri.dbHeightIdle));
				sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " X" + num10 + " Y" + num11);
				sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + mWorkD.cal.let.dbHeightLayer * (double)(n + 1));
			}
			sw.WriteLine("G1 F" + mWorkD.cur.iSpeedWork + " X" + num10 + " Y" + num11);
			int count2 = workData.pageVectorNOW[k].Points.Count;
			int countEarlyOff = getCountEarlyOff(workData, k);
			for (int l = 1; l < count2; l++)
			{
				num12 = num10;
				num13 = num11;
				num10 = workData.pageVectorNOW[k].Points[l].X;
				num11 = workData.pageVectorNOW[k].Points[l].Y;
				mWorkD.cur.dbPosCur[0] = num10;
				mWorkD.cur.dbPosCur[1] = num11;
				num16 = Math.Sqrt((num10 - num12) * (num10 - num12) + (num11 - num13) * (num11 - num13));
				if (!(Math.Abs(num16) < 0.001))
				{
					double num20 = mWorkD.cur.iSpeedWork;
					double num21 = mWorkD.pri.pri.iSpeedGlueAhead;
					double dbGlueWidth = mWorkD.cal.let.dbThicknessOrigin + mWorkD.cal.let.dbThicknessCompensate;
					if (l < countEarlyOff)
					{
						mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += getCurGlueDistance(mWorkD.cur.iSpeedWork, num16, dbGlueWidth);
					}
					sw.WriteLine("G1 X" + num10 + " Y" + num11 + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
				}
			}
			array[mWorkD.cur.iGlueNo] = true;
		}
		return true;
	}

	private void sortPrint3D(StreamWriter sw)
	{
		if (mWorkDG.pageVectorNOW == null)
		{
			if (mWorkPreSide.pageVectorNOW == null)
			{
				mWorkPreSide.pageVectorNOW = new List<GroupPoint>();
			}
			else
			{
				mWorkPreSide.pageVectorNOW.Clear();
			}
			GroupPoint groupPoint = new GroupPoint();
			cncPoint cncPoint2 = new cncPoint();
			cncPoint2.X = 0.0;
			cncPoint2.Y = 0.0;
			groupPoint.Points.Add(cncPoint2);
			mWorkPreSide.pageVectorNOW.Add(groupPoint);
			return;
		}
		mWorkD.cur.dbDistanceCur = 0.0;
		for (int i = 0; i < 3; i++)
		{
			mWorkD.cur.dbPosCur[i] = 0.0;
		}
		if (mWorkD.cal.let.bPrintDir)
		{
			for (int j = 0; j < mWorkD.cal.col.iLayerNum / 2; j++)
			{
				int num = mWorkD.cal.col.iLayerNum - 1 - j;
				double num2 = mWorkD.cal.col.dbLayerHeight[j];
				int num3 = mWorkD.cal.col.iLayerGlueNo[j];
				mWorkD.cal.col.dbLayerHeight[j] = mWorkD.cal.col.dbLayerHeight[num];
				mWorkD.cal.col.iLayerGlueNo[j] = mWorkD.cal.col.iLayerGlueNo[num];
				mWorkD.cal.col.dbLayerHeight[num] = num2;
				mWorkD.cal.col.iLayerGlueNo[num] = num3;
			}
		}
		if (mWorkDG_backup.pageVectorNOW == null)
		{
			mWorkDG_backup.pageVectorNOW = new List<GroupPoint>();
		}
		else
		{
			mWorkDG_backup.pageVectorNOW.Clear();
		}
		if (mWorkTC1.pageVectorNOW == null)
		{
			mWorkTC1.pageVectorNOW = new List<GroupPoint>();
		}
		else
		{
			mWorkTC1.pageVectorNOW.Clear();
		}
		if (mWorkTC2.pageVectorNOW == null)
		{
			mWorkTC2.pageVectorNOW = new List<GroupPoint>();
		}
		else
		{
			mWorkTC2.pageVectorNOW.Clear();
		}
		if (mWorkTC3.pageVectorNOW == null)
		{
			mWorkTC3.pageVectorNOW = new List<GroupPoint>();
		}
		else
		{
			mWorkTC3.pageVectorNOW.Clear();
		}
		if (mWorkTC4.pageVectorNOW == null)
		{
			mWorkTC4.pageVectorNOW = new List<GroupPoint>();
		}
		else
		{
			mWorkTC4.pageVectorNOW.Clear();
		}
		if (mWorkTC5.pageVectorNOW == null)
		{
			mWorkTC5.pageVectorNOW = new List<GroupPoint>();
		}
		else
		{
			mWorkTC5.pageVectorNOW.Clear();
		}
		if (mWorkTC6.pageVectorNOW == null)
		{
			mWorkTC6.pageVectorNOW = new List<GroupPoint>();
		}
		else
		{
			mWorkTC6.pageVectorNOW.Clear();
		}
		if (mWorkPreSide.pageVectorNOW == null)
		{
			mWorkPreSide.pageVectorNOW = new List<GroupPoint>();
		}
		else
		{
			mWorkPreSide.pageVectorNOW.Clear();
		}
		mLog.WriteLog(" ", "  nDYSXMode= " + nDYSXMode);
		for (int k = 0; k < mWorkDG.pageVectorNOW.Count; k++)
		{
			GroupPoint groupPoint2 = new GroupPoint();
			groupPoint2.Selected = mWorkDG.pageVectorNOW[k].Selected;
			groupPoint2.IndividualPoints = mWorkDG.pageVectorNOW[k].IndividualPoints;
			groupPoint2.nDYIndex = mWorkDG.pageVectorNOW[k].nDYIndex;
			groupPoint2.nTCFlag = mWorkDG.pageVectorNOW[k].nTCFlag;
			if (0 == nDYSXMode)
			{
				groupPoint2.nDYIndex = 0;
			}
			for (int l = 0; l < mWorkDG.pageVectorNOW[k].Points.Count; l++)
			{
				cncPoint cncPoint3 = new cncPoint();
				cncPoint3.X = mWorkDG.pageVectorNOW[k].Points[l].X;
				cncPoint3.Y = mWorkDG.pageVectorNOW[k].Points[l].Y;
				cncPoint3.Gvalue = mWorkDG.pageVectorNOW[k].Points[l].Gvalue;
				cncPoint3.Svalue = mWorkDG.pageVectorNOW[k].Points[l].Svalue;
				cncPoint3.Fvalue = mWorkDG.pageVectorNOW[k].Points[l].Fvalue;
				cncPoint3.Pvalue = mWorkDG.pageVectorNOW[k].Points[l].Pvalue;
				cncPoint3.Bright = mWorkDG.pageVectorNOW[k].Points[l].Bright;
				cncPoint3.Selected = mWorkDG.pageVectorNOW[k].Points[l].Selected;
				cncPoint3.nDYIndex = mWorkDG.pageVectorNOW[k].Points[l].nDYIndex;
				cncPoint3.nTCIndex = mWorkDG.pageVectorNOW[k].Points[l].nTCIndex;
				groupPoint2.Points.Add(cncPoint3);
			}
			mWorkDG_backup.pageVectorNOW.Add(groupPoint2);
		}
		mLog.WriteLog("  ", " ");
		int m = 0;
		int num4 = 0;
		for (int i = 0; i < mWorkDG.pageVectorNOW.Count; i++)
		{
			if (num4 < mWorkDG.pageVectorNOW[i].nDYIndex)
			{
				num4 = mWorkDG.pageVectorNOW[i].nDYIndex;
			}
		}
		for (; m <= num4; m++)
		{
			mWorkDG.pageVectorNOW.Clear();
			mWorkTC1.pageVectorNOW.Clear();
			mWorkTC2.pageVectorNOW.Clear();
			mWorkTC3.pageVectorNOW.Clear();
			mWorkTC4.pageVectorNOW.Clear();
			mWorkTC5.pageVectorNOW.Clear();
			mWorkTC6.pageVectorNOW.Clear();
			for (int k = 0; k < mWorkDG_backup.pageVectorNOW.Count; k++)
			{
				if (m == mWorkDG_backup.pageVectorNOW[k].nDYIndex)
				{
					GroupPoint groupPoint2 = new GroupPoint();
					groupPoint2.Selected = mWorkDG_backup.pageVectorNOW[k].Selected;
					groupPoint2.IndividualPoints = mWorkDG_backup.pageVectorNOW[k].IndividualPoints;
					groupPoint2.nDYIndex = mWorkDG_backup.pageVectorNOW[k].nDYIndex;
					groupPoint2.nTCFlag = mWorkDG_backup.pageVectorNOW[k].nTCFlag;
					for (int l = 0; l < mWorkDG_backup.pageVectorNOW[k].Points.Count; l++)
					{
						cncPoint cncPoint3 = new cncPoint();
						cncPoint3.X = mWorkDG_backup.pageVectorNOW[k].Points[l].X;
						cncPoint3.Y = mWorkDG_backup.pageVectorNOW[k].Points[l].Y;
						cncPoint3.Gvalue = mWorkDG_backup.pageVectorNOW[k].Points[l].Gvalue;
						cncPoint3.Svalue = mWorkDG_backup.pageVectorNOW[k].Points[l].Svalue;
						cncPoint3.Fvalue = mWorkDG_backup.pageVectorNOW[k].Points[l].Fvalue;
						cncPoint3.Pvalue = mWorkDG_backup.pageVectorNOW[k].Points[l].Pvalue;
						cncPoint3.Bright = mWorkDG_backup.pageVectorNOW[k].Points[l].Bright;
						cncPoint3.Selected = mWorkDG_backup.pageVectorNOW[k].Points[l].Selected;
						cncPoint3.nDYIndex = mWorkDG_backup.pageVectorNOW[k].Points[l].nDYIndex;
						cncPoint3.nTCIndex = mWorkDG_backup.pageVectorNOW[k].Points[l].nTCIndex;
						groupPoint2.Points.Add(cncPoint3);
					}
					if (mWorkDG_backup.pageVectorNOW[k].nTCFlag == 1)
					{
						mWorkTC1.pageVectorNOW.Add(groupPoint2);
					}
					else if (mWorkDG_backup.pageVectorNOW[k].nTCFlag == 2)
					{
						groupPoint2.nTCFlag = 1;
						mWorkTC2.pageVectorNOW.Add(groupPoint2);
					}
					else if (mWorkDG_backup.pageVectorNOW[k].nTCFlag == 3)
					{
						mWorkTC3.pageVectorNOW.Add(groupPoint2);
					}
					else if (mWorkDG_backup.pageVectorNOW[k].nTCFlag == 4)
					{
						groupPoint2.nTCFlag = 1;
						mWorkTC4.pageVectorNOW.Add(groupPoint2);
					}
					else if (mWorkDG_backup.pageVectorNOW[k].nTCFlag == 5)
					{
						groupPoint2.nTCFlag = 1;
						mWorkTC5.pageVectorNOW.Add(groupPoint2);
					}
					else if (mWorkDG_backup.pageVectorNOW[k].nTCFlag == 6)
					{
						mWorkTC6.pageVectorNOW.Add(groupPoint2);
					}
					else if (mWorkDG_backup.pageVectorNOW[k].nTCFlag == 7)
					{
						mWorkTC6.pageVectorNOW.Add(groupPoint2);
					}
					else
					{
						mWorkDG.pageVectorNOW.Add(groupPoint2);
					}
				}
			}
			if (mWorkDG.pageVectorNOW.Count > 0)
			{
				calculateSideSlope(sw);
			}
		}
	}

	private void calculateSideSlope(StreamWriter sw)
	{
		if (mWorkDG.pageVectorNOW == null)
		{
			return;
		}
		AddSamePoint(mWorkDG);
		deleteSamePoint(mWorkDG);
		judgeWordDataPin(mWorkDG);
		separateWorkPoint(sw, mWorkDG);
		mLog.WriteLog(" ", " ");
		mLog.WriteLog("mWorkTC1的点", "count = " + mWorkTC1.pageVectorNOW.Count);
		mLog.WriteLog("mWorkTC2的点", "count = " + mWorkTC2.pageVectorNOW.Count);
		mLog.WriteLog("mWorkTC3的点", "count = " + mWorkTC3.pageVectorNOW.Count);
		mLog.WriteLog("mWorkTC4的点", "count = " + mWorkTC4.pageVectorNOW.Count);
		mLog.WriteLog("mWorkTC5的点", "count = " + mWorkTC5.pageVectorNOW.Count);
		mLog.WriteLog("mWorkTC6的点", "count = " + mWorkTC6.pageVectorNOW.Count);
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		bool flag5 = false;
		bool flag6 = false;
		bool flag7 = false;
		bool flag8 = false;
		bool flag9 = false;
		bool flag10 = false;
		bool flag11 = false;
		mWorkD.cur.bFillSwitch1 = false;
		mWorkD.cur.bFillSwitch2 = false;
		mWorkD.cur.nPanFillStart1 = 0;
		mWorkD.cur.nPanFillStart2 = 0;
		int count = mWorkDG.pageVectorNOW.Count;
		if (count <= 0)
		{
			return;
		}
		int num = 0;
		WorkData workData = new WorkData();
		WorkData workData2 = new WorkData();
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		bool flag12 = true;
		bool flag13 = false;
		bool[] array = new bool[8];
		for (int i = 0; i < 8; i++)
		{
			array[i] = false;
		}
		double num5 = mWorkD.cur.dbPosCur[0];
		double num6 = mWorkD.cur.dbPosCur[1];
		double num7 = 0.0;
		double num8 = 0.0;
		double num9 = 0.0;
		double num10 = 0.0;
		double num11 = 0.0;
		double num12 = 10.0;
		double outCurOffset = 0.0;
		mWorkD.cur.bFootStepOffset[0] = false;
		mWorkD.cur.bFootStepOffset[1] = false;
		mWorkD.cur.bFootStepOffset[2] = false;
		mWorkD.cur.bSharpOffset = false;
		mWorkD.cur.dbSharpOffset = 0.0;
		mWorkD.cur.iNozzle2CurN = 9999999;
		if (mWorkD.cal.col.iLayerGlueNo[0] != mWorkD.cur.iGlueNo + 1)
		{
			sw.WriteLine(";extruder switch");
			sw.WriteLine("G92 E0");
			sw.WriteLine("G91");
			sw.WriteLine("G0 X5 Y5 F" + mWorkD.pri.pri.iSpeedIdle);
			if (mWorkD.pri.pri.dbEndPosGluePoint < mWorkD.cal.let.dbHeightShell)
			{
				sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + mWorkD.pri.pri.dbEndPosGluePoint);
			}
			sw.WriteLine("G90");
			if (mWorkD.pri.pri.dbEndPosGluePoint > mWorkD.cal.let.dbHeightShell)
			{
				sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + mWorkD.pri.pri.dbEndPosGluePoint);
			}
			mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] = mWorkD.pri.glu.dbDisColorBack / 2.0;
			sw.WriteLine("G1 F" + mWorkD.pri.glu.iSpeedColorBack + " E-" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
			mWorkD.cur.iGlueNo = mWorkD.cal.col.iLayerGlueNo[0] - 1;
			sw.WriteLine("M104 S" + mWorkD.pri.pri.iT0 + " T0");
			sw.WriteLine("T" + mWorkD.cur.iGlueNo);
			sw.WriteLine("G92 E0");
			sw.WriteLine("G90");
			mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] = 0.0;
		}
		for (int i = 0; i < 8; i++)
		{
			mWorkD.cur.dbGlueLen[i] = 0.0;
		}
		dasanWorkPoint(mWorkD, workData, 0.2, bEndSegment: true);
		deleteSamePoint(workData);
		deleteSameAnglePoint(workData);
		copyPoint(workData, mWorkD);
		if (!getSpecialShape(sw))
		{
			return;
		}
		mWorkD.cur.bFindAngleMax = false;
		updateCoor(sw, mWorkD, num2, mWorkD.cal.let.dbHeightLayer, workData, ref outCurOffset);
		calculatePreSide(sw, mWorkD, workData.pageVectorNOW[0].Points[0].X, workData.pageVectorNOW[0].Points[0].Y);
		num5 = mWorkD.cur.dbPosCur[0];
		num6 = mWorkD.cur.dbPosCur[1];
		mWorkD.cur.bFindAngleMax = false;
		for (num4 = 0; num4 < mWorkD.cal.col.iLayerNum; num4++)
		{
			while (flag12)
			{
				updateCoor(sw, mWorkD, num2, mWorkD.cal.let.dbHeightLayer, workData, ref outCurOffset);
				printSortProcess(sw, workData, num2);
				thichnessProcess_Height(sw, workData, num2, mWorkD.cal.let.dbHeightLayer, outCurOffset);
				copyPoint(workData, workData2);
				printfAll_NOT_CCW(workData);
				printfAll_Y_DEC(workData, num2, mWorkD.cal.let.dbHeightLayer);
				if (num2 == 0)
				{
					mWorkD.cur.iSpeedWork = mWorkD.pri.pri.iSpeedFirstLayer;
				}
				else if (flag13)
				{
					mWorkD.cur.iSpeedWork = mWorkD.pri.glu.iSpeedColorSwitch;
					flag13 = false;
				}
				else
				{
					mWorkD.cur.iSpeedWork = mWorkD.pri.pri.iSpeedWork;
				}
				count = workData.pageVectorNOW.Count;
				if (count <= 0)
				{
					return;
				}
				for (int i = 0; i < count; i++)
				{
					num7 = num5;
					num8 = num6;
					num5 = workData.pageVectorNOW[i].Points[0].X;
					num6 = workData.pageVectorNOW[i].Points[0].Y;
					if (array[mWorkD.cur.iGlueNo])
					{
						num11 = Math.Sqrt((num5 - num7) * (num5 - num7) + (num6 - num8) * (num6 - num8));
						num12 = 10.0;
						if (num11 > num12)
						{
							num11 = num12 / num11;
							num9 = num7 + num11 * (num5 - num7);
							num10 = num8 + num11 * (num6 - num8);
						}
						else
						{
							num9 = num7 + num12;
							num10 = num8 + num12;
						}
						if (count > 1 || flag2 || flag3 || flag4 || flag || flag5 || flag6 || flag7 || flag8 || flag9 || flag10 || flag11)
						{
							mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] -= mWorkD.pri.glu.dbDisGlueBack;
							sw.WriteLine("G1 F" + mWorkD.pri.pri.iSpeedGlueBack + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
							if (i == 0)
							{
								sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + (mWorkD.cal.let.dbHeightLayer * (double)num2 + mWorkD.pri.pri.dbHeightIdleSta));
								sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + (mWorkD.cal.let.dbHeightLayer * (double)num2 + mWorkD.pri.pri.dbHeightIdle));
							}
							else
							{
								sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + (mWorkD.cal.let.dbHeightLayer * (double)(num2 + 1) + mWorkD.pri.pri.dbHeightIdleSta));
								sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + (mWorkD.cal.let.dbHeightLayer * (double)(num2 + 1) + mWorkD.pri.pri.dbHeightIdle));
							}
							writeGcode_G00(sw, num5, num6);
							sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " X" + num5 + " Y" + num6 + " Z" + mWorkD.cal.let.dbHeightLayer * (double)(num2 + 1));
						}
						if ((double)num3 * mWorkD.cal.let.dbHeightLayer > mWorkD.cal.col.dbLayerHeight[num4])
						{
							num2--;
							num3 = 0;
							flag12 = false;
							break;
						}
						if (count > 1 || flag2 || flag3 || flag4 || flag || flag5 || flag6 || flag7 || flag8 || flag9 || flag10 || flag11)
						{
							mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += mWorkD.pri.glu.dbDisGlueBack;
							sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " X" + num5 + " Y" + num6);
							sw.WriteLine("G1 F" + mWorkD.pri.pri.iSpeedGlueAhead + " X" + num5 + " Y" + num6 + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
							num11 = Math.Sqrt((num5 - num7) * (num5 - num7) + (num6 - num8) * (num6 - num8));
							double num13 = mWorkD.pri.glu.dbCompensateNear[mWorkD.cur.iGlueNo];
							int num14 = (int)(num11 / mWorkD.pri.glu.dbCompensateDis[mWorkD.cur.iGlueNo]);
							num13 += mWorkD.pri.glu.dbCompensateFar[mWorkD.cur.iGlueNo] * (double)num14;
							mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += num13;
							sw.WriteLine("G1 F" + mWorkD.pri.pri.iSpeedGlueAhead + " Z" + mWorkD.cal.let.dbHeightLayer * (double)(num2 + 1) + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
						}
						else
						{
							num11 = mWorkD.cal.let.dbHeightLayer;
							double dbGlueWidth = mWorkD.cal.let.dbThicknessOrigin + mWorkD.cal.let.dbThicknessCompensate;
							mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += getCurGlueDistance(mWorkD.cur.iSpeedWork, num11, dbGlueWidth);
							sw.WriteLine("G1 F" + mWorkD.pri.pri.iSpeedGlueAhead + " Z" + mWorkD.cal.let.dbHeightLayer * (double)(num2 + 1) + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
						}
					}
					else
					{
						sw.WriteLine(";start printf");
						sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " X" + num5 + " Y" + num6);
						sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + (mWorkD.cal.let.dbHeightLayer * (double)(num2 + 1) + mWorkD.pri.pri.dbHeightIdleSta));
						sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " X" + num5 + " Y" + num6);
						sw.WriteLine("G0 F" + mWorkD.pri.pri.iSpeedIdle + " Z" + mWorkD.cal.let.dbHeightLayer * (double)(num2 + 1));
						if (mWorkD.cal.let.iNumPreSide > 0)
						{
							sw.WriteLine("G1 F" + mWorkD.cur.iSpeedWork + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
						}
					}
					sw.WriteLine("G1 F" + mWorkD.cur.iSpeedWork + " X" + num5 + " Y" + num6);
					num = workData.pageVectorNOW[i].Points.Count;
					int countEarlyOff = getCountEarlyOff(workData, i);
					for (int j = 1; j < num; j++)
					{
						num7 = num5;
						num8 = num6;
						num5 = workData.pageVectorNOW[i].Points[j].X;
						num6 = workData.pageVectorNOW[i].Points[j].Y;
						mWorkD.cur.dbPosCur[0] = num5;
						mWorkD.cur.dbPosCur[1] = num6;
						num11 = Math.Sqrt((num5 - num7) * (num5 - num7) + (num6 - num8) * (num6 - num8));
						if (!(Math.Abs(num11) < 0.001))
						{
							double num15 = mWorkD.pri.pri.iSpeedWork;
							double num16 = mWorkD.pri.pri.iSpeedGlueAhead;
							double dbGlueWidth = mWorkD.cal.let.dbThicknessOrigin + mWorkD.cal.let.dbThicknessCompensate;
							if (j < countEarlyOff)
							{
								mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += getCurGlueDistance(mWorkD.cur.iSpeedWork, num11, dbGlueWidth);
							}
							sw.WriteLine("G1 X" + num5 + " Y" + num6 + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
						}
					}
					array[mWorkD.cur.iGlueNo] = true;
				}
				if (flag12)
				{
					if (!mWorkD.cal.bot.bGridUsed)
					{
						flag2 = ((num2 % 2 != 0) ? fillLineProcess(sw, mWorkTC2, num2, mWorkDG, workData2) : fillLineProcess(sw, mWorkTC1, num2, mWorkDG, workData2));
					}
					else
					{
						getBigGrid(sw, workData2, num2, mWorkTC1, mWorkTC2);
						flag2 = fillLineProcess(sw, mWorkTC1, num2, mWorkDG, workData2);
						flag2 = fillLineProcess(sw, mWorkTC2, num2, mWorkDG, workData2);
					}
					flag4 = panelProcess(sw, mWorkTC6, workData2, num2, mWorkD.cal.let.dbHeightLayer);
					thichnessProcess(sw, workData2, num2, mWorkD.cal.let.dbHeightLayer, 0.0);
					flag5 = footStepProcess(sw, workData2, num2, mWorkD.cal.let.dbHeightLayer, 0);
					flag6 = footStepProcess(sw, workData2, num2, mWorkD.cal.let.dbHeightLayer, 1);
					flag7 = footStepProcess(sw, workData2, num2, mWorkD.cal.let.dbHeightLayer, 2);
					flag8 = footStepProcess(sw, workData2, num2, mWorkD.cal.let.dbHeightLayer, 3);
					flag9 = footStepProcess(sw, workData2, num2, mWorkD.cal.let.dbHeightLayer, 4);
					flag10 = footStepProcess(sw, workData2, num2, mWorkD.cal.let.dbHeightLayer, 5);
					flag11 = footStepProcess(sw, workData2, num2, mWorkD.cal.let.dbHeightLayer, 6);
					preventCurlProcess(sw, workData2, num2, mWorkD.cal.let.dbHeightLayer);
					surroundSideProcess_flat(sw, workData2, num2, mWorkD.cal.let.dbHeightLayer);
					surroundSideProcess_sharp(sw, workData2, num2, mWorkD.cal.let.dbHeightLayer);
					flag = rectSupportProcess(sw, num2, mWorkD.cal.let.dbHeightLayer, outCurOffset);
					nozzle2Process(sw, workData2, num2, mWorkD.cal.let.dbHeightLayer);
					boardPauseProcess(sw, num2, mWorkD.cal.let.dbHeightLayer);
				}
				num2++;
				num3++;
				double num17 = (mWorkD.cal.let.dbThicknessOrigin + mWorkD.cal.let.dbThicknessCompensate) / mWorkD.pri.glu.dbStuffWidth;
				if (bEngLanguage)
				{
					showProgressInfo("current extruder length：" + (469.9998 * mWorkD.cur.dbDistanceCur / (double)mWorkD.pri.pri.iSpeedWork / 1000.0).ToString("f3") + " mm", bNull: false, num2);
				}
				else
				{
					showProgressInfo("计算当前挤胶总长度：" + (469.9998 * mWorkD.cur.dbDistanceCur / (double)mWorkD.pri.pri.iSpeedWork / 1000.0).ToString("f3") + " 米", bNull: false, num2);
				}
			}
			int num18 = num4 + 1;
			if (num18 < mWorkD.cal.col.iLayerNum && mWorkD.cur.iGlueNo + 1 != mWorkD.cal.col.iLayerGlueNo[num18])
			{
				updateCoor(sw, mWorkD, num2, mWorkD.cal.let.dbHeightLayer, workData, ref outCurOffset);
				getWordDataFrameFirst(sw, workData, b: true);
				sw.WriteLine(";extruder switch");
				sw.WriteLine("G92 E0");
				sw.WriteLine("G91");
				mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] = mWorkD.pri.glu.dbDisColorBack;
				sw.WriteLine("G1 F" + mWorkD.pri.glu.iSpeedColorBack + " E-" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
				mWorkD.cur.iGlueNo = mWorkD.cal.col.iLayerGlueNo[num18] - 1;
				sw.WriteLine("M104 S" + mWorkD.pri.pri.iT0 + " T0");
				sw.WriteLine("T" + mWorkD.cur.iGlueNo);
				sw.WriteLine("G92 E0");
				sw.WriteLine("G90");
				mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] = 0.0;
				mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += mWorkD.pri.glu.dbDisColorBack;
				sw.WriteLine("G1 F" + mWorkD.cur.iSpeedWork + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
				mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo] += mWorkD.pri.glu.dbCompensateColor;
				sw.WriteLine("G1 F" + mWorkD.cur.iSpeedWork + " E" + mWorkD.cur.dbGlueLen[mWorkD.cur.iGlueNo]);
				flag13 = true;
			}
			flag12 = true;
			array[mWorkD.cur.iGlueNo] = false;
		}
	}

	private void deleteSamePoint(WorkData wd)
	{
		int count = wd.pageVectorNOW.Count;
		for (int i = 0; i < count; i++)
		{
			double num = wd.pageVectorNOW[i].Points[0].X;
			double num2 = wd.pageVectorNOW[i].Points[0].Y;
			double num3 = 0.0;
			double num4 = 0.0;
			double num5 = 0.0;
			int num6 = wd.pageVectorNOW[i].Points.Count;
			int num7 = 1;
			do
			{
				bool flag = true;
				num3 = wd.pageVectorNOW[i].Points[num7].X;
				num4 = wd.pageVectorNOW[i].Points[num7].Y;
				num5 = Math.Sqrt((num - num3) * (num - num3) + (num2 - num4) * (num2 - num4));
				if (Math.Abs(num5) < 0.001)
				{
					for (int j = num7 - 1; j < num6 - 1; j++)
					{
						wd.pageVectorNOW[i].Points[j].X = wd.pageVectorNOW[i].Points[j + 1].X;
						wd.pageVectorNOW[i].Points[j].Y = wd.pageVectorNOW[i].Points[j + 1].Y;
					}
					wd.pageVectorNOW[i].Points.RemoveAt(num6 - 1);
					num6--;
				}
				else
				{
					num = num3;
					num2 = num4;
					num7++;
				}
			}
			while (num7 < num6);
		}
	}

	private void deleteSameAnglePoint(WorkData wd, int segment = 50)
	{
		for (int i = 0; i < wd.pageVectorNOW.Count; i++)
		{
			int num = wd.pageVectorNOW[i].Points.Count - segment;
			if (num < 3)
			{
				continue;
			}
			int num2 = 1;
			do
			{
				bool flag = true;
				cncPoint p = wd.pageVectorNOW[i].Points[num2 - 1];
				cncPoint cncPoint2 = wd.pageVectorNOW[i].Points[num2];
				cncPoint p2 = wd.pageVectorNOW[i].Points[num2 + 1];
				double angle = getAngle(p, cncPoint2);
				double angle2 = getAngle(cncPoint2, p2);
				float num3 = (float)(angle * 180.0 / 3.1415926);
				float num4 = (float)(angle2 * 180.0 / 3.1415926);
				if (num3 < 0f)
				{
					num3 += 360f;
				}
				if (num4 < 0f)
				{
					num4 += 360f;
				}
				float value = num3 - num4;
				if ((double)Math.Abs(value) < 0.1)
				{
					for (int j = num2; j < num - 1; j++)
					{
						wd.pageVectorNOW[i].Points[j].X = wd.pageVectorNOW[i].Points[j + 1].X;
						wd.pageVectorNOW[i].Points[j].Y = wd.pageVectorNOW[i].Points[j + 1].Y;
					}
					wd.pageVectorNOW[i].Points.RemoveAt(num - 1);
					num--;
				}
				else
				{
					num2++;
				}
			}
			while (num2 + 1 < num);
		}
	}

	private void deleteClosePoint(WorkData wd, double gap = 0.0)
	{
		if (gap < 0.01)
		{
			return;
		}
		int count = wd.pageVectorNOW.Count;
		for (int i = 0; i < count; i++)
		{
			double num = wd.pageVectorNOW[i].Points[0].X;
			double num2 = wd.pageVectorNOW[i].Points[0].Y;
			double num3 = 0.0;
			double num4 = 0.0;
			double num5 = 0.0;
			int num6 = wd.pageVectorNOW[i].Points.Count;
			int num7 = 1;
			double num8 = 0.0;
			if (num6 == 1)
			{
				mLog.WriteLog("n " + i, " 保证每行都有两个点或以上 ");
				cncPoint cncPoint2 = new cncPoint();
				cncPoint2.X = num;
				cncPoint2.Y = num2;
				wd.pageVectorNOW[i].Points.Add(cncPoint2);
				continue;
			}
			do
			{
				bool flag = true;
				num3 = wd.pageVectorNOW[i].Points[num7].X;
				num4 = wd.pageVectorNOW[i].Points[num7].Y;
				num5 = Math.Sqrt((num - num3) * (num - num3) + (num2 - num4) * (num2 - num4));
				if (Math.Abs(num5) < gap && num8 < gap)
				{
					num8 += num5;
					for (int j = num7 - 1; j < num6 - 1; j++)
					{
						wd.pageVectorNOW[i].Points[j].X = wd.pageVectorNOW[i].Points[j + 1].X;
						wd.pageVectorNOW[i].Points[j].Y = wd.pageVectorNOW[i].Points[j + 1].Y;
					}
					wd.pageVectorNOW[i].Points.RemoveAt(num6 - 1);
					num6--;
				}
				else
				{
					num8 = 0.0;
					num = num3;
					num2 = num4;
					num7++;
				}
			}
			while (num7 < num6);
		}
	}

	private void deleteClosePoint_2(StreamWriter sw, WorkData wd, double gap = 0.0)
	{
		if (!(gap < 0.0001))
		{
			WorkData workData = new WorkData();
			workData.pageVectorNOW = new List<GroupPoint>();
			deleteClosePoint(wd, 0.02);
			reverseWorkPoint(wd, workData);
			deleteClosePoint(workData, 0.03);
			reverseWorkPoint(workData, wd);
			deleteClosePoint(wd, 0.04);
			reverseWorkPoint(wd, workData);
			deleteClosePoint(workData, gap / 3.0);
			reverseWorkPoint(workData, wd);
			deleteClosePoint(wd, gap);
		}
	}

	private void AddSamePoint(WorkData wd)
	{
		for (int i = 0; i < wd.pageVectorNOW.Count; i++)
		{
			int count = wd.pageVectorNOW[i].Points.Count;
			double num = wd.pageVectorNOW[i].Points[0].X;
			double num2 = wd.pageVectorNOW[i].Points[0].Y;
			double num3 = wd.pageVectorNOW[i].Points[count - 1].X;
			double num4 = wd.pageVectorNOW[i].Points[count - 1].Y;
			double num5 = Math.Abs(num3 - num);
			double num6 = Math.Abs(num4 - num2);
			if (num5 > 1E-05 || num6 > 1E-05)
			{
				cncPoint cncPoint2 = new cncPoint();
				cncPoint2.X = num;
				cncPoint2.Y = num2;
				cncPoint2.Gvalue = wd.pageVectorNOW[i].Points[0].Gvalue;
				cncPoint2.Svalue = wd.pageVectorNOW[i].Points[0].Svalue;
				cncPoint2.Fvalue = wd.pageVectorNOW[i].Points[0].Fvalue;
				cncPoint2.Pvalue = wd.pageVectorNOW[i].Points[0].Pvalue;
				cncPoint2.Bright = wd.pageVectorNOW[i].Points[0].Bright;
				cncPoint2.Selected = wd.pageVectorNOW[i].Points[0].Selected;
				cncPoint2.nDYIndex = wd.pageVectorNOW[i].Points[0].nDYIndex;
				wd.pageVectorNOW[i].Points.Add(cncPoint2);
			}
		}
	}

	private void copyPoint(WorkData wd_old, WorkData wd_new, bool copy = true)
	{
		if (copy)
		{
			if (wd_new.pageVectorNOW == null)
			{
				wd_new.pageVectorNOW = new List<GroupPoint>();
			}
			else
			{
				wd_new.pageVectorNOW.Clear();
			}
		}
		for (int i = 0; i < wd_old.pageVectorNOW.Count; i++)
		{
			GroupPoint groupPoint = new GroupPoint();
			groupPoint.Selected = wd_old.pageVectorNOW[i].Selected;
			groupPoint.IndividualPoints = wd_old.pageVectorNOW[i].IndividualPoints;
			groupPoint.nDYIndex = wd_old.pageVectorNOW[i].nDYIndex;
			groupPoint.nTCFlag = wd_old.pageVectorNOW[i].nTCFlag;
			for (int j = 0; j < wd_old.pageVectorNOW[i].Points.Count; j++)
			{
				cncPoint cncPoint2 = new cncPoint();
				cncPoint2.X = wd_old.pageVectorNOW[i].Points[j].X;
				cncPoint2.Y = wd_old.pageVectorNOW[i].Points[j].Y;
				cncPoint2.Gvalue = wd_old.pageVectorNOW[i].Points[j].Gvalue;
				cncPoint2.Svalue = wd_old.pageVectorNOW[i].Points[j].Svalue;
				cncPoint2.Fvalue = wd_old.pageVectorNOW[i].Points[j].Fvalue;
				cncPoint2.Pvalue = wd_old.pageVectorNOW[i].Points[j].Pvalue;
				cncPoint2.Bright = wd_old.pageVectorNOW[i].Points[j].Bright;
				cncPoint2.Selected = wd_old.pageVectorNOW[i].Points[j].Selected;
				cncPoint2.nDYIndex = wd_old.pageVectorNOW[i].Points[j].nDYIndex;
				cncPoint2.nTCIndex = wd_old.pageVectorNOW[i].Points[j].nTCIndex;
				groupPoint.Points.Add(cncPoint2);
			}
			wd_new.pageVectorNOW.Add(groupPoint);
		}
	}

	private void printfAll_NOT_CCW(WorkData wd)
	{
		if (!mWorkD.cal.con.bUsed)
		{
			return;
		}
		for (int i = 0; i < wd.pageVectorNOW.Count; i++)
		{
			if (IsCCW(wd.pageVectorNOW[i]))
			{
				reverseWorkPoint(wd, i);
			}
		}
	}

	private void printfAll_Y_DEC(WorkData wd, int n, double h)
	{
		if (nDYSXMode != 0 || !mWorkD.cal.con.bUsed)
		{
			return;
		}
		double num = mWorkD.cal.con.dbHeight + mWorkD.cal.con.dbHeightLow;
		if (!mWorkD.cal.let.bPrintDir)
		{
			if (h * (double)n > num)
			{
				return;
			}
		}
		else
		{
			num = mWorkD.cal.let.dbHeightShell - mWorkD.cal.con.dbHeight - mWorkD.cal.con.dbHeightLow;
			if (h * (double)n < num)
			{
				return;
			}
		}
		WorkData workData = new WorkData();
		workData.pageVectorNOW = new List<GroupPoint>();
		copyPoint(wd, workData);
		for (int i = 0; i < workData.pageVectorNOW.Count; i++)
		{
			workData.pageVectorNOW[i].Selected = false;
		}
		wd.pageVectorNOW.Clear();
		for (int i = 0; i < workData.pageVectorNOW.Count; i++)
		{
			int num2 = -1;
			double num3 = -10000.0;
			double num4 = 0.0;
			for (int j = 0; j < workData.pageVectorNOW.Count; j++)
			{
				if (!workData.pageVectorNOW[j].Selected)
				{
					num4 = workData.pageVectorNOW[j].Points[0].Y;
					if (num4 > num3)
					{
						num3 = num4;
						num2 = j;
					}
				}
			}
			if (num2 > -1)
			{
				workData.pageVectorNOW[num2].Selected = true;
				GroupPoint groupPoint = new GroupPoint();
				for (int k = 0; k < workData.pageVectorNOW[num2].Points.Count; k++)
				{
					cncPoint cncPoint2 = new cncPoint();
					cncPoint2.X = workData.pageVectorNOW[num2].Points[k].X;
					cncPoint2.Y = workData.pageVectorNOW[num2].Points[k].Y;
					groupPoint.Points.Add(cncPoint2);
				}
				wd.pageVectorNOW.Add(groupPoint);
			}
		}
	}

	private void printfAll_X_ADD(WorkData wd)
	{
	}

	private bool extraPoint(StreamWriter sw, WorkData wd, double extra, bool union, WorkData wd_new, bool rect = false)
	{
		if (Math.Abs(extra) < 0.0001)
		{
			deleteClosePoint_2(sw, wd_new, mWorkD.pri.glu.dbPointGap);
			return true;
		}
		double num = extra * (double)scale;
		int count = wd.pageVectorNOW.Count;
		int num2 = 0;
		subjects = new List<List<IntPoint>>();
		clips = new List<List<IntPoint>>();
		subjects.Clear();
		clips.Clear();
		WorkData workData = new WorkData();
		workData.pageVectorNOW = new List<GroupPoint>();
		WorkData workData2 = new WorkData();
		workData2.pageVectorNOW = new List<GroupPoint>();
		wd_new.pageVectorNOW.Clear();
		for (int i = 0; i < count; i++)
		{
			num2 = wd.pageVectorNOW[i].Points.Count - 1;
			if (num2 <= 0)
			{
				return false;
			}
			List<IntPoint> list = new List<IntPoint>(num2);
			List<IntPoint> list2 = new List<IntPoint>(num2);
			for (int j = 0; j < num2; j++)
			{
				cncPoint cncPoint2 = wd.pageVectorNOW[i].Points[j];
				IntPoint item = new IntPoint
				{
					X = (long)(cncPoint2.X * (double)scale),
					Y = (long)(cncPoint2.Y * (double)scale)
				};
				list.Add(item);
				list2.Add(item);
			}
			if (union)
			{
				subjects.Add(list);
				clips.Add(list2);
				continue;
			}
			subjects.Clear();
			subjects.Add(list);
			if (subjects.Count <= 0)
			{
				continue;
			}
			List<List<IntPoint>> list3 = new List<List<IntPoint>>();
			list3 = ((!(Math.Abs(extra) > 0.0001)) ? new List<List<IntPoint>>(subjects) : subjects.Offset((long)num));
			foreach (List<IntPoint> item2 in list3)
			{
				GroupPoint groupPoint = new GroupPoint();
				PolygonToPointFArray1(item2, scale, groupPoint);
				num2 = Enumerable.Count(item2);
				if (num2 > 2)
				{
					workData.pageVectorNOW.Add(groupPoint);
				}
			}
		}
		if (union && subjects.Count > 0)
		{
			List<List<IntPoint>> list4 = new List<List<IntPoint>>();
			Clipper clipper = new Clipper();
			clipper.AddPaths(subjects, PolyType.ptSubject, closed: true);
			clipper.AddPaths(clips, PolyType.ptClip, closed: true);
			if (solution == null)
			{
				solution = new List<List<IntPoint>>();
			}
			solution.Clear();
			if (clipper.Execute(GetClipType(), solution, GetPolyFillType(), GetPolyFillType()))
			{
				if (Math.Abs(extra) > 0.0001)
				{
					if (rect)
					{
						list4 = solution.Offset(num);
					}
					else
					{
						double miterLimit = 100.0;
						double arcTolerance = 0.25;
						ClipperOffset clipperOffset = new ClipperOffset(miterLimit, arcTolerance);
						clipperOffset.AddPaths(solution, JoinType.jtMiter, EndType.etClosedPolygon);
						clipperOffset.Execute(ref list4, num);
					}
				}
				else
				{
					list4 = new List<List<IntPoint>>(solution);
				}
				foreach (List<IntPoint> item3 in list4)
				{
					GroupPoint groupPoint = new GroupPoint();
					PolygonToPointFArray1(item3, scale, groupPoint);
					num2 = Enumerable.Count(item3);
					if (num2 > 2)
					{
						workData.pageVectorNOW.Add(groupPoint);
					}
				}
			}
		}
		copyPoint(workData, workData2);
		deleteSamePoint(workData2);
		deleteClosePoint_2(sw, workData2, mWorkD.pri.glu.dbPointGap);
		reverseWorkPoint(workData2, wd_new);
		findStartPos_2(sw, mWorkD, wd_new);
		return true;
	}

	private ClipType GetClipType()
	{
		return ClipType.ctUnion;
	}

	private PolyFillType GetPolyFillType()
	{
		return PolyFillType.pftNonZero;
	}

	private static PointF[] PolygonToPointFArray(List<IntPoint> pg, int scale)
	{
		PointF[] array = new PointF[pg.Count];
		for (int i = 0; i < pg.Count; i++)
		{
			array[i].X = (float)pg[i].X / (float)scale;
			array[i].Y = (float)pg[i].Y / (float)scale;
		}
		return array;
	}

	private void PolygonToPointFArray1(List<IntPoint> pg, int scale, GroupPoint mG)
	{
		PointF[] array = new PointF[pg.Count];
		for (int i = 0; i < pg.Count; i++)
		{
			cncPoint cncPoint2 = new cncPoint();
			cncPoint2.X = (double)pg[i].X / (double)scale;
			cncPoint2.Y = (double)pg[i].Y / (double)scale;
			mG.Points.Add(cncPoint2);
		}
		cncPoint cncPoint3 = new cncPoint();
		cncPoint3.X = (double)pg[0].X / (double)scale;
		cncPoint3.Y = (double)pg[0].Y / (double)scale;
		mG.Points.Add(cncPoint3);
	}

	private void findStartPos(StreamWriter sw, WorkData wd, WorkData wd_new)
	{
		for (int i = 0; i < wd_new.pageVectorNOW.Count; i++)
		{
			int index = ((wd_new.pageVectorNOW.Count <= wd.pageVectorNOW.Count) ? i : 0);
			cncPoint cncPoint2 = wd.pageVectorNOW[index].Points[0];
			double num = 10000.0;
			int num2 = 0;
			int num3 = 0;
			int index2 = 0;
			for (int j = 0; j < wd_new.pageVectorNOW.Count; j++)
			{
				num3 = wd_new.pageVectorNOW[j].Points.Count - 1;
				for (int k = 0; k < num3; k++)
				{
					cncPoint cncPoint3 = wd_new.pageVectorNOW[j].Points[k];
					double num4 = Math.Sqrt((cncPoint2.X - cncPoint3.X) * (cncPoint2.X - cncPoint3.X) + (cncPoint2.Y - cncPoint3.Y) * (cncPoint2.Y - cncPoint3.Y));
					if (num4 < num)
					{
						index2 = j;
						num2 = k;
						num = num4;
					}
				}
			}
			if (num2 > 0)
			{
				GroupPoint groupPoint = new GroupPoint();
				int j = num2;
				for (num3 = wd_new.pageVectorNOW[index2].Points.Count - 1; j < num3; j++)
				{
					cncPoint cncPoint4 = new cncPoint();
					cncPoint4.X = wd_new.pageVectorNOW[index2].Points[j].X;
					cncPoint4.Y = wd_new.pageVectorNOW[index2].Points[j].Y;
					groupPoint.Points.Add(cncPoint4);
				}
				for (j = 0; j < num2; j++)
				{
					cncPoint cncPoint5 = new cncPoint();
					cncPoint5.X = wd_new.pageVectorNOW[index2].Points[j].X;
					cncPoint5.Y = wd_new.pageVectorNOW[index2].Points[j].Y;
					groupPoint.Points.Add(cncPoint5);
				}
				cncPoint cncPoint6 = new cncPoint();
				cncPoint6.X = wd_new.pageVectorNOW[index2].Points[num2].X;
				cncPoint6.Y = wd_new.pageVectorNOW[index2].Points[num2].Y;
				groupPoint.Points.Add(cncPoint6);
				for (j = 0; j < wd_new.pageVectorNOW[index2].Points.Count; j++)
				{
					wd_new.pageVectorNOW[index2].Points[j].X = groupPoint.Points[j].X;
					wd_new.pageVectorNOW[index2].Points[j].Y = groupPoint.Points[j].Y;
				}
			}
		}
	}

	private void findStartPos_2(StreamWriter sw, WorkData wd, WorkData wd_new)
	{
		for (int i = 0; i < wd_new.pageVectorNOW.Count; i++)
		{
			double num = 10000.0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			if (!mWorkD.cur.bFindAngleMax && wd.pageVectorNOW.Count == wd_new.pageVectorNOW.Count)
			{
				for (int j = 0; j < wd.pageVectorNOW.Count; j++)
				{
					cncPoint cncPoint2 = wd.pageVectorNOW[j].Points[0];
					num3 = wd_new.pageVectorNOW[i].Points.Count - 1;
					for (int k = 0; k < num3; k++)
					{
						cncPoint cncPoint3 = wd_new.pageVectorNOW[i].Points[k];
						double num5 = Math.Sqrt((cncPoint2.X - cncPoint3.X) * (cncPoint2.X - cncPoint3.X) + (cncPoint2.Y - cncPoint3.Y) * (cncPoint2.Y - cncPoint3.Y));
						if (num5 < num)
						{
							num2 = k;
							num = num5;
						}
					}
				}
			}
			else
			{
				mWorkD.cur.bFindAngleMax = true;
				int num6 = 100;
				GroupPoint groupPoint = new GroupPoint();
				for (int j = 0; j < 100; j++)
				{
					cncPoint item = new cncPoint(0.0, -1.0);
					groupPoint.Points.Add(item);
				}
				double num7 = 1.0;
				int count = wd_new.pageVectorNOW[i].Points.Count;
				for (int k = 0; k < count - 1; k++)
				{
					cncPoint p = wd_new.pageVectorNOW[i].Points[k];
					cncPoint cncPoint4 = wd_new.pageVectorNOW[i].Points[k + 1];
					cncPoint p2 = wd_new.pageVectorNOW[i].Points[(k == count - 2) ? 1 : (k + 2)];
					double angle = getAngle(p, cncPoint4);
					double angle2 = getAngle(cncPoint4, p2);
					float num8 = (float)(angle * 180.0 / 3.1415926);
					float num9 = (float)(angle2 * 180.0 / 3.1415926);
					if (num8 < 0f)
					{
						num8 += 360f;
					}
					if (num9 < 0f)
					{
						num9 += 360f;
					}
					float value = num8 - num9;
					num7 = Math.Abs(value);
					if ((double)Math.Abs(value) > groupPoint.Points[0].X && Math.Abs(value) < 360f)
					{
						groupPoint.Points[0].X = num7;
						groupPoint.Points[0].Y = k + 1;
						bubble_sort(groupPoint, num6);
					}
				}
				num = 10000.0;
				for (int j = 0; j < num6; j++)
				{
					if (!(groupPoint.Points[j].X > 10.0))
					{
						continue;
					}
					count = (int)groupPoint.Points[j].Y;
					cncPoint cncPoint2 = wd_new.pageVectorNOW[i].Points[count];
					for (int k = 0; k < wd.pageVectorNOW.Count; k++)
					{
						cncPoint cncPoint3 = wd.pageVectorNOW[k].Points[0];
						double num5 = Math.Sqrt((cncPoint2.X - cncPoint3.X) * (cncPoint2.X - cncPoint3.X) + (cncPoint2.Y - cncPoint3.Y) * (cncPoint2.Y - cncPoint3.Y));
						if (num5 < num)
						{
							num2 = count;
							num = num5;
						}
					}
				}
			}
			if (num2 > 0)
			{
				GroupPoint groupPoint2 = new GroupPoint();
				int j = num2;
				num4 = i;
				for (num3 = wd_new.pageVectorNOW[num4].Points.Count - 1; j < num3; j++)
				{
					cncPoint cncPoint5 = new cncPoint();
					cncPoint5.X = wd_new.pageVectorNOW[num4].Points[j].X;
					cncPoint5.Y = wd_new.pageVectorNOW[num4].Points[j].Y;
					groupPoint2.Points.Add(cncPoint5);
				}
				for (j = 0; j < num2; j++)
				{
					cncPoint cncPoint6 = new cncPoint();
					cncPoint6.X = wd_new.pageVectorNOW[num4].Points[j].X;
					cncPoint6.Y = wd_new.pageVectorNOW[num4].Points[j].Y;
					groupPoint2.Points.Add(cncPoint6);
				}
				cncPoint cncPoint7 = new cncPoint();
				cncPoint7.X = wd_new.pageVectorNOW[num4].Points[num2].X;
				cncPoint7.Y = wd_new.pageVectorNOW[num4].Points[num2].Y;
				groupPoint2.Points.Add(cncPoint7);
				for (j = 0; j < wd_new.pageVectorNOW[num4].Points.Count; j++)
				{
					wd_new.pageVectorNOW[num4].Points[j].X = groupPoint2.Points[j].X;
					wd_new.pageVectorNOW[num4].Points[j].Y = groupPoint2.Points[j].Y;
				}
			}
		}
	}

	private void findStartPos_angle(StreamWriter sw, WorkData wd, WorkData wd_new)
	{
		for (int i = 0; i < wd_new.pageVectorNOW.Count; i++)
		{
			double num = 10000.0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			int j;
			for (j = 0; j < wd.pageVectorNOW.Count; j++)
			{
				cncPoint cncPoint2 = wd.pageVectorNOW[j].Points[0];
				num3 = wd_new.pageVectorNOW[i].Points.Count - 1;
				for (int k = 0; k < num3; k++)
				{
					cncPoint cncPoint3 = wd_new.pageVectorNOW[i].Points[k];
					double num5 = Math.Sqrt((cncPoint2.X - cncPoint3.X) * (cncPoint2.X - cncPoint3.X) + (cncPoint2.Y - cncPoint3.Y) * (cncPoint2.Y - cncPoint3.Y));
					if (num5 < num)
					{
						num2 = k;
						num = num5;
					}
				}
			}
			if (num2 <= 0)
			{
				continue;
			}
			int num6 = 15;
			num4 = i;
			if (num2 > num6 && num2 < wd_new.pageVectorNOW[num4].Points.Count - num6)
			{
				int num7 = num2 - num6;
				int num8 = num2 + num6;
				int num9 = -1;
				cncPoint p = wd_new.pageVectorNOW[num4].Points[num7];
				cncPoint p2 = wd_new.pageVectorNOW[num4].Points[num7 + 1];
				cncPoint p3 = wd_new.pageVectorNOW[num4].Points[num8];
				cncPoint p4 = wd_new.pageVectorNOW[num4].Points[num8 - 1];
				double angle = getAngle(p, p2);
				double angle2 = getAngle(p3, p4);
				float num10 = (float)(angle * 180.0 / 3.1415926);
				float num11 = (float)(angle2 * 180.0 / 3.1415926);
				float value = (float)((angle2 - angle) * 180.0 / 3.1415926);
				if (Math.Abs(value) > 10f)
				{
					double num12 = wd_new.pageVectorNOW[num4].Points[num7].X;
					double num13 = wd_new.pageVectorNOW[num4].Points[num7].Y;
					double num14 = wd_new.pageVectorNOW[num4].Points[num7 + 1].X;
					double num15 = wd_new.pageVectorNOW[num4].Points[num7 + 1].Y;
					double num16 = wd_new.pageVectorNOW[num4].Points[num8].X;
					double num17 = wd_new.pageVectorNOW[num4].Points[num8].Y;
					double num18 = wd_new.pageVectorNOW[num4].Points[num8 - 1].X;
					double num19 = wd_new.pageVectorNOW[num4].Points[num8 - 1].Y;
					double num20 = ((num14 - num12) * (num16 - num18) * (num17 - num13) - num16 * (num14 - num12) * (num17 - num19) + num12 * (num15 - num13) * (num16 - num18)) / ((num15 - num13) * (num16 - num18) - (num14 - num12) * (num17 - num19));
					double num21 = ((num15 - num13) * (num17 - num19) * (num16 - num12) - num17 * (num15 - num13) * (num16 - num18) + num13 * (num14 - num12) * (num17 - num19)) / ((num14 - num12) * (num17 - num19) - (num15 - num13) * (num16 - num18));
					num = 10000.0;
					cncPoint cncPoint2 = new cncPoint(num20, num21);
					for (int k = num7; k < num8; k++)
					{
						cncPoint cncPoint3 = wd_new.pageVectorNOW[num4].Points[k];
						double num5 = Math.Sqrt((cncPoint2.X - cncPoint3.X) * (cncPoint2.X - cncPoint3.X) + (cncPoint2.Y - cncPoint3.Y) * (cncPoint2.Y - cncPoint3.Y));
						if (num5 < num)
						{
							num2 = k;
							num = num5;
						}
					}
				}
			}
			GroupPoint groupPoint = new GroupPoint();
			j = num2;
			for (num3 = wd_new.pageVectorNOW[num4].Points.Count - 1; j < num3; j++)
			{
				cncPoint cncPoint4 = new cncPoint();
				cncPoint4.X = wd_new.pageVectorNOW[num4].Points[j].X;
				cncPoint4.Y = wd_new.pageVectorNOW[num4].Points[j].Y;
				groupPoint.Points.Add(cncPoint4);
			}
			for (j = 0; j < num2; j++)
			{
				cncPoint cncPoint5 = new cncPoint();
				cncPoint5.X = wd_new.pageVectorNOW[num4].Points[j].X;
				cncPoint5.Y = wd_new.pageVectorNOW[num4].Points[j].Y;
				groupPoint.Points.Add(cncPoint5);
			}
			cncPoint cncPoint6 = new cncPoint();
			cncPoint6.X = wd_new.pageVectorNOW[num4].Points[num2].X;
			cncPoint6.Y = wd_new.pageVectorNOW[num4].Points[num2].Y;
			groupPoint.Points.Add(cncPoint6);
			for (j = 0; j < wd_new.pageVectorNOW[num4].Points.Count; j++)
			{
				wd_new.pageVectorNOW[num4].Points[j].X = groupPoint.Points[j].X;
				wd_new.pageVectorNOW[num4].Points[j].Y = groupPoint.Points[j].Y;
			}
		}
	}

	private void dasanWorkPoint(WorkData wd, WorkData wd_new, double split = 0.5, bool bEndSegment = false)
	{
		if (wd_new.pageVectorNOW == null)
		{
			wd_new.pageVectorNOW = new List<GroupPoint>();
		}
		else
		{
			wd_new.pageVectorNOW.Clear();
		}
		if (mWorkD.pri.glu.dbPointGap > split)
		{
			split = mWorkD.pri.glu.dbPointGap + 0.1;
		}
		double num = 0.0;
		for (int i = 0; i < wd.pageVectorNOW.Count; i++)
		{
			GroupPoint groupPoint = new GroupPoint();
			for (int j = 0; j < wd.pageVectorNOW[i].Points.Count; j++)
			{
				cncPoint cncPoint2 = new cncPoint();
				cncPoint cncPoint3 = new cncPoint();
				cncPoint cncPoint4 = new cncPoint();
				cncPoint2.X = wd.pageVectorNOW[i].Points[j].X;
				cncPoint2.Y = wd.pageVectorNOW[i].Points[j].Y;
				if (j == wd.pageVectorNOW[i].Points.Count - 1)
				{
					cncPoint3.X = wd.pageVectorNOW[i].Points[0].X;
					cncPoint3.Y = wd.pageVectorNOW[i].Points[0].Y;
				}
				else
				{
					cncPoint3.X = wd.pageVectorNOW[i].Points[j + 1].X;
					cncPoint3.Y = wd.pageVectorNOW[i].Points[j + 1].Y;
				}
				if (bEndSegment && wd.pageVectorNOW[i].Points.Count > 5 && j < wd.pageVectorNOW[i].Points.Count - 5)
				{
					groupPoint.Points.Add(cncPoint2);
					continue;
				}
				double num2 = Math.Sqrt((cncPoint3.X - cncPoint2.X) * (cncPoint3.X - cncPoint2.X) + (cncPoint3.Y - cncPoint2.Y) * (cncPoint3.Y - cncPoint2.Y));
				num = num2 / split;
				if (num < 2.1)
				{
					groupPoint.Points.Add(cncPoint2);
					groupPoint.Points.Add(cncPoint3);
					continue;
				}
				double num3 = (cncPoint3.X - cncPoint2.X) / num;
				double num4 = (cncPoint3.Y - cncPoint2.Y) / num;
				for (int k = 0; k < (int)(num - 1.0); k++)
				{
					cncPoint cncPoint5 = new cncPoint();
					cncPoint5.X = cncPoint2.X + num3 * (double)k;
					cncPoint5.Y = cncPoint2.Y + num4 * (double)k;
					groupPoint.Points.Add(cncPoint5);
					cncPoint4.X = cncPoint2.X + num3 * (double)k;
					cncPoint4.Y = cncPoint2.Y + num4 * (double)k;
				}
				groupPoint.Points.Add(cncPoint3);
			}
			wd_new.pageVectorNOW.Add(groupPoint);
		}
	}

	private void reverseWorkPoint(WorkData wd, WorkData wd_new)
	{
		if (wd_new.pageVectorNOW == null)
		{
			wd_new.pageVectorNOW = new List<GroupPoint>();
		}
		else
		{
			wd_new.pageVectorNOW.Clear();
		}
		for (int i = 0; i < wd.pageVectorNOW.Count; i++)
		{
			GroupPoint groupPoint = new GroupPoint();
			groupPoint.Selected = wd.pageVectorNOW[i].Selected;
			groupPoint.IndividualPoints = wd.pageVectorNOW[i].IndividualPoints;
			groupPoint.nDYIndex = wd.pageVectorNOW[i].nDYIndex;
			for (int num = wd.pageVectorNOW[i].Points.Count - 1; num >= 0; num--)
			{
				cncPoint cncPoint2 = new cncPoint();
				cncPoint2.X = wd.pageVectorNOW[i].Points[num].X;
				cncPoint2.Y = wd.pageVectorNOW[i].Points[num].Y;
				groupPoint.Points.Add(cncPoint2);
			}
			wd_new.pageVectorNOW.Add(groupPoint);
		}
	}

	private void reverseWorkPoint(WorkData wd, int pageVectorNOW_no = 0)
	{
		for (int i = 0; i < wd.pageVectorNOW[pageVectorNOW_no].Points.Count / 2; i++)
		{
			cncPoint cncPoint2 = new cncPoint();
			cncPoint cncPoint3 = new cncPoint();
			int index = wd.pageVectorNOW[pageVectorNOW_no].Points.Count - 1 - i;
			cncPoint2.X = wd.pageVectorNOW[pageVectorNOW_no].Points[i].X;
			cncPoint2.Y = wd.pageVectorNOW[pageVectorNOW_no].Points[i].Y;
			wd.pageVectorNOW[pageVectorNOW_no].Points[i].X = wd.pageVectorNOW[pageVectorNOW_no].Points[index].X;
			wd.pageVectorNOW[pageVectorNOW_no].Points[i].Y = wd.pageVectorNOW[pageVectorNOW_no].Points[index].Y;
			wd.pageVectorNOW[pageVectorNOW_no].Points[index].X = cncPoint2.X;
			wd.pageVectorNOW[pageVectorNOW_no].Points[index].Y = cncPoint2.Y;
		}
	}

	private int getCountEarlyOff(WorkData wd, int pageVectorNOW_no = 0)
	{
		int num = wd.pageVectorNOW[pageVectorNOW_no].Points.Count;
		if (mWorkD.pri.pri.dbDisEarlyOff < 0.1)
		{
			return num;
		}
		if (num < 10)
		{
			return num;
		}
		double num2 = 0.0;
		double num3 = 0.0;
		for (int num4 = wd.pageVectorNOW[pageVectorNOW_no].Points.Count - 1; num4 > num / 2; num4--)
		{
			cncPoint cncPoint2 = new cncPoint();
			cncPoint cncPoint3 = new cncPoint();
			cncPoint2.X = wd.pageVectorNOW[pageVectorNOW_no].Points[num4].X;
			cncPoint2.Y = wd.pageVectorNOW[pageVectorNOW_no].Points[num4].Y;
			cncPoint3.X = wd.pageVectorNOW[pageVectorNOW_no].Points[num4 - 1].X;
			cncPoint3.Y = wd.pageVectorNOW[pageVectorNOW_no].Points[num4 - 1].Y;
			num2 = Math.Sqrt((cncPoint2.X - cncPoint3.X) * (cncPoint2.X - cncPoint3.X) + (cncPoint2.Y - cncPoint3.Y) * (cncPoint2.Y - cncPoint3.Y));
			num3 += num2;
			if (num3 + 0.01 > mWorkD.pri.pri.dbDisEarlyOff)
			{
				num = num4 + 1;
				break;
			}
		}
		return num;
	}

	private void timer1_Tick(object sender, EventArgs e)
	{
		timer_draw.Stop();
		if (mWorkD.cal.let.iSideLineSel < 2)
		{
			drawView_letter(mWorkD.cal.let.iSideLineSel, mWorkD.cal.let.bPrintDir);
		}
		else
		{
			StreamWriter sw = null;
			getSpecialShape(sw);
		}
		update_page_shell = false;
	}

	private void tabControl3_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (!update_page_shell)
		{
			update_page_shell = true;
			timer_draw.Start();
		}
	}

	private void tabControl3_DrawItem(object sender, DrawItemEventArgs e)
	{
		SolidBrush brush;
		SolidBrush brush2;
		if (e.Index == tabControl3.SelectedIndex)
		{
			brush = new SolidBrush(Color.Wheat);
			brush2 = new SolidBrush(Color.Red);
		}
		else
		{
			brush = new SolidBrush(Color.SeaShell);
			brush2 = new SolidBrush(Color.Blue);
		}
		StringFormat stringFormat = new StringFormat();
		stringFormat.Alignment = StringAlignment.Center;
		stringFormat.LineAlignment = StringAlignment.Center;
		StringFormat format = stringFormat;
		Rectangle tabRect = tabControl3.GetTabRect(e.Index);
		e.Graphics.FillRectangle(brush, tabRect);
		if (bEngLanguage)
		{
			e.Graphics.DrawString(tabControl3.TabPages[e.Index].Text, new Font("微软雅黑", 9f, FontStyle.Bold), brush2, tabRect, format);
		}
		else
		{
			e.Graphics.DrawString(tabControl3.TabPages[e.Index].Text, new Font("微软雅黑", 10f, FontStyle.Bold), brush2, tabRect, format);
		}
	}

	public void showProgressInfo(string str, bool bNull = false, int iCurLayer = 0)
	{
		TextBox textBox = textBox98;
		switch (tabControl3.SelectedIndex)
		{
		case 0:
			textBox = textBox98;
			break;
		case 1:
			textBox = textBox2;
			break;
		case 2:
			textBox = textBox3;
			break;
		case 3:
			textBox = textBox4;
			break;
		case 4:
			textBox = textBox5;
			break;
		case 5:
			textBox = textBox32;
			break;
		case 6:
			textBox = textBox60;
			break;
		case 7:
			textBox = textBox79;
			break;
		}
		if (bNull)
		{
			switch (tabControl3.SelectedIndex)
			{
			case 0:
				progressBar1.Maximum = (int)(mWorkD.cal.let.dbHeightShell / mWorkD.cal.let.dbHeightLayer);
				progressBar1.Minimum = 0;
				progressBar1.Step = 1;
				progressBar1.Value = 0;
				break;
			case 1:
				progressBar2.Maximum = (int)(mWorkD.cal.let.dbHeightShell / mWorkD.cal.let.dbHeightLayer);
				progressBar2.Minimum = 0;
				progressBar2.Step = 1;
				progressBar2.Value = 0;
				break;
			case 2:
				progressBar3.Maximum = (int)(mWorkD.cal.let.dbHeightShell / mWorkD.cal.let.dbHeightLayer);
				progressBar3.Minimum = 0;
				progressBar3.Step = 1;
				progressBar3.Value = 0;
				break;
			case 3:
				progressBar4.Maximum = (int)(mWorkD.cal.let.dbHeightShell / mWorkD.cal.let.dbHeightLayer);
				progressBar4.Minimum = 0;
				progressBar4.Step = 1;
				progressBar4.Value = 0;
				break;
			case 4:
				progressBar5.Maximum = (int)(mWorkD.cal.let.dbHeightShell / mWorkD.cal.let.dbHeightLayer);
				progressBar5.Minimum = 0;
				progressBar5.Step = 1;
				progressBar5.Value = 0;
				break;
			case 5:
				progressBar6.Maximum = (int)(mWorkD.cal.let.dbHeightShell / mWorkD.cal.let.dbHeightLayer);
				progressBar6.Minimum = 0;
				progressBar6.Step = 1;
				progressBar6.Value = 0;
				break;
			case 6:
				progressBar8.Maximum = (int)(mWorkD.cal.let.dbHeightShell / mWorkD.cal.let.dbHeightLayer);
				progressBar8.Minimum = 0;
				progressBar8.Step = 1;
				progressBar8.Value = 0;
				break;
			case 7:
				progressBar7.Maximum = (int)(mWorkD.cal.let.dbHeightShell / mWorkD.cal.let.dbHeightLayer);
				progressBar7.Minimum = 0;
				progressBar7.Step = 1;
				progressBar7.Value = 0;
				break;
			}
			textBox.Text = str + "\r\n";
		}
		else
		{
			textBox.AppendText(str + "\r\n");
			textBox.ScrollToCaret();
		}
		if (iCurLayer > 0)
		{
			switch (tabControl3.SelectedIndex)
			{
			case 0:
				progressBar1.Value = ((iCurLayer < progressBar1.Maximum) ? iCurLayer : progressBar1.Maximum);
				break;
			case 1:
				progressBar2.Value = ((iCurLayer < progressBar2.Maximum) ? iCurLayer : progressBar2.Maximum);
				break;
			case 2:
				progressBar3.Value = ((iCurLayer < progressBar3.Maximum) ? iCurLayer : progressBar3.Maximum);
				break;
			case 3:
				progressBar4.Value = ((iCurLayer < progressBar4.Maximum) ? iCurLayer : progressBar4.Maximum);
				break;
			case 4:
				progressBar5.Value = ((iCurLayer < progressBar5.Maximum) ? iCurLayer : progressBar5.Maximum);
				break;
			case 5:
				progressBar6.Value = ((iCurLayer < progressBar6.Maximum) ? iCurLayer : progressBar6.Maximum);
				break;
			case 6:
				progressBar8.Value = ((iCurLayer < progressBar8.Maximum) ? iCurLayer : progressBar8.Maximum);
				break;
			case 7:
				progressBar7.Value = ((iCurLayer < progressBar7.Maximum) ? iCurLayer : progressBar7.Maximum);
				break;
			}
		}
	}

	private void button1_Click(object sender, EventArgs e)
	{
		TextComponentGet();
		getCurLayerNum();
		setColorLayerGlue();
		mWorkD.cur.bEngLanguage = bEngLanguage;
		fv.m_WD = mWorkD;
		if (mWorkD.cal.let.iSideLineSel == 2)
		{
			fv.special_shape = true;
		}
		else
		{
			fv.special_shape = false;
		}
		fv.layer_color = true;
		fv.m_special = mWorkSpecial;
		fv.timer_draw.Start();
		fv.StartPosition = FormStartPosition.Manual;
		fv.DesktopLocation = new Point(700, 200);
		fv.ShowDialog();
	}

	private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (bEngFunc)
		{
			bEngFunc = false;
			return;
		}
		if (comboBox2.SelectedIndex == 0)
		{
			mWorkD.cal.let.dbWidthSide = 0.0;
			mWorkD.cal.let.dbHeightTop = 0.0;
			mWorkD.cal.let.dbHeightLow = 0.0;
		}
		else if (comboBox2.SelectedIndex == 1 && mWorkD.cal.let.dbWidthSide < 0.1)
		{
			mWorkD.cal.let.dbWidthSide = 5.0;
			mWorkD.cal.let.dbHeightTop = 2.0;
			mWorkD.cal.let.dbHeightLow = 10.0;
		}
		textBox8.Text = mWorkD.cal.let.dbWidthSide.ToString();
		textBox10.Text = mWorkD.cal.let.dbHeightTop.ToString();
		textBox9.Text = mWorkD.cal.let.dbHeightLow.ToString();
		mWorkD.cal.let.iSideLineSel = comboBox2.SelectedIndex;
		mWorkD.cal.let.bPrintDir = (radioButton1.Checked ? true : false);
		drawView_letter(mWorkD.cal.let.iSideLineSel, !mWorkD.cal.let.bPrintDir, mWorkSpecial);
	}

	private List<GroupPoint> GetVectorDXF(string FileNAME)
	{
		DXFDocument dXFDocument = new DXFDocument();
		dXFDocument.Load(FileNAME);
		List<GroupPoint> list = new List<GroupPoint>();
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		double num7 = 99999.0;
		double num8 = -99999.0;
		double num9 = 0.0;
		double num10 = 99999.0;
		double num11 = -99999.0;
		double num12 = 0.0;
		foreach (DXFEntity entity in dXFDocument.Entities)
		{
			bool flag = false;
			if (entity.GetType() == typeof(DXFLWPolyLine))
			{
				flag = true;
				num++;
				DXFLWPolyLine dXFLWPolyLine = (DXFLWPolyLine)entity;
				List<cncPoint> list2 = new List<cncPoint>();
				foreach (DXFLWPolyLine.Element element in dXFLWPolyLine.Elements)
				{
					list2.Add(new cncPoint(element.Vertex.X.Value, element.Vertex.Y.Value));
				}
				list.Add(new GroupPoint(list2));
				list2 = new List<cncPoint>();
			}
			if (entity.GetType() == typeof(DXFPolyLine))
			{
				flag = true;
				num2++;
				DXFPolyLine dXFPolyLine = (DXFPolyLine)entity;
				List<cncPoint> list2 = new List<cncPoint>();
				foreach (DXFVertex child in dXFPolyLine.Children)
				{
					if (child.GetType() == typeof(DXFVertex) && child.Location.X.HasValue && child.Location.Y.HasValue)
					{
						list2.Add(new cncPoint(child.Location.X.Value, child.Location.Y.Value));
					}
				}
				list.Add(new GroupPoint(list2));
				list2 = new List<cncPoint>();
			}
			if (entity.GetType() == typeof(DXFLine))
			{
				flag = true;
				num3++;
				DXFLine dXFLine = (DXFLine)entity;
				List<cncPoint> list2 = new List<cncPoint>();
				list2.Add(new cncPoint(dXFLine.Start.X.Value, dXFLine.Start.Y.Value));
				list2.Add(new cncPoint(dXFLine.End.X.Value, dXFLine.End.Y.Value));
				list.Add(new GroupPoint(list2));
				list2 = new List<cncPoint>();
			}
			if (entity.GetType() == typeof(DXFSpline))
			{
				flag = true;
				num5++;
				DXFSpline dXFSpline = (DXFSpline)entity;
				List<cncPoint> list2 = new List<cncPoint>();
				foreach (DXFPoint controlPoint in dXFSpline.ControlPoints)
				{
					list2.Add(new cncPoint(controlPoint.X.Value, controlPoint.Y.Value));
				}
				list.Add(new GroupPoint(list2));
				list2 = new List<cncPoint>();
			}
			if (entity.GetType() == typeof(DXFCircle))
			{
				flag = true;
				num4++;
				DXFCircle dXFCircle = (DXFCircle)entity;
				double num13 = dXFCircle.Center.X.Value;
				double num14 = dXFCircle.Center.Y.Value;
				float num15 = (float)dXFCircle.Radius;
				double num16 = GetAngleArcSegment((decimal)num15, 0.1m);
				if (num16 < 1.0)
				{
					num16 = 1.0;
				}
				int num17 = 360 / (int)num16;
				List<cncPoint> list2 = new List<cncPoint>();
				for (int i = 0; i < num17; i++)
				{
					float num18 = num15 * (float)Math.Cos((float)Math.PI * 2f / (float)num17 * (float)i);
					float num19 = num15 * (float)Math.Sin((float)Math.PI * 2f / (float)num17 * (float)i);
					list2.Add(new cncPoint(num13 + (double)num18, num14 + (double)num19));
				}
				list2.Add(new cncPoint(list2[0].X, list2[0].Y));
				list.Add(new GroupPoint(list2));
				list2 = new List<cncPoint>();
			}
			if (entity.GetType() == typeof(DXFArc))
			{
				flag = true;
				num6++;
				DXFArc dXFArc = (DXFArc)entity;
				double num13 = dXFArc.Center.X.Value;
				double num14 = dXFArc.Center.Y.Value;
				double radius = dXFArc.Radius;
				double startAngle = dXFArc.StartAngle;
				double num20 = dXFArc.EndAngle;
				if (startAngle > num20)
				{
					num20 += 360.0;
				}
				float num21 = (float)GetAngleArcSegment((decimal)radius, 0.1m);
				List<cncPoint> list2 = new List<cncPoint>();
				double num22 = startAngle;
				while (num22 < num20)
				{
					double num16 = num22 * Math.PI / 180.0;
					double num23 = num13 + radius * Math.Cos(num16);
					double num24 = num14 + radius * Math.Sin(num16);
					list2.Add(new cncPoint(num23, num24));
					num22 += (double)num21;
					if (num22 > num20)
					{
						double num25 = num20 * Math.PI / 180.0;
						double num26 = num13 + radius * Math.Cos(num25);
						double num27 = num14 + radius * Math.Sin(num25);
						list2.Add(new cncPoint(num26, num27));
					}
				}
				list.Add(new GroupPoint(list2));
				list2 = new List<cncPoint>();
			}
			if (flag)
			{
			}
		}
		foreach (GroupPoint item in list)
		{
			foreach (cncPoint point in item.Points)
			{
				if (point.X < num7)
				{
					num7 = point.X;
				}
				if (point.Y < num10)
				{
					num10 = point.Y;
				}
				if (point.X > num8)
				{
					num8 = point.X;
				}
				if (point.Y > num11)
				{
					num11 = point.Y;
				}
			}
		}
		num9 = num8 - num7;
		num12 = num11 - num10;
		return list;
	}

	private double GetAngleArcSegment(decimal Radius, decimal maxLenght)
	{
		return Math.Asin((double)maxLenght / 2.0 / (double)Radius) * 180.0 / Math.PI;
	}

	private void button20_Click(object sender, EventArgs e)
	{
		string text = "";
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.CheckFileExists = true;
		openFileDialog.Multiselect = false;
		openFileDialog.Title = "DXF文件选择";
		openFileDialog.Filter = "DXF (*.dxf)|*.dxf";
		openFileDialog.FilterIndex = 2;
		openFileDialog.RestoreDirectory = true;
		if (openFileDialog.ShowDialog() == DialogResult.OK)
		{
			text = openFileDialog.FileName;
		}
		if (!File.Exists(text))
		{
			return;
		}
		mWorkD.pageVectorNOW = GetVectorDXF(text);
		mWorkD.pageImageNOW = null;
		deleteSamePoint(mWorkD);
		for (int i = 0; i < mWorkD.pageVectorNOW.Count; i++)
		{
			for (int j = 0; j < mWorkD.pageVectorNOW[i].Points.Count; j++)
			{
				mWorkD.pageVectorNOW[i].Points[j].X += 500.0;
				mWorkD.pageVectorNOW[i].Points[j].Y -= 100.0;
			}
			if (i == 4 || i == 5 || i == 6)
			{
				mWorkD.pageVectorNOW[i].Selected = true;
			}
		}
		mWorkDG.pageVectorNOW = new List<GroupPoint>();
		List<dsData> list = new List<dsData>();
		for (int k = 0; k < mWorkD.pageVectorNOW.Count; k++)
		{
			if (mWorkD.pageVectorNOW[k].Selected)
			{
				GroupPoint groupPoint = new GroupPoint();
				for (int l = 0; l < mWorkD.pageVectorNOW[k].Points.Count; l++)
				{
					cncPoint cncPoint2 = new cncPoint();
					cncPoint2.X = mWorkD.pageVectorNOW[k].Points[l].X;
					cncPoint2.Y = mWorkD.pageVectorNOW[k].Points[l].Y;
					groupPoint.Points.Add(cncPoint2);
				}
				mWorkDG.pageVectorNOW.Add(groupPoint);
				mWorkDG.pageVectorNOW[k].Selected = mWorkD.pageVectorNOW[k].Selected;
				continue;
			}
			List<Vector2> list2 = new List<Vector2>(mWorkD.pageVectorNOW[k].Points.Count);
			PointF[] array = new PointF[mWorkD.pageVectorNOW[k].Points.Count];
			array = mWorkD.pageVectorNOW[k].GetArray();
			for (int l = 0; l < mWorkD.pageVectorNOW[k].Points.Count; l++)
			{
				list2.Add(new Vector2(array[l].X, array[l].Y));
			}
			List<Vector2> list3 = new List<Vector2>(list2.Count);
			for (int m = 0; m < list2.Count; m++)
			{
				list3.Add(list2[m]);
			}
			if (list2[0] == list3[list2.Count - 1])
			{
				for (int m = 0; m < 3; m++)
				{
					list3.Add(list2[m]);
				}
			}
			int count = list3.Count;
			int num = 8 * count;
			List<double> list4 = new List<double>(count + 1);
			for (int m = 0; m < count + 1; m++)
			{
				list4.Add(1.0);
			}
			List<Vector2> list5 = new List<Vector2>(num);
			for (int m = 0; m < num; m++)
			{
				list5.Add(default);
			}
			rbsplinu(count, 4, num, list3, list4, list5);
			GroupPoint groupPoint2 = new GroupPoint();
			for (int n = 0; n < list5.Count; n++)
			{
				cncPoint cncPoint3 = new cncPoint();
				cncPoint3.X = list5[n].x;
				cncPoint3.Y = list5[n].y;
				groupPoint2.Points.Add(cncPoint3);
			}
			mWorkDG.pageVectorNOW.Add(groupPoint2);
			mWorkDG.pageVectorNOW[k].Selected = mWorkD.pageVectorNOW[k].Selected;
		}
	}

	public List<double> rbasis(int c, double t, int npts, List<double> x, List<double> h)
	{
		int num = npts + c;
		List<double> list = new List<double>(num);
		for (int i = 0; i < num; i++)
		{
			list.Add(0.0);
		}
		for (int i = 0; i < num - 1; i++)
		{
			if (t >= x[i] && t < x[i + 1])
			{
				list[i] = 1.0;
			}
		}
		for (int j = 2; j <= c; j++)
		{
			for (int i = 0; i < num - j; i++)
			{
				if (list[i] != 0.0)
				{
					list[i] = (t - x[i]) * list[i] / (x[i + j - 1] - x[i]);
				}
				if (list[i + 1] != 0.0)
				{
					list[i] += (x[i + j] - t) * list[i + 1] / (x[i + j] - x[i + 1]);
				}
			}
		}
		if (t >= x[num - 1])
		{
			list[npts - 1] = 1.0;
		}
		double num2 = 0.0;
		for (int i = 0; i < npts; i++)
		{
			num2 += list[i] * h[i];
		}
		List<double> list2 = new List<double>(npts);
		for (int i = 0; i < num; i++)
		{
			list2.Add(0.0);
		}
		if (num2 != 0.0)
		{
			for (int i = 0; i < npts; i++)
			{
				list2[i] = list[i] * h[i] / num2;
			}
		}
		return list2;
	}

	public void rbspline(int npts, int k, int p1, List<Vector2> b, List<double> h, List<Vector2> p)
	{
		int num = npts + k;
		List<double> list = new List<double>(npts + k);
		for (int i = 0; i < npts + k; i++)
		{
			list.Add(i);
		}
		double num2 = list[0];
		double num3 = (list[num - 1] - num2) / (double)(p1 - 1);
		for (int j = 0; j < p.Count; j++)
		{
			if (list[num - 1] - num2 < 5E-06)
			{
				num2 = list[num - 1];
			}
			List<double> list2 = rbasis(k, num2, npts, list, h);
			for (int i = 0; i < npts; i++)
			{
				p[j] += b[i] * list2[i];
			}
			num2 += num3;
		}
	}

	public void rbsplinu(int npts, int k, int p1, List<Vector2> b, List<double> h, List<Vector2> p)
	{
		int num = npts + k;
		List<double> list = new List<double>(npts + k);
		for (int i = 0; i < npts + k; i++)
		{
			list.Add(i);
		}
		double num2 = k - 1;
		double num3 = (double)(npts - k + 1) / (double)(p1 - 1);
		for (int j = 0; j < p.Count; j++)
		{
			if (list[num - 1] - num2 < 5E-06)
			{
				num2 = list[num - 1];
			}
			List<double> list2 = rbasis(k, num2, npts, list, h);
			for (int i = 0; i < npts; i++)
			{
				p[j] += b[i] * list2[i];
			}
			num2 += num3;
		}
	}

	private void button12_Click(object sender, EventArgs e)
	{
		if (bProgressBar)
		{
			if (!bEngLanguage)
			{
				MessageBox.Show("计算路径未完成，请耐心等待");
			}
			else
			{
				MessageBox.Show("calculate route is not finished.");
			}
			return;
		}
		TextComponentGet();
		ff.getPara(mWorkD);
		ff.StartPosition = FormStartPosition.Manual;
		ff.DesktopLocation = new Point(700, 200);
		ff.ShowDialog();
		ff.setPara(ref mWorkD);
		if (mWorkD.cur.bUpdatePara)
		{
			writeGcodePara();
			TextComponentSet();
			mWorkD.cur.bUpdatePara = false;
		}
	}

	private void checkBox1_CheckedChanged(object sender, EventArgs e)
	{
		if (checkBox1.Checked)
		{
			checkBox14.Checked = false;
			checkBox8.Checked = false;
			checkBox11.Checked = false;
			mWorkD.cal.bot.dbHeight = 0.6;
			mWorkD.cal.bot.dbHeight2 = 1.5;
			textBox97.Text = mWorkD.cal.bot.dbHeight.ToString();
			textBox71.Text = mWorkD.cal.bot.dbHeight2.ToString();
			mWorkD.cal.pre.dbCurlHeight = 0.3;
			textBox63.Text = mWorkD.cal.pre.dbCurlHeight.ToString();
			setFillVisible();
		}
		else
		{
			setFillVisible(en: false);
		}
	}

	private void checkBox15_CheckedChanged(object sender, EventArgs e)
	{
		if (checkBox15.Checked)
		{
			checkBox14.Checked = false;
			checkBox8.Checked = false;
		}
	}

	private void checkBox8_CheckedChanged(object sender, EventArgs e)
	{
		if (checkBox8.Checked)
		{
			checkBox1.Checked = false;
			checkBox15.Checked = false;
			checkBox14.Checked = false;
			checkBox11.Checked = true;
			checkBox9.Checked = false;
			mWorkD.cal.bot.dbHeight = 1.2;
			textBox97.Text = mWorkD.cal.bot.dbHeight.ToString();
			mWorkD.cal.pre.dbCurlHeight = 1.2;
			textBox63.Text = mWorkD.cal.pre.dbCurlHeight.ToString();
			setFillVisible(en: false);
		}
		else
		{
			checkBox11.Checked = false;
			mWorkD.cal.pre.dbCurlHeight = 0.3;
			textBox63.Text = mWorkD.cal.pre.dbCurlHeight.ToString();
		}
	}

	private void checkBox14_CheckedChanged(object sender, EventArgs e)
	{
		if (checkBox14.Checked)
		{
			checkBox1.Checked = false;
			checkBox15.Checked = false;
			checkBox8.Checked = false;
			checkBox11.Checked = false;
			mWorkD.cal.bot.dbHeight = 1.2;
			textBox97.Text = mWorkD.cal.bot.dbHeight.ToString();
			mWorkD.cal.pre.dbCurlHeight = 0.3;
			textBox63.Text = mWorkD.cal.pre.dbCurlHeight.ToString();
			setFillVisible(en: false);
		}
	}

	private void checkBox12_CheckedChanged(object sender, EventArgs e)
	{
		if (checkBox12.Checked)
		{
			checkBox7.Checked = false;
		}
	}

	private void checkBox7_CheckedChanged(object sender, EventArgs e)
	{
		if (checkBox7.Checked)
		{
			checkBox12.Checked = false;
		}
	}

	private void button16_Click(object sender, EventArgs e)
	{
		string text = "";
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.CheckFileExists = true;
		openFileDialog.Multiselect = false;
		openFileDialog.Title = "DXF文件选择";
		openFileDialog.Filter = "DXF (*.dxf)|*.dxf";
		openFileDialog.FilterIndex = 2;
		openFileDialog.RestoreDirectory = true;
		openFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
		if (openFileDialog.ShowDialog() != DialogResult.OK)
		{
			return;
		}
		text = openFileDialog.FileName;
		if (!File.Exists(text))
		{
			return;
		}
		if (mWorkSpecial.pageVectorNOW == null)
		{
			mWorkSpecial.pageVectorNOW = new List<GroupPoint>();
		}
		else
		{
			mWorkSpecial.pageVectorNOW.Clear();
		}
		mWorkSpecial.pageVectorNOW = GetVectorDXF(text);
		TextComponentGet();
		if (mWorkSpecial.pageVectorNOW.Count > 1 || mWorkSpecial.pageVectorNOW[0].Points.Count < 2 || mWorkSpecial.pageVectorNOW[0].Points.Count > 100)
		{
			MessageBox.Show("dxf point number error.");
			return;
		}
		if (mWorkSpecial.pageVectorNOW[0].Points[0].Y < mWorkSpecial.pageVectorNOW[0].Points[1].Y)
		{
			reverseWorkPoint(mWorkSpecial, 1);
		}
		get_data_bezier(mWorkSpecial, (int)(mWorkD.cal.let.dbHeightShell / mWorkD.cal.let.dbHeightLayer) + 1);
		mWorkD.cur.bEngLanguage = bEngLanguage;
		fv.m_WD = mWorkD;
		fv.special_shape = true;
		fv.layer_color = false;
		fv.m_special = mWorkSpecial;
		fv.timer_draw.Start();
		fv.StartPosition = FormStartPosition.Manual;
		fv.DesktopLocation = new Point(700, 200);
		fv.ShowDialog();
		fv.special_shape = false;
		fv.drawView_special(text, draw2jpg: true);
	}

	private void button17_Click(object sender, EventArgs e)
	{
		string text = "";
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.CheckFileExists = true;
		openFileDialog.Multiselect = false;
		openFileDialog.Title = "异形文件选择";
		openFileDialog.Filter = "PIC (.jpg)|*.jpg";
		openFileDialog.FilterIndex = 2;
		openFileDialog.RestoreDirectory = true;
		openFileDialog.InitialDirectory = strJpgDirectory;
		if (openFileDialog.ShowDialog() != DialogResult.OK)
		{
			return;
		}
		text = Path.GetFileNameWithoutExtension(openFileDialog.FileName);
		string extension = ".dxf";
		text = Path.ChangeExtension(text, extension);
		mWorkD.cal.let.sCurFileName = text;
		text = Path.GetDirectoryName(openFileDialog.FileName) + "\\" + text;
		if (!File.Exists(text))
		{
			MessageBox.Show("当前文件夹没有找到与异形图片同名的DXF文件");
			return;
		}
		if (mWorkSpecial.pageVectorNOW == null)
		{
			mWorkSpecial.pageVectorNOW = new List<GroupPoint>();
		}
		else
		{
			mWorkSpecial.pageVectorNOW.Clear();
		}
		mWorkSpecial.pageVectorNOW = GetVectorDXF(text);
		TextComponentGet();
		if (mWorkSpecial.pageVectorNOW[0].Points.Count < 2 || mWorkSpecial.pageVectorNOW[0].Points.Count > 100)
		{
			MessageBox.Show("dxf point number error.");
			return;
		}
		if (mWorkSpecial.pageVectorNOW[0].Points[0].Y < mWorkSpecial.pageVectorNOW[0].Points[1].Y)
		{
			reverseWorkPoint(mWorkSpecial, 1);
		}
		get_data_bezier(mWorkSpecial, (int)(mWorkD.cal.let.dbHeightShell / mWorkD.cal.let.dbHeightLayer) + 1);
		mWorkD.cal.let.iSideLineSel = 2;
		comboBox2.SelectedIndex = mWorkD.cal.let.iSideLineSel;
		drawView_letter(mWorkD.cal.let.iSideLineSel, mWorkD.cal.let.bPrintDir, mWorkSpecial);
		mWorkD.cur.bEngLanguage = bEngLanguage;
		fv.m_WD = mWorkD;
		fv.special_shape = true;
		fv.layer_color = false;
		fv.m_special = mWorkSpecial;
		fv.timer_draw.Start();
		fv.StartPosition = FormStartPosition.Manual;
		fv.DesktopLocation = new Point(700, 200);
		fv.ShowDialog();
		fv.special_shape = false;
	}

	private void button18_Click(object sender, EventArgs e)
	{
		Process.Start(strJpgDirectory);
	}

	public double binomial(int n, int i)
	{
		double num = 1.0;
		for (int j = 1; j <= i; j++)
		{
			num *= (double)(n - j + 1) / (double)j;
		}
		return num;
	}

	public void bezier_curve(WorkData wd, double t, ref double x, ref double y)
	{
		x = 0.0;
		y = 0.0;
		double[] array = new double[100];
		double[] array2 = new double[100];
		if (wd.pageVectorNOW.Count >= 1 && wd.pageVectorNOW[0].Points.Count <= 100)
		{
			int num = wd.pageVectorNOW[0].Points.Count - 1;
			for (int i = 0; i <= num; i++)
			{
				array[i] = wd.pageVectorNOW[0].Points[i].X;
				array2[i] = wd.pageVectorNOW[0].Points[i].Y;
				double num2 = binomial(num, i) * Math.Pow(t, i) * Math.Pow(1.0 - t, num - i);
				x += array[i] * num2;
				y += array2[i] * num2;
			}
		}
	}

	public void get_data_bezier(WorkData wd, int num)
	{
		get_data_bezier_line(wd);
	}

	public void get_data_bezier_line(WorkData wd)
	{
		double dbHeightShell = mWorkD.cal.let.dbHeightShell;
		double dbHeightLayer = mWorkD.cal.let.dbHeightLayer;
		if (dbHeightShell < 0.01 || dbHeightLayer < 0.01)
		{
			return;
		}
		int num = (int)(dbHeightShell / dbHeightLayer) + 1;
		int count = wd.pageVectorNOW[0].Points.Count;
		double num2 = Math.Abs(wd.pageVectorNOW[0].Points[0].Y - wd.pageVectorNOW[0].Points[count - 1].Y);
		double num3 = dbHeightShell / num2;
		WorkData workData = new WorkData();
		workData.pageVectorNOW = new List<GroupPoint>();
		copyPoint(wd, workData);
		deleteSamePoint(wd);
		for (int i = 0; i < wd.pageVectorNOW[0].Points.Count; i++)
		{
			int num4 = 0;
			wd.pageVectorNOW[0].Points[i].nDYIndex = 0;
			for (int j = 0; j < workData.pageVectorNOW[0].Points.Count; j++)
			{
				double value = wd.pageVectorNOW[0].Points[i].X - workData.pageVectorNOW[0].Points[j].X;
				double value2 = wd.pageVectorNOW[0].Points[i].Y - workData.pageVectorNOW[0].Points[j].Y;
				if (Math.Abs(value) < 0.0001 && Math.Abs(value2) < 0.0001)
				{
					num4++;
				}
			}
			wd.pageVectorNOW[0].Points[i].nDYIndex = num4;
		}
		workData.pageVectorNOW.Clear();
		GroupPoint groupPoint = new GroupPoint();
		GroupPoint groupPoint2 = new GroupPoint();
		cncPoint cncPoint2 = new cncPoint();
		cncPoint cncPoint3 = new cncPoint();
		cncPoint cncPoint4 = new cncPoint();
		cncPoint cncPoint5 = new cncPoint();
		cncPoint2.X = wd.pageVectorNOW[0].Points[0].X;
		cncPoint2.Y = wd.pageVectorNOW[0].Points[0].Y;
		cncPoint3.X = wd.pageVectorNOW[0].Points[1].X;
		cncPoint3.Y = wd.pageVectorNOW[0].Points[1].Y;
		groupPoint.Points.Add(cncPoint2);
		groupPoint.Points.Add(cncPoint3);
		workData.pageVectorNOW.Add(groupPoint);
		int k = 1;
		for (count = wd.pageVectorNOW[0].Points.Count; k < count - 1; k++)
		{
			GroupPoint groupPoint3 = new GroupPoint();
			cncPoint cncPoint6 = new cncPoint();
			cncPoint6.X = wd.pageVectorNOW[0].Points[k].X;
			cncPoint6.Y = wd.pageVectorNOW[0].Points[k].Y;
			groupPoint3.Points.Add(cncPoint6);
			for (int l = k + 1; l < count - 1; l++)
			{
				cncPoint cncPoint7 = new cncPoint();
				cncPoint7.X = wd.pageVectorNOW[0].Points[l].X;
				cncPoint7.Y = wd.pageVectorNOW[0].Points[l].Y;
				groupPoint3.Points.Add(cncPoint7);
				if (wd.pageVectorNOW[0].Points[l].nDYIndex == 4)
				{
					workData.pageVectorNOW.Add(groupPoint3);
					k = l - 1;
					break;
				}
				if (wd.pageVectorNOW[0].Points[l].nDYIndex == 3)
				{
					workData.pageVectorNOW.Add(groupPoint3);
					k = l - 1;
					break;
				}
				if (wd.pageVectorNOW[0].Points[l].nDYIndex == 2)
				{
					workData.pageVectorNOW.Add(groupPoint3);
					k = l - 1;
					break;
				}
				if (Math.Abs(wd.pageVectorNOW[0].Points[0].X - wd.pageVectorNOW[0].Points[l].X) < 0.0001)
				{
					workData.pageVectorNOW.Add(groupPoint3);
					k = l - 1;
					break;
				}
			}
		}
		cncPoint4.X = wd.pageVectorNOW[0].Points[count - 2].X;
		cncPoint4.Y = wd.pageVectorNOW[0].Points[count - 2].Y;
		cncPoint5.X = wd.pageVectorNOW[0].Points[count - 1].X;
		cncPoint5.Y = wd.pageVectorNOW[0].Points[count - 1].Y;
		groupPoint2.Points.Add(cncPoint4);
		groupPoint2.Points.Add(cncPoint5);
		workData.pageVectorNOW.Add(groupPoint2);
		GroupPoint groupPoint4 = new GroupPoint();
		int num5 = 0;
		for (int i = 0; i < workData.pageVectorNOW.Count; i++)
		{
			int count2 = workData.pageVectorNOW[i].Points.Count;
			double num6 = Math.Abs(workData.pageVectorNOW[i].Points[0].Y - workData.pageVectorNOW[i].Points[count2 - 1].Y);
			num6 *= num3;
			int num7 = (int)(num6 / dbHeightLayer) + 1;
			if (i == workData.pageVectorNOW.Count - 1)
			{
				num7 = num - num5;
			}
			else
			{
				num5 += num7;
			}
			double num8;
			double num9;
			if (count2 < 3)
			{
				num8 = (workData.pageVectorNOW[i].Points[1].X - workData.pageVectorNOW[i].Points[0].X) / (double)num7;
				num9 = (workData.pageVectorNOW[i].Points[1].Y - workData.pageVectorNOW[i].Points[0].Y) / (double)num7;
				for (int l = 0; l < num7; l++)
				{
					cncPoint cncPoint8 = new cncPoint();
					cncPoint8.X = workData.pageVectorNOW[i].Points[0].X + num8 * (double)l;
					cncPoint8.Y = workData.pageVectorNOW[i].Points[0].Y + num9 * (double)l;
					groupPoint4.Points.Add(cncPoint8);
				}
				continue;
			}
			WorkData workData2 = new WorkData();
			workData2.pageVectorNOW = new List<GroupPoint>();
			GroupPoint groupPoint5 = new GroupPoint();
			for (int l = 0; l < workData.pageVectorNOW[i].Points.Count; l++)
			{
				cncPoint cncPoint9 = new cncPoint();
				cncPoint9.X = workData.pageVectorNOW[i].Points[l].X;
				cncPoint9.Y = workData.pageVectorNOW[i].Points[l].Y;
				groupPoint5.Points.Add(cncPoint9);
			}
			workData2.pageVectorNOW.Add(groupPoint5);
			num8 = 0.0;
			num9 = 0.0;
			double num10 = 1.0 / (double)num7;
			double num11 = 0.0;
			for (int l = 0; l < num7; l++)
			{
				num11 = num10 * (double)l;
				if (num11 > 1.0)
				{
					num11 = 1.0;
				}
				bezier_curve(workData2, num11, ref num8, ref num9);
				cncPoint cncPoint10 = new cncPoint();
				cncPoint10.X = num8;
				cncPoint10.Y = num9;
				groupPoint4.Points.Add(cncPoint10);
			}
		}
		wd.pageVectorNOW.Add(groupPoint4);
		GroupPoint groupPoint6 = new GroupPoint();
		GroupPoint groupPoint7 = new GroupPoint();
		int count3 = wd.pageVectorNOW[1].Points.Count;
		for (int i = 0; i < count3; i++)
		{
			cncPoint cncPoint11 = new cncPoint();
			cncPoint11.X = wd.pageVectorNOW[1].Points[i].X - wd.pageVectorNOW[1].Points[0].X;
			cncPoint11.Y = 0.0;
			groupPoint6.Points.Add(cncPoint11);
		}
		for (int i = 0; i < count3; i++)
		{
			cncPoint cncPoint12 = new cncPoint();
			int j = count3 - i - 1;
			cncPoint12.X = wd.pageVectorNOW[1].Points[j].X - wd.pageVectorNOW[1].Points[count3 - 1].X;
			cncPoint12.Y = 0.0;
			groupPoint7.Points.Add(cncPoint12);
		}
		wd.pageVectorNOW.Add(groupPoint6);
		wd.pageVectorNOW.Add(groupPoint7);
	}

	public void get_data_bezier_line_1(WorkData wd)
	{
		double dbHeightShell = mWorkD.cal.let.dbHeightShell;
		double dbHeightLayer = mWorkD.cal.let.dbHeightLayer;
		if (dbHeightShell < 0.01 || dbHeightLayer < 0.01)
		{
			return;
		}
		int count = wd.pageVectorNOW[0].Points.Count;
		double num = Math.Abs(wd.pageVectorNOW[0].Points[0].Y - wd.pageVectorNOW[0].Points[count - 1].Y);
		double num2 = Math.Abs(wd.pageVectorNOW[0].Points[0].Y - wd.pageVectorNOW[0].Points[1].Y);
		double num3 = Math.Abs(wd.pageVectorNOW[0].Points[count - 2].Y - wd.pageVectorNOW[0].Points[count - 1].Y);
		double num4 = dbHeightShell / num;
		num2 *= num4;
		num3 *= num4;
		int num5 = (int)(dbHeightShell / dbHeightLayer) + 1;
		int num6 = (int)(num2 / dbHeightLayer);
		int num7 = (int)(num3 / dbHeightLayer);
		int num8 = num5 - num6 - num7;
		WorkData workData = new WorkData();
		workData.pageVectorNOW = new List<GroupPoint>();
		GroupPoint groupPoint = new GroupPoint();
		for (int i = 1; i < count - 1; i++)
		{
			cncPoint cncPoint2 = new cncPoint();
			cncPoint2.X = wd.pageVectorNOW[0].Points[i].X;
			cncPoint2.Y = wd.pageVectorNOW[0].Points[i].Y;
			groupPoint.Points.Add(cncPoint2);
		}
		workData.pageVectorNOW.Add(groupPoint);
		GroupPoint groupPoint2 = new GroupPoint();
		double num9 = 0.0;
		double num10 = 0.0;
		double num11 = 1.0 / (double)num8;
		double num12 = 0.0;
		for (int i = 0; i < num6; i++)
		{
			bezier_curve(wd, 0.0, ref num9, ref num10);
			cncPoint cncPoint3 = new cncPoint();
			cncPoint3.X = num9;
			cncPoint3.Y = num10;
			groupPoint2.Points.Add(cncPoint3);
		}
		for (int i = 1; i < num8; i++)
		{
			num12 = num11 * (double)i;
			if (num12 > 1.0)
			{
				num12 = 1.0;
			}
			bezier_curve(workData, num12, ref num9, ref num10);
			cncPoint cncPoint4 = new cncPoint();
			cncPoint4.X = num9;
			cncPoint4.Y = num10;
			groupPoint2.Points.Add(cncPoint4);
		}
		for (int i = 0; i < num7; i++)
		{
			bezier_curve(wd, 1.0, ref num9, ref num10);
			cncPoint cncPoint5 = new cncPoint();
			cncPoint5.X = num9;
			cncPoint5.Y = num10;
			groupPoint2.Points.Add(cncPoint5);
		}
		wd.pageVectorNOW.Add(groupPoint2);
		GroupPoint groupPoint3 = new GroupPoint();
		GroupPoint groupPoint4 = new GroupPoint();
		int count2 = wd.pageVectorNOW[1].Points.Count;
		for (int i = 0; i < count2; i++)
		{
			cncPoint cncPoint6 = new cncPoint();
			cncPoint6.X = wd.pageVectorNOW[1].Points[i].X - wd.pageVectorNOW[1].Points[0].X;
			cncPoint6.Y = 0.0;
			groupPoint3.Points.Add(cncPoint6);
		}
		for (int i = 0; i < count2; i++)
		{
			cncPoint cncPoint7 = new cncPoint();
			int index = count2 - i - 1;
			cncPoint7.X = wd.pageVectorNOW[1].Points[index].X - wd.pageVectorNOW[1].Points[count2 - 1].X;
			cncPoint7.Y = 0.0;
			groupPoint4.Points.Add(cncPoint7);
		}
		wd.pageVectorNOW.Add(groupPoint3);
		wd.pageVectorNOW.Add(groupPoint4);
	}

	public bool drawView_letter(int nType, bool bPrintDir, WorkData wd = null)
	{
		Graphics graphics = pictureBox1.CreateGraphics();
		graphics.SmoothingMode = SmoothingMode.AntiAlias;
		graphics.Clear(Color.White);
		Pen pen = new Pen(Color.Red, 2f);
		Pen pen2 = new Pen(Color.Black, 1f);
		Pen pen3 = new Pen(Color.SkyBlue, 5f);
		Pen pen4 = new Pen(Color.Violet, 5f);
		Pen pen5 = new Pen(Color.Orange, 5f);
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
		int num3 = 2;
		Point pt = new Point(point.X + num3 + 6, point.Y + num3);
		Point pt2 = new Point(point4.X + num3 + 6, point4.Y - num3);
		graphics.DrawLine(pen2, pt, pt2);
		if (0 == nType)
		{
			pt.X += 20;
			pt2.X += 20;
			graphics.DrawLine(pen, pt, pt2);
			return true;
		}
		if (1 == nType)
		{
			if (bPrintDir)
			{
				pt.X += 30;
				pt2.X += 10;
			}
			else
			{
				pt.X += 10;
				pt2.X += 30;
			}
			graphics.DrawLine(pen, pt, pt2);
			return true;
		}
		if (wd == null || wd.pageVectorNOW == null || wd.pageVectorNOW.Count < 1)
		{
			return false;
		}
		int count = wd.pageVectorNOW[1].Points.Count;
		int num4 = pt2.Y - pt.Y;
		int num5 = 20;
		double num6 = (double)num4 / (double)count;
		double num7 = (double)num * mWorkD.cal.let.dbHeightShell / (double)num2;
		Point pt3 = new Point(pt.X + num5, pt.Y);
		int num8 = pt3.X;
		int num9 = pt3.Y;
		for (int i = 0; i < count; i++)
		{
			pt3.X = num8;
			pt3.Y = num9;
			double num10 = 0.0;
			num10 = ((!bPrintDir) ? ((double)num * wd.pageVectorNOW[2].Points[i].X / num7) : ((double)num * wd.pageVectorNOW[3].Points[i].X / num7));
			Point pt4 = new Point(pt.X + num5 + (int)num10, pt.Y + (int)((double)(i + 1) * num6));
			graphics.DrawLine(pen, pt3, pt4);
			num8 = pt4.X;
			num9 = pt4.Y;
		}
		return false;
	}

	private void SetVectorDXF(string FileName, WorkData wd)
	{
		Document document = new Document();
		Tables tables = new Tables();
		document.SetTables(tables);
		Table table = new Table("LAYER");
		tables.addTable(table);
		Layer te = new Layer("Doors", 1, "CONTINUOUS");
		table.AddTableEntry(te);
		for (int i = 0; i < wd.pageVectorNOW.Count; i++)
		{
			PolyLine polyLine = new PolyLine("Doors");
			for (int j = 0; j < wd.pageVectorNOW[i].Points.Count; j++)
			{
				double num = wd.pageVectorNOW[i].Points[j].X;
				double num2 = wd.pageVectorNOW[i].Points[j].Y;
				polyLine.AddVertex(num, num2);
			}
			document.add(polyLine);
		}
		FileStream fileStream = new FileStream(FileName, FileMode.Create);
		Writer.Write(document, fileStream);
		fileStream.Close();
	}

	private void getBasePlate(StreamWriter sw)
	{
		for (int i = 0; i < 2; i++)
		{
			if (!mWorkD.cal.bas.bUsed[i])
			{
				continue;
			}
			string text = mWorkD.cal.bas.strCurPathBasplate[i];
			string directoryName = Path.GetDirectoryName(text);
			string extension = Path.GetExtension(text);
			if (".dxf" == extension)
			{
				if (!Directory.Exists(directoryName))
				{
					Directory.CreateDirectory(directoryName);
				}
				if (mWorkD.pageVectorNOW == null || mWorkD.pageVectorNOW.Count < 1)
				{
					MessageBox.Show("there no any datas.");
					break;
				}
				WorkData workData = new WorkData();
				workData.pageVectorNOW = new List<GroupPoint>();
				double num = (0.0 - mWorkD.cal.let.dbThicknessOrigin) / 2.0;
				bool union = true;
				num += mWorkD.cal.bas.dbAlignment[i];
				if (i == 0 && mWorkD.cal.let.iSideLineSel == 1)
				{
					num += mWorkD.cal.let.dbWidthSide;
				}
				extraPoint(sw, mWorkD, num, union, workData);
				SetVectorDXF(text, workData);
			}
			else
			{
				MessageBox.Show("baseplate dxf file path error.");
			}
		}
	}

	private void button50_Click(object sender, EventArgs e)
	{
		SaveFileDialog saveFileDialog = new SaveFileDialog();
		saveFileDialog.CheckFileExists = false;
		saveFileDialog.Title = "DXF文件选择";
		saveFileDialog.Filter = "DXF|*.dxf|ALL Files|*.*";
		saveFileDialog.FilterIndex = 1;
		saveFileDialog.RestoreDirectory = false;
		saveFileDialog.FileName = "*.dxf";
		if (saveFileDialog.ShowDialog() == DialogResult.OK)
		{
			textBox53.Text = saveFileDialog.FileName;
			mWorkD.cal.bas.strCurPathBasplate[0] = saveFileDialog.FileName;
			TextComponentGet();
			StreamWriter sw = null;
			getBasePlate(sw);
		}
	}

	private void button19_Click(object sender, EventArgs e)
	{
		SaveFileDialog saveFileDialog = new SaveFileDialog();
		saveFileDialog.CheckFileExists = false;
		saveFileDialog.Title = "DXF文件选择";
		saveFileDialog.Filter = "DXF|*.dxf|ALL Files|*.*";
		saveFileDialog.FilterIndex = 1;
		saveFileDialog.RestoreDirectory = false;
		saveFileDialog.FileName = "*.dxf";
		if (saveFileDialog.ShowDialog() == DialogResult.OK)
		{
			textBox54.Text = saveFileDialog.FileName;
			mWorkD.cal.bas.strCurPathBasplate[1] = saveFileDialog.FileName;
			TextComponentGet();
			StreamWriter sw = null;
			getBasePlate(sw);
		}
	}

	private void bubble_sort(GroupPoint mG, int len, bool isX = true)
	{
		double num = 0.0;
		if (isX)
		{
			for (int i = 0; i < len - 1; i++)
			{
				for (int j = 0; j < len - 1 - i; j++)
				{
					if (mG.Points[j].X > mG.Points[j + 1].X)
					{
						num = mG.Points[j].X;
						mG.Points[j].X = mG.Points[j + 1].X;
						mG.Points[j + 1].X = num;
						num = mG.Points[j].Y;
						mG.Points[j].Y = mG.Points[j + 1].Y;
						mG.Points[j + 1].Y = num;
					}
				}
			}
			return;
		}
		for (int i = 0; i < len - 1; i++)
		{
			for (int j = 0; j < len - 1 - i; j++)
			{
				if (mG.Points[j].Y > mG.Points[j + 1].Y)
				{
					num = mG.Points[j].X;
					mG.Points[j].X = mG.Points[j + 1].X;
					mG.Points[j + 1].X = num;
					num = mG.Points[j].Y;
					mG.Points[j].Y = mG.Points[j + 1].Y;
					mG.Points[j + 1].Y = num;
				}
			}
		}
	}

	private bool find_outPoint(cncPoint p1, cncPoint p2, double d, cncPoint outPoint1, cncPoint outPoint2)
	{
		double num = Math.Sqrt((p2.Y - p1.Y) * (p2.Y - p1.Y) + (p2.X - p1.X) * (p2.X - p1.X));
		double num2 = Math.Abs(p2.Y - p1.Y) / num;
		double num3 = Math.Abs(p2.X - p1.X) / num;
		outPoint1.X = p2.X - d * num2;
		outPoint1.Y = p2.Y + d * num3;
		outPoint2.X = p2.X + d * num2;
		outPoint2.Y = p2.Y - d * num3;
		return true;
	}

	private void getGridSegment(WorkData wd, WorkData wd_gridx, WorkData wd_gridy, int angle = 0)
	{
		WorkData workData = new WorkData();
		workData.pageVectorNOW = new List<GroupPoint>();
		WorkData workData2 = new WorkData();
		workData2.pageVectorNOW = new List<GroupPoint>();
		if (wd_gridx.pageVectorNOW == null)
		{
			wd_gridx.pageVectorNOW = new List<GroupPoint>();
		}
		else
		{
			wd_gridx.pageVectorNOW.Clear();
		}
		if (wd_gridy.pageVectorNOW == null)
		{
			wd_gridy.pageVectorNOW = new List<GroupPoint>();
		}
		else
		{
			wd_gridy.pageVectorNOW.Clear();
		}
		judgeWordDataPin(wd);
		double num = Math.Abs(mWorkD.cup.TCBJDisMB);
		if (num < 1.0)
		{
			num = 1.0;
		}
		double num2 = 5000.0;
		angle = Math.Abs(angle);
		double num3 = angle % 90;
		if (angle > 0 && angle != 90)
		{
			cncPoint cncPoint2 = new cncPoint();
			cncPoint cncPoint3 = new cncPoint();
			cncPoint cncPoint4 = new cncPoint();
			cncPoint cncPoint5 = new cncPoint();
			cncPoint cncPoint6 = new cncPoint();
			cncPoint cncPoint7 = new cncPoint();
			cncPoint cncPoint8 = new cncPoint();
			cncPoint cncPoint9 = new cncPoint();
			cncPoint cncPoint10 = new cncPoint();
			cncPoint outPoint = new cncPoint();
			cncPoint2.X = 0.0;
			cncPoint2.Y = 0.0;
			cncPoint3.X = 5000.0;
			cncPoint3.Y = 0.0;
			cncPoint4.X = 5000.0;
			cncPoint4.Y = 5000.0;
			cncPoint5.X = 0.0;
			cncPoint5.Y = 5000.0;
			cncPoint6.X = 0.0;
			cncPoint6.Y = 0.0;
			cncPoint7.X = 5000.0;
			cncPoint7.Y = 5000.0 * Math.Tan(3.14159 * num3 / 180.0);
			double lineDistance = getLineDistance(cncPoint6, cncPoint7, cncPoint3);
			double lineDistance2 = getLineDistance(cncPoint6, cncPoint7, cncPoint5);
			double num4 = ((lineDistance > lineDistance2) ? lineDistance : lineDistance2);
			find_outPoint(cncPoint7, cncPoint6, num4, cncPoint8, cncPoint9);
			find_outPoint(cncPoint6, cncPoint7, num4, cncPoint10, outPoint);
			int num5 = (int)(num4 / num);
			double num6 = (cncPoint9.X - cncPoint8.X) / (double)num5;
			double num7 = (cncPoint9.Y - cncPoint8.Y) / (double)num5;
			double num8 = (cncPoint10.X - cncPoint8.X) / (double)num5;
			double num9 = (cncPoint10.Y - cncPoint8.Y) / (double)num5;
			for (int i = 0; i < num5 + 1; i++)
			{
				GroupPoint groupPoint = new GroupPoint();
				GroupPoint groupPoint2 = new GroupPoint();
				cncPoint cncPoint11 = new cncPoint();
				cncPoint cncPoint12 = new cncPoint();
				cncPoint cncPoint13 = new cncPoint();
				cncPoint cncPoint14 = new cncPoint();
				cncPoint11.X = cncPoint8.X + num6 * (double)i;
				cncPoint11.Y = cncPoint8.Y + num7 * (double)i;
				cncPoint12.X = cncPoint10.X + num6 * (double)i;
				cncPoint12.Y = cncPoint10.Y + num7 * (double)i;
				cncPoint13.X = cncPoint8.X + num8 * (double)i;
				cncPoint13.Y = cncPoint8.Y + num9 * (double)i;
				cncPoint14.X = cncPoint9.X + num8 * (double)i;
				cncPoint14.Y = cncPoint9.Y + num9 * (double)i;
				groupPoint.Points.Add(cncPoint11);
				groupPoint.Points.Add(cncPoint12);
				workData.pageVectorNOW.Add(groupPoint);
				groupPoint2.Points.Add(cncPoint13);
				groupPoint2.Points.Add(cncPoint14);
				workData2.pageVectorNOW.Add(groupPoint2);
			}
		}
		else
		{
			for (int i = 0; i < 5000; i++)
			{
				GroupPoint groupPoint3 = new GroupPoint();
				cncPoint cncPoint15 = new cncPoint();
				cncPoint cncPoint2 = new cncPoint();
				double num10 = (double)i * num;
				if (num10 > num2)
				{
					break;
				}
				cncPoint15.X = num10;
				cncPoint15.Y = -10.0;
				cncPoint2.X = num10;
				cncPoint2.Y = num2;
				groupPoint3.Points.Add(cncPoint15);
				groupPoint3.Points.Add(cncPoint2);
				workData.pageVectorNOW.Add(groupPoint3);
			}
			for (int i = 0; i < 5000; i++)
			{
				GroupPoint groupPoint3 = new GroupPoint();
				cncPoint cncPoint15 = new cncPoint();
				cncPoint cncPoint2 = new cncPoint();
				double num11 = (double)i * num;
				if (num11 > num2)
				{
					break;
				}
				cncPoint15.X = -10.0;
				cncPoint15.Y = num11;
				cncPoint2.X = num2;
				cncPoint2.Y = num11;
				groupPoint3.Points.Add(cncPoint15);
				groupPoint3.Points.Add(cncPoint2);
				workData2.pageVectorNOW.Add(groupPoint3);
			}
		}
		for (int j = 0; j < workData.pageVectorNOW.Count; j++)
		{
			GroupPoint groupPoint3 = new GroupPoint();
			cncPoint cncPoint16 = new cncPoint();
			cncPoint cncPoint17 = new cncPoint();
			cncPoint16.X = workData.pageVectorNOW[j].Points[0].X;
			cncPoint16.Y = workData.pageVectorNOW[j].Points[0].Y;
			cncPoint17.X = workData.pageVectorNOW[j].Points[1].X;
			cncPoint17.Y = workData.pageVectorNOW[j].Points[1].Y;
			for (int i = 0; i < wd.pageVectorNOW.Count; i++)
			{
				for (int k = 0; k < wd.pageVectorNOW[i].Points.Count - 1; k++)
				{
					cncPoint cncPoint18 = new cncPoint();
					cncPoint cncPoint19 = new cncPoint();
					cncPoint pIntersect = new cncPoint();
					cncPoint18.X = wd.pageVectorNOW[i].Points[k].X;
					cncPoint18.Y = wd.pageVectorNOW[i].Points[k].Y;
					cncPoint19.X = wd.pageVectorNOW[i].Points[k + 1].X;
					cncPoint19.Y = wd.pageVectorNOW[i].Points[k + 1].Y;
					if (IsLineIntersect(cncPoint16, cncPoint17, cncPoint18, cncPoint19, ref pIntersect))
					{
						groupPoint3.Points.Add(pIntersect);
					}
				}
			}
			if (groupPoint3.Points.Count <= 1)
			{
				continue;
			}
			bubble_sort(groupPoint3, groupPoint3.Points.Count, isX: false);
			for (int l = 1; l < groupPoint3.Points.Count; l++)
			{
				cncPoint cncPoint6 = new cncPoint();
				cncPoint cncPoint7 = new cncPoint();
				cncPoint cncPoint8 = new cncPoint();
				cncPoint cncPoint9 = new cncPoint();
				cncPoint cncPoint10 = new cncPoint();
				double num12 = groupPoint3.Points[l - 1].X;
				double num13 = groupPoint3.Points[l - 1].Y;
				double num14 = groupPoint3.Points[l].X;
				double num15 = groupPoint3.Points[l].Y;
				cncPoint outPoint = new cncPoint(num12, num13);
				cncPoint item = new cncPoint(num14, num15);
				double lineDistance = Math.Sqrt((num12 - num14) * (num12 - num14) + (num13 - num15) * (num13 - num15));
				double num16 = (num14 - num12) / 6.0;
				double num17 = (num15 - num13) / 6.0;
				cncPoint7.X = num12 + num16 * 1.0;
				cncPoint7.Y = num13 + num17 * 1.0;
				cncPoint8.X = num12 + num16 * 2.0;
				cncPoint8.Y = num13 + num17 * 2.0;
				cncPoint9.X = num12 + num16 * 4.0;
				cncPoint9.Y = num13 + num17 * 4.0;
				cncPoint10.X = num12 + num16 * 5.0;
				cncPoint10.Y = num13 + num17 * 5.0;
				cncPoint6.X = (num12 + num14) / 2.0;
				cncPoint6.Y = (num13 + num15) / 2.0;
				bool[] array = new bool[6];
				for (int i = 0; i < 6; i++)
				{
					array[i] = false;
				}
				int num18 = -1;
				for (int i = 0; i < wd.pageVectorNOW.Count; i++)
				{
					array[0] = IsPointInsideShape(cncPoint6, wd.pageVectorNOW[i]);
					array[1] = IsPointInsideShape(cncPoint7, wd.pageVectorNOW[i]);
					array[2] = IsPointInsideShape(cncPoint8, wd.pageVectorNOW[i]);
					array[3] = IsPointInsideShape(cncPoint9, wd.pageVectorNOW[i]);
					array[4] = IsPointInsideShape(cncPoint10, wd.pageVectorNOW[i]);
					if (!wd.pageVectorNOW[i].IndividualPoints && !wd.pageVectorNOW[i].Selected && array[0] && array[1] && array[2] && array[3] && array[4])
					{
						num18 = i;
						break;
					}
				}
				for (int i = 0; i < 6; i++)
				{
					array[i] = true;
				}
				if (num18 < 0)
				{
					array[5] = false;
				}
				else
				{
					for (int i = 0; i < wd.pageVectorNOW.Count; i++)
					{
						array[0] = IsPointInsideShape(cncPoint6, wd.pageVectorNOW[i]);
						array[1] = IsPointInsideShape(cncPoint7, wd.pageVectorNOW[i]);
						array[2] = IsPointInsideShape(cncPoint8, wd.pageVectorNOW[i]);
						array[3] = IsPointInsideShape(cncPoint9, wd.pageVectorNOW[i]);
						array[4] = IsPointInsideShape(cncPoint10, wd.pageVectorNOW[i]);
						if (i != num18)
						{
							if (array[0] || array[1] || array[2] || array[3] || array[4])
							{
								array[5] = false;
								break;
							}
						}
						else if (!array[0] || !array[1] || !array[2] || !array[3] || !array[4])
						{
							array[5] = false;
							break;
						}
					}
				}
				if (array[5])
				{
					GroupPoint groupPoint4 = new GroupPoint();
					groupPoint4.Points.Add(outPoint);
					groupPoint4.Points.Add(item);
					wd_gridx.pageVectorNOW.Add(groupPoint4);
				}
			}
		}
		for (int j = 0; j < workData2.pageVectorNOW.Count; j++)
		{
			GroupPoint groupPoint3 = new GroupPoint();
			cncPoint cncPoint16 = new cncPoint();
			cncPoint cncPoint17 = new cncPoint();
			cncPoint16.X = workData2.pageVectorNOW[j].Points[0].X;
			cncPoint16.Y = workData2.pageVectorNOW[j].Points[0].Y;
			cncPoint17.X = workData2.pageVectorNOW[j].Points[1].X;
			cncPoint17.Y = workData2.pageVectorNOW[j].Points[1].Y;
			for (int i = 0; i < wd.pageVectorNOW.Count; i++)
			{
				for (int k = 0; k < wd.pageVectorNOW[i].Points.Count - 1; k++)
				{
					cncPoint cncPoint18 = new cncPoint();
					cncPoint cncPoint19 = new cncPoint();
					cncPoint pIntersect = new cncPoint();
					cncPoint18.X = wd.pageVectorNOW[i].Points[k].X;
					cncPoint18.Y = wd.pageVectorNOW[i].Points[k].Y;
					cncPoint19.X = wd.pageVectorNOW[i].Points[k + 1].X;
					cncPoint19.Y = wd.pageVectorNOW[i].Points[k + 1].Y;
					if (IsLineIntersect(cncPoint16, cncPoint17, cncPoint18, cncPoint19, ref pIntersect))
					{
						groupPoint3.Points.Add(pIntersect);
					}
				}
			}
			if (groupPoint3.Points.Count <= 1)
			{
				continue;
			}
			bubble_sort(groupPoint3, groupPoint3.Points.Count);
			for (int l = 1; l < groupPoint3.Points.Count; l++)
			{
				cncPoint cncPoint6 = new cncPoint();
				cncPoint cncPoint7 = new cncPoint();
				cncPoint cncPoint8 = new cncPoint();
				cncPoint cncPoint9 = new cncPoint();
				cncPoint cncPoint10 = new cncPoint();
				double num12 = groupPoint3.Points[l - 1].X;
				double num13 = groupPoint3.Points[l - 1].Y;
				double num14 = groupPoint3.Points[l].X;
				double num15 = groupPoint3.Points[l].Y;
				cncPoint outPoint = new cncPoint(num12, num13);
				cncPoint item = new cncPoint(num14, num15);
				double lineDistance = Math.Sqrt((num12 - num14) * (num12 - num14) + (num13 - num15) * (num13 - num15));
				double num16 = (num14 - num12) / 6.0;
				double num17 = (num15 - num13) / 6.0;
				cncPoint7.X = num12 + num16 * 1.0;
				cncPoint7.Y = num13 + num17 * 1.0;
				cncPoint8.X = num12 + num16 * 2.0;
				cncPoint8.Y = num13 + num17 * 2.0;
				cncPoint9.X = num12 + num16 * 4.0;
				cncPoint9.Y = num13 + num17 * 4.0;
				cncPoint10.X = num12 + num16 * 5.0;
				cncPoint10.Y = num13 + num17 * 5.0;
				cncPoint6.X = (num12 + num14) / 2.0;
				cncPoint6.Y = (num13 + num15) / 2.0;
				bool[] array = new bool[6];
				for (int i = 0; i < 6; i++)
				{
					array[i] = false;
				}
				int num18 = -1;
				for (int i = 0; i < wd.pageVectorNOW.Count; i++)
				{
					array[0] = IsPointInsideShape(cncPoint6, wd.pageVectorNOW[i]);
					array[1] = IsPointInsideShape(cncPoint7, wd.pageVectorNOW[i]);
					array[2] = IsPointInsideShape(cncPoint8, wd.pageVectorNOW[i]);
					array[3] = IsPointInsideShape(cncPoint9, wd.pageVectorNOW[i]);
					array[4] = IsPointInsideShape(cncPoint10, wd.pageVectorNOW[i]);
					if (!wd.pageVectorNOW[i].IndividualPoints && !wd.pageVectorNOW[i].Selected && array[0] && array[1] && array[2] && array[3] && array[4])
					{
						num18 = i;
						break;
					}
				}
				for (int i = 0; i < 6; i++)
				{
					array[i] = true;
				}
				if (num18 < 0)
				{
					array[5] = false;
				}
				else
				{
					for (int i = 0; i < wd.pageVectorNOW.Count; i++)
					{
						array[0] = IsPointInsideShape(cncPoint6, wd.pageVectorNOW[i]);
						array[1] = IsPointInsideShape(cncPoint7, wd.pageVectorNOW[i]);
						array[2] = IsPointInsideShape(cncPoint8, wd.pageVectorNOW[i]);
						array[3] = IsPointInsideShape(cncPoint9, wd.pageVectorNOW[i]);
						array[4] = IsPointInsideShape(cncPoint10, wd.pageVectorNOW[i]);
						if (i != num18)
						{
							if (array[0] || array[1] || array[2] || array[3] || array[4])
							{
								array[5] = false;
								break;
							}
						}
						else if (!array[0] || !array[1] || !array[2] || !array[3] || !array[4])
						{
							array[5] = false;
							break;
						}
					}
				}
				if (array[5])
				{
					GroupPoint groupPoint4 = new GroupPoint();
					groupPoint4.Points.Add(outPoint);
					groupPoint4.Points.Add(item);
					wd_gridy.pageVectorNOW.Add(groupPoint4);
				}
			}
		}
	}

	private void getBigGrid(StreamWriter sw, WorkData wd, int n, WorkData wd_gridx, WorkData wd_gridy)
	{
		WorkData workData = new WorkData();
		workData.pageVectorNOW = new List<GroupPoint>();
		if (mWorkD.cal.let.iSideLineSel == 1 && !mWorkD.cal.let.bPrintDir && n <= 0)
		{
			double extra = 0.0 - Math.Abs(mWorkD.cup.TCBJMB);
			bool union = true;
			extraPoint(sw, wd, extra, union, workData);
			getGridSegment(workData, wd_gridx, wd_gridy, (int)mWorkD.cup.TCJDMB);
			for (int i = 0; i < wd_gridx.pageVectorNOW.Count; i++)
			{
				wd_gridx.pageVectorNOW[i].nTCFlag = 1;
			}
			for (int i = 0; i < wd_gridy.pageVectorNOW.Count; i++)
			{
				wd_gridy.pageVectorNOW[i].nTCFlag = 1;
			}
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OutPutG.OutKF));
		this.tabPage12 = new System.Windows.Forms.TabPage();
		this.groupBox13 = new System.Windows.Forms.GroupBox();
		this.checkBox8 = new System.Windows.Forms.CheckBox();
		this.checkBox1 = new System.Windows.Forms.CheckBox();
		this.groupBox3 = new System.Windows.Forms.GroupBox();
		this.label57 = new System.Windows.Forms.Label();
		this.label59 = new System.Windows.Forms.Label();
		this.textBox33 = new System.Windows.Forms.TextBox();
		this.comboBox1 = new System.Windows.Forms.ComboBox();
		this.label54 = new System.Windows.Forms.Label();
		this.label183 = new System.Windows.Forms.Label();
		this.label181 = new System.Windows.Forms.Label();
		this.label178 = new System.Windows.Forms.Label();
		this.label175 = new System.Windows.Forms.Label();
		this.label170 = new System.Windows.Forms.Label();
		this.label171 = new System.Windows.Forms.Label();
		this.textBox103 = new System.Windows.Forms.TextBox();
		this.textBox102 = new System.Windows.Forms.TextBox();
		this.textBox97 = new System.Windows.Forms.TextBox();
		this.checkBox14 = new System.Windows.Forms.CheckBox();
		this.groupBox2 = new System.Windows.Forms.GroupBox();
		this.label60 = new System.Windows.Forms.Label();
		this.label63 = new System.Windows.Forms.Label();
		this.textBox34 = new System.Windows.Forms.TextBox();
		this.comboBox3 = new System.Windows.Forms.ComboBox();
		this.label56 = new System.Windows.Forms.Label();
		this.label94 = new System.Windows.Forms.Label();
		this.label119 = new System.Windows.Forms.Label();
		this.label120 = new System.Windows.Forms.Label();
		this.label121 = new System.Windows.Forms.Label();
		this.label122 = new System.Windows.Forms.Label();
		this.label124 = new System.Windows.Forms.Label();
		this.textBox47 = new System.Windows.Forms.TextBox();
		this.textBox70 = new System.Windows.Forms.TextBox();
		this.textBox71 = new System.Windows.Forms.TextBox();
		this.groupBox29 = new System.Windows.Forms.GroupBox();
		this.comboBox4 = new System.Windows.Forms.ComboBox();
		this.label69 = new System.Windows.Forms.Label();
		this.label141 = new System.Windows.Forms.Label();
		this.textBox36 = new System.Windows.Forms.TextBox();
		this.label71 = new System.Windows.Forms.Label();
		this.label165 = new System.Windows.Forms.Label();
		this.textBox93 = new System.Windows.Forms.TextBox();
		this.label198 = new System.Windows.Forms.Label();
		this.label163 = new System.Windows.Forms.Label();
		this.radioButton10 = new System.Windows.Forms.RadioButton();
		this.textBox107 = new System.Windows.Forms.TextBox();
		this.label191 = new System.Windows.Forms.Label();
		this.label188 = new System.Windows.Forms.Label();
		this.textBox104 = new System.Windows.Forms.TextBox();
		this.label184 = new System.Windows.Forms.Label();
		this.checkBox15 = new System.Windows.Forms.CheckBox();
		this.radioButton9 = new System.Windows.Forms.RadioButton();
		this.textBox111 = new System.Windows.Forms.TextBox();
		this.label193 = new System.Windows.Forms.Label();
		this.button25 = new System.Windows.Forms.Button();
		this.button14 = new System.Windows.Forms.Button();
		this.progressBar8 = new System.Windows.Forms.ProgressBar();
		this.textBox60 = new System.Windows.Forms.TextBox();
		this.button15 = new System.Windows.Forms.Button();
		this.tabPage10 = new System.Windows.Forms.TabPage();
		this.groupBox5 = new System.Windows.Forms.GroupBox();
		this.textBox124 = new System.Windows.Forms.TextBox();
		this.label206 = new System.Windows.Forms.Label();
		this.label207 = new System.Windows.Forms.Label();
		this.checkBox3 = new System.Windows.Forms.CheckBox();
		this.label212 = new System.Windows.Forms.Label();
		this.textBox128 = new System.Windows.Forms.TextBox();
		this.label213 = new System.Windows.Forms.Label();
		this.label214 = new System.Windows.Forms.Label();
		this.label215 = new System.Windows.Forms.Label();
		this.textBox129 = new System.Windows.Forms.TextBox();
		this.button24 = new System.Windows.Forms.Button();
		this.groupBox1 = new System.Windows.Forms.GroupBox();
		this.label65 = new System.Windows.Forms.Label();
		this.label68 = new System.Windows.Forms.Label();
		this.textBox35 = new System.Windows.Forms.TextBox();
		this.checkBox7 = new System.Windows.Forms.CheckBox();
		this.checkBox12 = new System.Windows.Forms.CheckBox();
		this.label135 = new System.Windows.Forms.Label();
		this.label147 = new System.Windows.Forms.Label();
		this.label151 = new System.Windows.Forms.Label();
		this.label153 = new System.Windows.Forms.Label();
		this.label152 = new System.Windows.Forms.Label();
		this.radioButton4 = new System.Windows.Forms.RadioButton();
		this.label128 = new System.Windows.Forms.Label();
		this.radioButton3 = new System.Windows.Forms.RadioButton();
		this.label149 = new System.Windows.Forms.Label();
		this.label145 = new System.Windows.Forms.Label();
		this.label129 = new System.Windows.Forms.Label();
		this.textBox86 = new System.Windows.Forms.TextBox();
		this.label131 = new System.Windows.Forms.Label();
		this.textBox85 = new System.Windows.Forms.TextBox();
		this.label127 = new System.Windows.Forms.Label();
		this.textBox87 = new System.Windows.Forms.TextBox();
		this.textBox74 = new System.Windows.Forms.TextBox();
		this.textBox83 = new System.Windows.Forms.TextBox();
		this.textBox75 = new System.Windows.Forms.TextBox();
		this.button10 = new System.Windows.Forms.Button();
		this.progressBar6 = new System.Windows.Forms.ProgressBar();
		this.textBox32 = new System.Windows.Forms.TextBox();
		this.button11 = new System.Windows.Forms.Button();
		this.tabPage2 = new System.Windows.Forms.TabPage();
		this.button23 = new System.Windows.Forms.Button();
		this.button8 = new System.Windows.Forms.Button();
		this.progressBar5 = new System.Windows.Forms.ProgressBar();
		this.textBox5 = new System.Windows.Forms.TextBox();
		this.button9 = new System.Windows.Forms.Button();
		this.groupBox27 = new System.Windows.Forms.GroupBox();
		this.textBox55 = new System.Windows.Forms.TextBox();
		this.label8 = new System.Windows.Forms.Label();
		this.label92 = new System.Windows.Forms.Label();
		this.label9 = new System.Windows.Forms.Label();
		this.textBox115 = new System.Windows.Forms.TextBox();
		this.label6 = new System.Windows.Forms.Label();
		this.label7 = new System.Windows.Forms.Label();
		this.label162 = new System.Windows.Forms.Label();
		this.radioButton8 = new System.Windows.Forms.RadioButton();
		this.textBox92 = new System.Windows.Forms.TextBox();
		this.radioButton7 = new System.Windows.Forms.RadioButton();
		this.label160 = new System.Windows.Forms.Label();
		this.label159 = new System.Windows.Forms.Label();
		this.checkBox18 = new System.Windows.Forms.CheckBox();
		this.label158 = new System.Windows.Forms.Label();
		this.textBox90 = new System.Windows.Forms.TextBox();
		this.textBox91 = new System.Windows.Forms.TextBox();
		this.label102 = new System.Windows.Forms.Label();
		this.label157 = new System.Windows.Forms.Label();
		this.label150 = new System.Windows.Forms.Label();
		this.tabPage9 = new System.Windows.Forms.TabPage();
		this.button22 = new System.Windows.Forms.Button();
		this.button6 = new System.Windows.Forms.Button();
		this.progressBar4 = new System.Windows.Forms.ProgressBar();
		this.textBox4 = new System.Windows.Forms.TextBox();
		this.button7 = new System.Windows.Forms.Button();
		this.groupBox25 = new System.Windows.Forms.GroupBox();
		this.textBox76 = new System.Windows.Forms.TextBox();
		this.label133 = new System.Windows.Forms.Label();
		this.label130 = new System.Windows.Forms.Label();
		this.label134 = new System.Windows.Forms.Label();
		this.checkBox11 = new System.Windows.Forms.CheckBox();
		this.label143 = new System.Windows.Forms.Label();
		this.label132 = new System.Windows.Forms.Label();
		this.checkBox9 = new System.Windows.Forms.CheckBox();
		this.label144 = new System.Windows.Forms.Label();
		this.textBox77 = new System.Windows.Forms.TextBox();
		this.textBox82 = new System.Windows.Forms.TextBox();
		this.textBox63 = new System.Windows.Forms.TextBox();
		this.label106 = new System.Windows.Forms.Label();
		this.label107 = new System.Windows.Forms.Label();
		this.textBox67 = new System.Windows.Forms.TextBox();
		this.label114 = new System.Windows.Forms.Label();
		this.label115 = new System.Windows.Forms.Label();
		this.textBox68 = new System.Windows.Forms.TextBox();
		this.label116 = new System.Windows.Forms.Label();
		this.label117 = new System.Windows.Forms.Label();
		this.label118 = new System.Windows.Forms.Label();
		this.textBox69 = new System.Windows.Forms.TextBox();
		this.tabPage8 = new System.Windows.Forms.TabPage();
		this.button21 = new System.Windows.Forms.Button();
		this.button4 = new System.Windows.Forms.Button();
		this.progressBar3 = new System.Windows.Forms.ProgressBar();
		this.textBox3 = new System.Windows.Forms.TextBox();
		this.button5 = new System.Windows.Forms.Button();
		this.groupBox24 = new System.Windows.Forms.GroupBox();
		this.textBox117 = new System.Windows.Forms.TextBox();
		this.textBox64 = new System.Windows.Forms.TextBox();
		this.label58 = new System.Windows.Forms.Label();
		this.label108 = new System.Windows.Forms.Label();
		this.label110 = new System.Windows.Forms.Label();
		this.label180 = new System.Windows.Forms.Label();
		this.textBox65 = new System.Windows.Forms.TextBox();
		this.label111 = new System.Windows.Forms.Label();
		this.label112 = new System.Windows.Forms.Label();
		this.label113 = new System.Windows.Forms.Label();
		this.textBox66 = new System.Windows.Forms.TextBox();
		this.groupBox21 = new System.Windows.Forms.GroupBox();
		this.textBox49 = new System.Windows.Forms.TextBox();
		this.label125 = new System.Windows.Forms.Label();
		this.checkBox17 = new System.Windows.Forms.CheckBox();
		this.label126 = new System.Windows.Forms.Label();
		this.textBox50 = new System.Windows.Forms.TextBox();
		this.label137 = new System.Windows.Forms.Label();
		this.label138 = new System.Windows.Forms.Label();
		this.label139 = new System.Windows.Forms.Label();
		this.label140 = new System.Windows.Forms.Label();
		this.textBox51 = new System.Windows.Forms.TextBox();
		this.textBox37 = new System.Windows.Forms.TextBox();
		this.label72 = new System.Windows.Forms.Label();
		this.checkBox10 = new System.Windows.Forms.CheckBox();
		this.textBox39 = new System.Windows.Forms.TextBox();
		this.label73 = new System.Windows.Forms.Label();
		this.checkBox13 = new System.Windows.Forms.CheckBox();
		this.label75 = new System.Windows.Forms.Label();
		this.label76 = new System.Windows.Forms.Label();
		this.checkBox16 = new System.Windows.Forms.CheckBox();
		this.textBox41 = new System.Windows.Forms.TextBox();
		this.label77 = new System.Windows.Forms.Label();
		this.label78 = new System.Windows.Forms.Label();
		this.label80 = new System.Windows.Forms.Label();
		this.textBox42 = new System.Windows.Forms.TextBox();
		this.textBox43 = new System.Windows.Forms.TextBox();
		this.label83 = new System.Windows.Forms.Label();
		this.label84 = new System.Windows.Forms.Label();
		this.label85 = new System.Windows.Forms.Label();
		this.label86 = new System.Windows.Forms.Label();
		this.textBox44 = new System.Windows.Forms.TextBox();
		this.label87 = new System.Windows.Forms.Label();
		this.label88 = new System.Windows.Forms.Label();
		this.label89 = new System.Windows.Forms.Label();
		this.label90 = new System.Windows.Forms.Label();
		this.textBox45 = new System.Windows.Forms.TextBox();
		this.label91 = new System.Windows.Forms.Label();
		this.textBox46 = new System.Windows.Forms.TextBox();
		this.label95 = new System.Windows.Forms.Label();
		this.label109 = new System.Windows.Forms.Label();
		this.textBox48 = new System.Windows.Forms.TextBox();
		this.textBox7 = new System.Windows.Forms.TextBox();
		this.label12 = new System.Windows.Forms.Label();
		this.checkBox5 = new System.Windows.Forms.CheckBox();
		this.textBox59 = new System.Windows.Forms.TextBox();
		this.label98 = new System.Windows.Forms.Label();
		this.checkBox6 = new System.Windows.Forms.CheckBox();
		this.label99 = new System.Windows.Forms.Label();
		this.label55 = new System.Windows.Forms.Label();
		this.checkBox4 = new System.Windows.Forms.CheckBox();
		this.textBox61 = new System.Windows.Forms.TextBox();
		this.label104 = new System.Windows.Forms.Label();
		this.label101 = new System.Windows.Forms.Label();
		this.label105 = new System.Windows.Forms.Label();
		this.textBox38 = new System.Windows.Forms.TextBox();
		this.textBox40 = new System.Windows.Forms.TextBox();
		this.label103 = new System.Windows.Forms.Label();
		this.label70 = new System.Windows.Forms.Label();
		this.label61 = new System.Windows.Forms.Label();
		this.label97 = new System.Windows.Forms.Label();
		this.textBox62 = new System.Windows.Forms.TextBox();
		this.label64 = new System.Windows.Forms.Label();
		this.label67 = new System.Windows.Forms.Label();
		this.label66 = new System.Windows.Forms.Label();
		this.label79 = new System.Windows.Forms.Label();
		this.textBox57 = new System.Windows.Forms.TextBox();
		this.label82 = new System.Windows.Forms.Label();
		this.textBox56 = new System.Windows.Forms.TextBox();
		this.label93 = new System.Windows.Forms.Label();
		this.label96 = new System.Windows.Forms.Label();
		this.textBox58 = new System.Windows.Forms.TextBox();
		this.tabPage1 = new System.Windows.Forms.TabPage();
		this.button13 = new System.Windows.Forms.Button();
		this.groupBox4 = new System.Windows.Forms.GroupBox();
		this.textBox123 = new System.Windows.Forms.TextBox();
		this.label199 = new System.Windows.Forms.Label();
		this.label200 = new System.Windows.Forms.Label();
		this.textBox122 = new System.Windows.Forms.TextBox();
		this.label182 = new System.Windows.Forms.Label();
		this.textBox118 = new System.Windows.Forms.TextBox();
		this.label185 = new System.Windows.Forms.Label();
		this.checkBox2 = new System.Windows.Forms.CheckBox();
		this.textBox119 = new System.Windows.Forms.TextBox();
		this.label186 = new System.Windows.Forms.Label();
		this.label187 = new System.Windows.Forms.Label();
		this.button2 = new System.Windows.Forms.Button();
		this.progressBar2 = new System.Windows.Forms.ProgressBar();
		this.textBox2 = new System.Windows.Forms.TextBox();
		this.button3 = new System.Windows.Forms.Button();
		this.groupBox18 = new System.Windows.Forms.GroupBox();
		this.textBox25 = new System.Windows.Forms.TextBox();
		this.textBox26 = new System.Windows.Forms.TextBox();
		this.textBox27 = new System.Windows.Forms.TextBox();
		this.textBox28 = new System.Windows.Forms.TextBox();
		this.textBox29 = new System.Windows.Forms.TextBox();
		this.textBox30 = new System.Windows.Forms.TextBox();
		this.textBox31 = new System.Windows.Forms.TextBox();
		this.label53 = new System.Windows.Forms.Label();
		this.label51 = new System.Windows.Forms.Label();
		this.label52 = new System.Windows.Forms.Label();
		this.label49 = new System.Windows.Forms.Label();
		this.label50 = new System.Windows.Forms.Label();
		this.label30 = new System.Windows.Forms.Label();
		this.textBox16 = new System.Windows.Forms.TextBox();
		this.label31 = new System.Windows.Forms.Label();
		this.label32 = new System.Windows.Forms.Label();
		this.label33 = new System.Windows.Forms.Label();
		this.label34 = new System.Windows.Forms.Label();
		this.textBox17 = new System.Windows.Forms.TextBox();
		this.label35 = new System.Windows.Forms.Label();
		this.label36 = new System.Windows.Forms.Label();
		this.textBox18 = new System.Windows.Forms.TextBox();
		this.textBox19 = new System.Windows.Forms.TextBox();
		this.label37 = new System.Windows.Forms.Label();
		this.label38 = new System.Windows.Forms.Label();
		this.label39 = new System.Windows.Forms.Label();
		this.label40 = new System.Windows.Forms.Label();
		this.textBox20 = new System.Windows.Forms.TextBox();
		this.textBox21 = new System.Windows.Forms.TextBox();
		this.label41 = new System.Windows.Forms.Label();
		this.label42 = new System.Windows.Forms.Label();
		this.label43 = new System.Windows.Forms.Label();
		this.label44 = new System.Windows.Forms.Label();
		this.textBox22 = new System.Windows.Forms.TextBox();
		this.textBox23 = new System.Windows.Forms.TextBox();
		this.label45 = new System.Windows.Forms.Label();
		this.label46 = new System.Windows.Forms.Label();
		this.label47 = new System.Windows.Forms.Label();
		this.label48 = new System.Windows.Forms.Label();
		this.textBox24 = new System.Windows.Forms.TextBox();
		this.tabPage6 = new System.Windows.Forms.TabPage();
		this.groupBox6 = new System.Windows.Forms.GroupBox();
		this.pictureBox1 = new System.Windows.Forms.PictureBox();
		this.button18 = new System.Windows.Forms.Button();
		this.button16 = new System.Windows.Forms.Button();
		this.button17 = new System.Windows.Forms.Button();
		this.button12 = new System.Windows.Forms.Button();
		this.button20 = new System.Windows.Forms.Button();
		this.button1 = new System.Windows.Forms.Button();
		this.progressBar1 = new System.Windows.Forms.ProgressBar();
		this.textBox98 = new System.Windows.Forms.TextBox();
		this.button48 = new System.Windows.Forms.Button();
		this.groupBox17 = new System.Windows.Forms.GroupBox();
		this.textBox114 = new System.Windows.Forms.TextBox();
		this.label4 = new System.Windows.Forms.Label();
		this.label5 = new System.Windows.Forms.Label();
		this.textBox113 = new System.Windows.Forms.TextBox();
		this.label2 = new System.Windows.Forms.Label();
		this.label3 = new System.Windows.Forms.Label();
		this.textBox110 = new System.Windows.Forms.TextBox();
		this.textBox1 = new System.Windows.Forms.TextBox();
		this.label81 = new System.Windows.Forms.Label();
		this.label1 = new System.Windows.Forms.Label();
		this.label100 = new System.Windows.Forms.Label();
		this.comboBox2 = new System.Windows.Forms.ComboBox();
		this.textBox112 = new System.Windows.Forms.TextBox();
		this.label62 = new System.Windows.Forms.Label();
		this.textBox78 = new System.Windows.Forms.TextBox();
		this.label74 = new System.Windows.Forms.Label();
		this.label136 = new System.Windows.Forms.Label();
		this.radioButton2 = new System.Windows.Forms.RadioButton();
		this.radioButton1 = new System.Windows.Forms.RadioButton();
		this.label14 = new System.Windows.Forms.Label();
		this.textBox15 = new System.Windows.Forms.TextBox();
		this.label11 = new System.Windows.Forms.Label();
		this.label28 = new System.Windows.Forms.Label();
		this.label10 = new System.Windows.Forms.Label();
		this.label29 = new System.Windows.Forms.Label();
		this.textBox6 = new System.Windows.Forms.TextBox();
		this.label27 = new System.Windows.Forms.Label();
		this.label13 = new System.Windows.Forms.Label();
		this.textBox8 = new System.Windows.Forms.TextBox();
		this.textBox11 = new System.Windows.Forms.TextBox();
		this.label18 = new System.Windows.Forms.Label();
		this.label19 = new System.Windows.Forms.Label();
		this.label17 = new System.Windows.Forms.Label();
		this.label20 = new System.Windows.Forms.Label();
		this.textBox10 = new System.Windows.Forms.TextBox();
		this.textBox12 = new System.Windows.Forms.TextBox();
		this.label16 = new System.Windows.Forms.Label();
		this.label21 = new System.Windows.Forms.Label();
		this.label15 = new System.Windows.Forms.Label();
		this.label22 = new System.Windows.Forms.Label();
		this.textBox9 = new System.Windows.Forms.TextBox();
		this.textBox13 = new System.Windows.Forms.TextBox();
		this.label26 = new System.Windows.Forms.Label();
		this.label23 = new System.Windows.Forms.Label();
		this.label25 = new System.Windows.Forms.Label();
		this.label24 = new System.Windows.Forms.Label();
		this.textBox14 = new System.Windows.Forms.TextBox();
		this.tabControl3 = new System.Windows.Forms.TabControl();
		this.tabPage3 = new System.Windows.Forms.TabPage();
		this.button26 = new System.Windows.Forms.Button();
		this.button27 = new System.Windows.Forms.Button();
		this.progressBar7 = new System.Windows.Forms.ProgressBar();
		this.textBox79 = new System.Windows.Forms.TextBox();
		this.button28 = new System.Windows.Forms.Button();
		this.groupBox12 = new System.Windows.Forms.GroupBox();
		this.textBox73 = new System.Windows.Forms.TextBox();
		this.radioButton12 = new System.Windows.Forms.RadioButton();
		this.button19 = new System.Windows.Forms.Button();
		this.checkBox20 = new System.Windows.Forms.CheckBox();
		this.textBox54 = new System.Windows.Forms.TextBox();
		this.label154 = new System.Windows.Forms.Label();
		this.radioButton11 = new System.Windows.Forms.RadioButton();
		this.label148 = new System.Windows.Forms.Label();
		this.groupBox8 = new System.Windows.Forms.GroupBox();
		this.button50 = new System.Windows.Forms.Button();
		this.radioButton6 = new System.Windows.Forms.RadioButton();
		this.checkBox19 = new System.Windows.Forms.CheckBox();
		this.label146 = new System.Windows.Forms.Label();
		this.textBox52 = new System.Windows.Forms.TextBox();
		this.label142 = new System.Windows.Forms.Label();
		this.radioButton5 = new System.Windows.Forms.RadioButton();
		this.textBox53 = new System.Windows.Forms.TextBox();
		this.comboBox5 = new System.Windows.Forms.ComboBox();
		this.comboBox6 = new System.Windows.Forms.ComboBox();
		this.tabPage12.SuspendLayout();
		this.groupBox13.SuspendLayout();
		this.groupBox3.SuspendLayout();
		this.groupBox2.SuspendLayout();
		this.groupBox29.SuspendLayout();
		this.tabPage10.SuspendLayout();
		this.groupBox5.SuspendLayout();
		this.groupBox1.SuspendLayout();
		this.tabPage2.SuspendLayout();
		this.groupBox27.SuspendLayout();
		this.tabPage9.SuspendLayout();
		this.groupBox25.SuspendLayout();
		this.tabPage8.SuspendLayout();
		this.groupBox24.SuspendLayout();
		this.groupBox21.SuspendLayout();
		this.tabPage1.SuspendLayout();
		this.groupBox4.SuspendLayout();
		this.groupBox18.SuspendLayout();
		this.tabPage6.SuspendLayout();
		this.groupBox6.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.pictureBox1).BeginInit();
		this.groupBox17.SuspendLayout();
		this.tabControl3.SuspendLayout();
		this.tabPage3.SuspendLayout();
		this.groupBox12.SuspendLayout();
		this.groupBox8.SuspendLayout();
		base.SuspendLayout();
		this.tabPage12.Controls.Add(this.groupBox13);
		this.tabPage12.Controls.Add(this.groupBox29);
		this.tabPage12.Controls.Add(this.button25);
		this.tabPage12.Controls.Add(this.button14);
		this.tabPage12.Controls.Add(this.progressBar8);
		this.tabPage12.Controls.Add(this.textBox60);
		this.tabPage12.Controls.Add(this.button15);
		this.tabPage12.Location = new System.Drawing.Point(4, 29);
		this.tabPage12.Name = "tabPage12";
		this.tabPage12.Padding = new System.Windows.Forms.Padding(3);
		this.tabPage12.Size = new System.Drawing.Size(912, 767);
		this.tabPage12.TabIndex = 6;
		this.tabPage12.Text = "面板打印";
		this.tabPage12.UseVisualStyleBackColor = true;
		this.groupBox13.Controls.Add(this.checkBox8);
		this.groupBox13.Controls.Add(this.checkBox1);
		this.groupBox13.Controls.Add(this.groupBox3);
		this.groupBox13.Controls.Add(this.checkBox14);
		this.groupBox13.Controls.Add(this.groupBox2);
		this.groupBox13.Location = new System.Drawing.Point(14, 43);
		this.groupBox13.Name = "groupBox13";
		this.groupBox13.Size = new System.Drawing.Size(555, 326);
		this.groupBox13.TabIndex = 74;
		this.groupBox13.TabStop = false;
		this.checkBox8.AutoSize = true;
		this.checkBox8.Location = new System.Drawing.Point(255, 18);
		this.checkBox8.Name = "checkBox8";
		this.checkBox8.Size = new System.Drawing.Size(59, 19);
		this.checkBox8.TabIndex = 63;
		this.checkBox8.Text = "网格";
		this.checkBox8.UseVisualStyleBackColor = true;
		this.checkBox8.CheckedChanged += new System.EventHandler(this.checkBox8_CheckedChanged);
		this.checkBox1.AutoSize = true;
		this.checkBox1.Location = new System.Drawing.Point(106, 18);
		this.checkBox1.Name = "checkBox1";
		this.checkBox1.Size = new System.Drawing.Size(59, 19);
		this.checkBox1.TabIndex = 69;
		this.checkBox1.Text = "面板";
		this.checkBox1.UseVisualStyleBackColor = true;
		this.checkBox1.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
		this.groupBox3.Controls.Add(this.comboBox5);
		this.groupBox3.Controls.Add(this.label57);
		this.groupBox3.Controls.Add(this.label59);
		this.groupBox3.Controls.Add(this.textBox33);
		this.groupBox3.Controls.Add(this.comboBox1);
		this.groupBox3.Controls.Add(this.label54);
		this.groupBox3.Controls.Add(this.label183);
		this.groupBox3.Controls.Add(this.label181);
		this.groupBox3.Controls.Add(this.label178);
		this.groupBox3.Controls.Add(this.label175);
		this.groupBox3.Controls.Add(this.label170);
		this.groupBox3.Controls.Add(this.label171);
		this.groupBox3.Controls.Add(this.textBox103);
		this.groupBox3.Controls.Add(this.textBox102);
		this.groupBox3.Controls.Add(this.textBox97);
		this.groupBox3.Location = new System.Drawing.Point(10, 48);
		this.groupBox3.Name = "groupBox3";
		this.groupBox3.Size = new System.Drawing.Size(257, 261);
		this.groupBox3.TabIndex = 62;
		this.groupBox3.TabStop = false;
		this.groupBox3.Text = "1类填充";
		this.label57.AutoSize = true;
		this.label57.Location = new System.Drawing.Point(220, 210);
		this.label57.Name = "label57";
		this.label57.Size = new System.Drawing.Size(23, 15);
		this.label57.TabIndex = 76;
		this.label57.Text = "mm";
		this.label59.AutoSize = true;
		this.label59.Location = new System.Drawing.Point(12, 207);
		this.label59.Name = "label59";
		this.label59.Size = new System.Drawing.Size(67, 15);
		this.label59.TabIndex = 75;
		this.label59.Text = "压线宽度";
		this.textBox33.Location = new System.Drawing.Point(149, 207);
		this.textBox33.Name = "textBox33";
		this.textBox33.Size = new System.Drawing.Size(61, 25);
		this.textBox33.TabIndex = 77;
		this.comboBox1.FormattingEnabled = true;
		this.comboBox1.Location = new System.Drawing.Point(149, 172);
		this.comboBox1.Name = "comboBox1";
		this.comboBox1.Size = new System.Drawing.Size(61, 23);
		this.comboBox1.TabIndex = 74;
		this.comboBox1.Text = "无";
		this.label54.AutoSize = true;
		this.label54.Location = new System.Drawing.Point(12, 172);
		this.label54.Name = "label54";
		this.label54.Size = new System.Drawing.Size(82, 15);
		this.label54.TabIndex = 50;
		this.label54.Text = "指定挤出机";
		this.label183.AutoSize = true;
		this.label183.Location = new System.Drawing.Point(12, 70);
		this.label183.Name = "label183";
		this.label183.Size = new System.Drawing.Size(67, 15);
		this.label183.TabIndex = 39;
		this.label183.Text = "填充模式";
		this.label181.AutoSize = true;
		this.label181.Location = new System.Drawing.Point(12, 104);
		this.label181.Name = "label181";
		this.label181.Size = new System.Drawing.Size(67, 15);
		this.label181.TabIndex = 42;
		this.label181.Text = "吐丝宽度";
		this.label178.AutoSize = true;
		this.label178.Location = new System.Drawing.Point(12, 138);
		this.label178.Name = "label178";
		this.label178.Size = new System.Drawing.Size(67, 15);
		this.label178.TabIndex = 48;
		this.label178.Text = "填充速度";
		this.label175.AutoSize = true;
		this.label175.Location = new System.Drawing.Point(220, 105);
		this.label175.Name = "label175";
		this.label175.Size = new System.Drawing.Size(23, 15);
		this.label175.TabIndex = 43;
		this.label175.Text = "mm";
		this.label170.AutoSize = true;
		this.label170.Location = new System.Drawing.Point(220, 39);
		this.label170.Name = "label170";
		this.label170.Size = new System.Drawing.Size(23, 15);
		this.label170.TabIndex = 37;
		this.label170.Text = "mm";
		this.label171.AutoSize = true;
		this.label171.Location = new System.Drawing.Point(12, 36);
		this.label171.Name = "label171";
		this.label171.Size = new System.Drawing.Size(67, 15);
		this.label171.TabIndex = 36;
		this.label171.Text = "填充高度";
		this.textBox103.BackColor = System.Drawing.Color.Red;
		this.textBox103.Location = new System.Drawing.Point(149, 138);
		this.textBox103.Name = "textBox103";
		this.textBox103.Size = new System.Drawing.Size(61, 25);
		this.textBox103.TabIndex = 49;
		this.textBox102.BackColor = System.Drawing.Color.Red;
		this.textBox102.Location = new System.Drawing.Point(149, 104);
		this.textBox102.Name = "textBox102";
		this.textBox102.Size = new System.Drawing.Size(61, 25);
		this.textBox102.TabIndex = 44;
		this.textBox97.Location = new System.Drawing.Point(149, 36);
		this.textBox97.Name = "textBox97";
		this.textBox97.Size = new System.Drawing.Size(61, 25);
		this.textBox97.TabIndex = 38;
		this.checkBox14.AutoSize = true;
		this.checkBox14.Location = new System.Drawing.Point(404, 18);
		this.checkBox14.Name = "checkBox14";
		this.checkBox14.Size = new System.Drawing.Size(59, 19);
		this.checkBox14.TabIndex = 56;
		this.checkBox14.Text = "底板";
		this.checkBox14.UseVisualStyleBackColor = true;
		this.checkBox14.CheckedChanged += new System.EventHandler(this.checkBox14_CheckedChanged);
		this.groupBox2.Controls.Add(this.comboBox6);
		this.groupBox2.Controls.Add(this.label60);
		this.groupBox2.Controls.Add(this.label63);
		this.groupBox2.Controls.Add(this.textBox34);
		this.groupBox2.Controls.Add(this.comboBox3);
		this.groupBox2.Controls.Add(this.label56);
		this.groupBox2.Controls.Add(this.label94);
		this.groupBox2.Controls.Add(this.label119);
		this.groupBox2.Controls.Add(this.label120);
		this.groupBox2.Controls.Add(this.label121);
		this.groupBox2.Controls.Add(this.label122);
		this.groupBox2.Controls.Add(this.label124);
		this.groupBox2.Controls.Add(this.textBox47);
		this.groupBox2.Controls.Add(this.textBox70);
		this.groupBox2.Controls.Add(this.textBox71);
		this.groupBox2.Location = new System.Drawing.Point(288, 53);
		this.groupBox2.Name = "groupBox2";
		this.groupBox2.Size = new System.Drawing.Size(257, 256);
		this.groupBox2.TabIndex = 63;
		this.groupBox2.TabStop = false;
		this.groupBox2.Text = "2类填充";
		this.label60.AutoSize = true;
		this.label60.Location = new System.Drawing.Point(220, 208);
		this.label60.Name = "label60";
		this.label60.Size = new System.Drawing.Size(23, 15);
		this.label60.TabIndex = 78;
		this.label60.Text = "mm";
		this.label63.AutoSize = true;
		this.label63.Location = new System.Drawing.Point(12, 205);
		this.label63.Name = "label63";
		this.label63.Size = new System.Drawing.Size(67, 15);
		this.label63.TabIndex = 77;
		this.label63.Text = "压线宽度";
		this.textBox34.Location = new System.Drawing.Point(149, 205);
		this.textBox34.Name = "textBox34";
		this.textBox34.Size = new System.Drawing.Size(61, 25);
		this.textBox34.TabIndex = 79;
		this.comboBox3.FormattingEnabled = true;
		this.comboBox3.Location = new System.Drawing.Point(149, 172);
		this.comboBox3.Name = "comboBox3";
		this.comboBox3.Size = new System.Drawing.Size(61, 23);
		this.comboBox3.TabIndex = 76;
		this.comboBox3.Text = "无";
		this.label56.AutoSize = true;
		this.label56.Location = new System.Drawing.Point(12, 172);
		this.label56.Name = "label56";
		this.label56.Size = new System.Drawing.Size(82, 15);
		this.label56.TabIndex = 75;
		this.label56.Text = "指定挤出机";
		this.label94.AutoSize = true;
		this.label94.Location = new System.Drawing.Point(12, 70);
		this.label94.Name = "label94";
		this.label94.Size = new System.Drawing.Size(67, 15);
		this.label94.TabIndex = 39;
		this.label94.Text = "填充模式";
		this.label119.AutoSize = true;
		this.label119.Location = new System.Drawing.Point(12, 104);
		this.label119.Name = "label119";
		this.label119.Size = new System.Drawing.Size(67, 15);
		this.label119.TabIndex = 42;
		this.label119.Text = "吐丝宽度";
		this.label120.AutoSize = true;
		this.label120.Location = new System.Drawing.Point(12, 138);
		this.label120.Name = "label120";
		this.label120.Size = new System.Drawing.Size(67, 15);
		this.label120.TabIndex = 48;
		this.label120.Text = "填充速度";
		this.label121.AutoSize = true;
		this.label121.Location = new System.Drawing.Point(220, 105);
		this.label121.Name = "label121";
		this.label121.Size = new System.Drawing.Size(23, 15);
		this.label121.TabIndex = 43;
		this.label121.Text = "mm";
		this.label122.AutoSize = true;
		this.label122.Location = new System.Drawing.Point(220, 39);
		this.label122.Name = "label122";
		this.label122.Size = new System.Drawing.Size(23, 15);
		this.label122.TabIndex = 37;
		this.label122.Text = "mm";
		this.label124.AutoSize = true;
		this.label124.Location = new System.Drawing.Point(12, 36);
		this.label124.Name = "label124";
		this.label124.Size = new System.Drawing.Size(67, 15);
		this.label124.TabIndex = 36;
		this.label124.Text = "填充高度";
		this.textBox47.BackColor = System.Drawing.Color.Red;
		this.textBox47.Location = new System.Drawing.Point(149, 138);
		this.textBox47.Name = "textBox47";
		this.textBox47.Size = new System.Drawing.Size(61, 25);
		this.textBox47.TabIndex = 49;
		this.textBox70.BackColor = System.Drawing.Color.Red;
		this.textBox70.Location = new System.Drawing.Point(149, 104);
		this.textBox70.Name = "textBox70";
		this.textBox70.Size = new System.Drawing.Size(61, 25);
		this.textBox70.TabIndex = 44;
		this.textBox71.Location = new System.Drawing.Point(149, 36);
		this.textBox71.Name = "textBox71";
		this.textBox71.Size = new System.Drawing.Size(61, 25);
		this.textBox71.TabIndex = 38;
		this.groupBox29.Controls.Add(this.comboBox4);
		this.groupBox29.Controls.Add(this.label69);
		this.groupBox29.Controls.Add(this.label141);
		this.groupBox29.Controls.Add(this.textBox36);
		this.groupBox29.Controls.Add(this.label71);
		this.groupBox29.Controls.Add(this.label165);
		this.groupBox29.Controls.Add(this.textBox93);
		this.groupBox29.Controls.Add(this.label198);
		this.groupBox29.Controls.Add(this.label163);
		this.groupBox29.Controls.Add(this.radioButton10);
		this.groupBox29.Controls.Add(this.textBox107);
		this.groupBox29.Controls.Add(this.label191);
		this.groupBox29.Controls.Add(this.label188);
		this.groupBox29.Controls.Add(this.textBox104);
		this.groupBox29.Controls.Add(this.label184);
		this.groupBox29.Controls.Add(this.checkBox15);
		this.groupBox29.Controls.Add(this.radioButton9);
		this.groupBox29.Controls.Add(this.textBox111);
		this.groupBox29.Controls.Add(this.label193);
		this.groupBox29.Location = new System.Drawing.Point(14, 375);
		this.groupBox29.Name = "groupBox29";
		this.groupBox29.Size = new System.Drawing.Size(555, 184);
		this.groupBox29.TabIndex = 73;
		this.groupBox29.TabStop = false;
		this.comboBox4.FormattingEnabled = true;
		this.comboBox4.Location = new System.Drawing.Point(398, 149);
		this.comboBox4.Name = "comboBox4";
		this.comboBox4.Size = new System.Drawing.Size(61, 23);
		this.comboBox4.TabIndex = 79;
		this.comboBox4.Text = "无";
		this.label69.AutoSize = true;
		this.label69.Location = new System.Drawing.Point(213, 152);
		this.label69.Name = "label69";
		this.label69.Size = new System.Drawing.Size(23, 15);
		this.label69.TabIndex = 71;
		this.label69.Text = "mm";
		this.label141.AutoSize = true;
		this.label141.Location = new System.Drawing.Point(263, 152);
		this.label141.Name = "label141";
		this.label141.Size = new System.Drawing.Size(82, 15);
		this.label141.TabIndex = 78;
		this.label141.Text = "指定挤出机";
		this.textBox36.Location = new System.Drawing.Point(139, 149);
		this.textBox36.Name = "textBox36";
		this.textBox36.Size = new System.Drawing.Size(61, 25);
		this.textBox36.TabIndex = 70;
		this.label71.AutoSize = true;
		this.label71.Location = new System.Drawing.Point(4, 152);
		this.label71.Name = "label71";
		this.label71.Size = new System.Drawing.Size(67, 15);
		this.label71.TabIndex = 69;
		this.label71.Text = "底座厚度";
		this.label165.AutoSize = true;
		this.label165.Location = new System.Drawing.Point(213, 112);
		this.label165.Name = "label165";
		this.label165.Size = new System.Drawing.Size(23, 15);
		this.label165.TabIndex = 68;
		this.label165.Text = "mm";
		this.textBox93.Location = new System.Drawing.Point(398, 66);
		this.textBox93.Name = "textBox93";
		this.textBox93.Size = new System.Drawing.Size(61, 25);
		this.textBox93.TabIndex = 66;
		this.label198.AutoSize = true;
		this.label198.Location = new System.Drawing.Point(263, 116);
		this.label198.Name = "label198";
		this.label198.Size = new System.Drawing.Size(67, 15);
		this.label198.TabIndex = 39;
		this.label198.Text = "吐丝宽度";
		this.label163.AutoSize = true;
		this.label163.Location = new System.Drawing.Point(263, 71);
		this.label163.Name = "label163";
		this.label163.Size = new System.Drawing.Size(67, 15);
		this.label163.TabIndex = 65;
		this.label163.Text = "打印速度";
		this.radioButton10.AutoSize = true;
		this.radioButton10.Location = new System.Drawing.Point(333, 31);
		this.radioButton10.Name = "radioButton10";
		this.radioButton10.Size = new System.Drawing.Size(58, 19);
		this.radioButton10.TabIndex = 57;
		this.radioButton10.Text = "斜边";
		this.radioButton10.UseVisualStyleBackColor = true;
		this.textBox107.Location = new System.Drawing.Point(398, 109);
		this.textBox107.Name = "textBox107";
		this.textBox107.Size = new System.Drawing.Size(61, 25);
		this.textBox107.TabIndex = 41;
		this.label191.AutoSize = true;
		this.label191.Location = new System.Drawing.Point(4, 69);
		this.label191.Name = "label191";
		this.label191.Size = new System.Drawing.Size(67, 15);
		this.label191.TabIndex = 33;
		this.label191.Text = "打印高度";
		this.label188.AutoSize = true;
		this.label188.Location = new System.Drawing.Point(472, 114);
		this.label188.Name = "label188";
		this.label188.Size = new System.Drawing.Size(23, 15);
		this.label188.TabIndex = 40;
		this.label188.Text = "mm";
		this.textBox104.Location = new System.Drawing.Point(139, 66);
		this.textBox104.Name = "textBox104";
		this.textBox104.Size = new System.Drawing.Size(61, 25);
		this.textBox104.TabIndex = 35;
		this.label184.AutoSize = true;
		this.label184.Location = new System.Drawing.Point(213, 69);
		this.label184.Name = "label184";
		this.label184.Size = new System.Drawing.Size(23, 15);
		this.label184.TabIndex = 34;
		this.label184.Text = "mm";
		this.checkBox15.AutoSize = true;
		this.checkBox15.Location = new System.Drawing.Point(9, 31);
		this.checkBox15.Name = "checkBox15";
		this.checkBox15.Size = new System.Drawing.Size(119, 19);
		this.checkBox15.TabIndex = 56;
		this.checkBox15.Text = "面板花纹打印";
		this.checkBox15.UseVisualStyleBackColor = true;
		this.checkBox15.CheckedChanged += new System.EventHandler(this.checkBox15_CheckedChanged);
		this.radioButton9.AutoSize = true;
		this.radioButton9.Location = new System.Drawing.Point(447, 31);
		this.radioButton9.Name = "radioButton9";
		this.radioButton9.Size = new System.Drawing.Size(58, 19);
		this.radioButton9.TabIndex = 58;
		this.radioButton9.Text = "直边";
		this.radioButton9.UseVisualStyleBackColor = true;
		this.textBox111.Location = new System.Drawing.Point(139, 109);
		this.textBox111.Name = "textBox111";
		this.textBox111.Size = new System.Drawing.Size(61, 25);
		this.textBox111.TabIndex = 49;
		this.label193.AutoSize = true;
		this.label193.Location = new System.Drawing.Point(4, 112);
		this.label193.Name = "label193";
		this.label193.Size = new System.Drawing.Size(67, 15);
		this.label193.TabIndex = 48;
		this.label193.Text = "斜边宽度";
		this.button25.BackColor = System.Drawing.Color.CornflowerBlue;
		this.button25.ForeColor = System.Drawing.Color.Red;
		this.button25.Location = new System.Drawing.Point(387, 669);
		this.button25.Name = "button25";
		this.button25.Size = new System.Drawing.Size(184, 32);
		this.button25.TabIndex = 64;
		this.button25.Text = "文件输出";
		this.button25.UseVisualStyleBackColor = false;
		this.button25.Click += new System.EventHandler(this.button12_Click);
		this.button14.BackColor = System.Drawing.Color.Yellow;
		this.button14.Location = new System.Drawing.Point(387, 617);
		this.button14.Name = "button14";
		this.button14.Size = new System.Drawing.Size(184, 32);
		this.button14.TabIndex = 61;
		this.button14.Text = "预览字边类型";
		this.button14.UseVisualStyleBackColor = false;
		this.button14.Click += new System.EventHandler(this.button1_Click);
		this.progressBar8.Location = new System.Drawing.Point(143, 578);
		this.progressBar8.Name = "progressBar8";
		this.progressBar8.Size = new System.Drawing.Size(215, 23);
		this.progressBar8.TabIndex = 60;
		this.textBox60.Location = new System.Drawing.Point(14, 617);
		this.textBox60.Multiline = true;
		this.textBox60.Name = "textBox60";
		this.textBox60.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this.textBox60.Size = new System.Drawing.Size(344, 84);
		this.textBox60.TabIndex = 59;
		this.button15.ForeColor = System.Drawing.Color.Red;
		this.button15.Location = new System.Drawing.Point(14, 568);
		this.button15.Name = "button15";
		this.button15.Size = new System.Drawing.Size(122, 43);
		this.button15.TabIndex = 57;
		this.button15.Text = "计算路径";
		this.button15.UseVisualStyleBackColor = true;
		this.button15.Click += new System.EventHandler(this.button48_Click);
		this.tabPage10.Controls.Add(this.groupBox5);
		this.tabPage10.Controls.Add(this.button24);
		this.tabPage10.Controls.Add(this.groupBox1);
		this.tabPage10.Controls.Add(this.button10);
		this.tabPage10.Controls.Add(this.progressBar6);
		this.tabPage10.Controls.Add(this.textBox32);
		this.tabPage10.Controls.Add(this.button11);
		this.tabPage10.Location = new System.Drawing.Point(4, 29);
		this.tabPage10.Name = "tabPage10";
		this.tabPage10.Padding = new System.Windows.Forms.Padding(3);
		this.tabPage10.Size = new System.Drawing.Size(912, 767);
		this.tabPage10.TabIndex = 4;
		this.tabPage10.Text = "包边勾边字";
		this.tabPage10.UseVisualStyleBackColor = true;
		this.groupBox5.Controls.Add(this.textBox124);
		this.groupBox5.Controls.Add(this.label206);
		this.groupBox5.Controls.Add(this.label207);
		this.groupBox5.Controls.Add(this.checkBox3);
		this.groupBox5.Controls.Add(this.label212);
		this.groupBox5.Controls.Add(this.textBox128);
		this.groupBox5.Controls.Add(this.label213);
		this.groupBox5.Controls.Add(this.label214);
		this.groupBox5.Controls.Add(this.label215);
		this.groupBox5.Controls.Add(this.textBox129);
		this.groupBox5.Location = new System.Drawing.Point(377, 41);
		this.groupBox5.Name = "groupBox5";
		this.groupBox5.Size = new System.Drawing.Size(250, 176);
		this.groupBox5.TabIndex = 87;
		this.groupBox5.TabStop = false;
		this.textBox124.Location = new System.Drawing.Point(123, 123);
		this.textBox124.Name = "textBox124";
		this.textBox124.Size = new System.Drawing.Size(61, 25);
		this.textBox124.TabIndex = 38;
		this.label206.AutoSize = true;
		this.label206.Location = new System.Drawing.Point(191, 125);
		this.label206.Name = "label206";
		this.label206.Size = new System.Drawing.Size(23, 15);
		this.label206.TabIndex = 36;
		this.label206.Text = "mm";
		this.label207.AutoSize = true;
		this.label207.Location = new System.Drawing.Point(7, 129);
		this.label207.Name = "label207";
		this.label207.Size = new System.Drawing.Size(67, 15);
		this.label207.TabIndex = 37;
		this.label207.Text = "卡板高度";
		this.checkBox3.AutoSize = true;
		this.checkBox3.Location = new System.Drawing.Point(15, 24);
		this.checkBox3.Name = "checkBox3";
		this.checkBox3.Size = new System.Drawing.Size(119, 19);
		this.checkBox3.TabIndex = 30;
		this.checkBox3.Text = "启用卡板暂停";
		this.checkBox3.UseVisualStyleBackColor = true;
		this.label212.AutoSize = true;
		this.label212.Location = new System.Drawing.Point(193, 59);
		this.label212.Name = "label212";
		this.label212.Size = new System.Drawing.Size(23, 15);
		this.label212.TabIndex = 16;
		this.label212.Text = "mm";
		this.textBox128.Location = new System.Drawing.Point(124, 87);
		this.textBox128.Name = "textBox128";
		this.textBox128.Size = new System.Drawing.Size(61, 25);
		this.textBox128.TabIndex = 23;
		this.label213.AutoSize = true;
		this.label213.Location = new System.Drawing.Point(8, 62);
		this.label213.Name = "label213";
		this.label213.Size = new System.Drawing.Size(75, 15);
		this.label213.TabIndex = 18;
		this.label213.Text = "暂停位置X";
		this.label214.AutoSize = true;
		this.label214.Location = new System.Drawing.Point(192, 89);
		this.label214.Name = "label214";
		this.label214.Size = new System.Drawing.Size(23, 15);
		this.label214.TabIndex = 19;
		this.label214.Text = "mm";
		this.label215.AutoSize = true;
		this.label215.Location = new System.Drawing.Point(8, 93);
		this.label215.Name = "label215";
		this.label215.Size = new System.Drawing.Size(75, 15);
		this.label215.TabIndex = 21;
		this.label215.Text = "暂停位置Y";
		this.textBox129.Location = new System.Drawing.Point(125, 56);
		this.textBox129.Name = "textBox129";
		this.textBox129.Size = new System.Drawing.Size(61, 25);
		this.textBox129.TabIndex = 20;
		this.button24.BackColor = System.Drawing.Color.CornflowerBlue;
		this.button24.ForeColor = System.Drawing.Color.Red;
		this.button24.Location = new System.Drawing.Point(387, 669);
		this.button24.Name = "button24";
		this.button24.Size = new System.Drawing.Size(184, 32);
		this.button24.TabIndex = 58;
		this.button24.Text = "文件输出";
		this.button24.UseVisualStyleBackColor = false;
		this.button24.Click += new System.EventHandler(this.button12_Click);
		this.groupBox1.Controls.Add(this.label65);
		this.groupBox1.Controls.Add(this.label68);
		this.groupBox1.Controls.Add(this.textBox35);
		this.groupBox1.Controls.Add(this.checkBox7);
		this.groupBox1.Controls.Add(this.checkBox12);
		this.groupBox1.Controls.Add(this.label135);
		this.groupBox1.Controls.Add(this.label147);
		this.groupBox1.Controls.Add(this.label151);
		this.groupBox1.Controls.Add(this.label153);
		this.groupBox1.Controls.Add(this.label152);
		this.groupBox1.Controls.Add(this.radioButton4);
		this.groupBox1.Controls.Add(this.label128);
		this.groupBox1.Controls.Add(this.radioButton3);
		this.groupBox1.Controls.Add(this.label149);
		this.groupBox1.Controls.Add(this.label145);
		this.groupBox1.Controls.Add(this.label129);
		this.groupBox1.Controls.Add(this.textBox86);
		this.groupBox1.Controls.Add(this.label131);
		this.groupBox1.Controls.Add(this.textBox85);
		this.groupBox1.Controls.Add(this.label127);
		this.groupBox1.Controls.Add(this.textBox87);
		this.groupBox1.Controls.Add(this.textBox74);
		this.groupBox1.Controls.Add(this.textBox83);
		this.groupBox1.Controls.Add(this.textBox75);
		this.groupBox1.Location = new System.Drawing.Point(14, 41);
		this.groupBox1.Name = "groupBox1";
		this.groupBox1.Size = new System.Drawing.Size(344, 356);
		this.groupBox1.TabIndex = 57;
		this.groupBox1.TabStop = false;
		this.label65.AutoSize = true;
		this.label65.Location = new System.Drawing.Point(23, 265);
		this.label65.Name = "label65";
		this.label65.Size = new System.Drawing.Size(97, 15);
		this.label65.TabIndex = 34;
		this.label65.Text = "勾边压线偏移";
		this.label68.AutoSize = true;
		this.label68.Location = new System.Drawing.Point(262, 268);
		this.label68.Name = "label68";
		this.label68.Size = new System.Drawing.Size(23, 15);
		this.label68.TabIndex = 35;
		this.label68.Text = "mm";
		this.textBox35.BackColor = System.Drawing.Color.Red;
		this.textBox35.Location = new System.Drawing.Point(181, 265);
		this.textBox35.Name = "textBox35";
		this.textBox35.Size = new System.Drawing.Size(61, 25);
		this.textBox35.TabIndex = 36;
		this.checkBox7.AutoSize = true;
		this.checkBox7.Location = new System.Drawing.Point(23, 59);
		this.checkBox7.Name = "checkBox7";
		this.checkBox7.Size = new System.Drawing.Size(89, 19);
		this.checkBox7.TabIndex = 33;
		this.checkBox7.Text = "勾边有效";
		this.checkBox7.UseVisualStyleBackColor = true;
		this.checkBox7.CheckedChanged += new System.EventHandler(this.checkBox7_CheckedChanged);
		this.checkBox12.AutoSize = true;
		this.checkBox12.Location = new System.Drawing.Point(23, 24);
		this.checkBox12.Name = "checkBox12";
		this.checkBox12.Size = new System.Drawing.Size(89, 19);
		this.checkBox12.TabIndex = 30;
		this.checkBox12.Text = "包边有效";
		this.checkBox12.UseVisualStyleBackColor = true;
		this.checkBox12.CheckedChanged += new System.EventHandler(this.checkBox12_CheckedChanged);
		this.label135.AutoSize = true;
		this.label135.Location = new System.Drawing.Point(23, 168);
		this.label135.Name = "label135";
		this.label135.Size = new System.Drawing.Size(82, 15);
		this.label135.TabIndex = 12;
		this.label135.Text = "勾包边宽度";
		this.label147.AutoSize = true;
		this.label147.Location = new System.Drawing.Point(23, 199);
		this.label147.Name = "label147";
		this.label147.Size = new System.Drawing.Size(82, 15);
		this.label147.TabIndex = 15;
		this.label147.Text = "勾包边速度";
		this.label151.AutoSize = true;
		this.label151.Location = new System.Drawing.Point(23, 234);
		this.label151.Name = "label151";
		this.label151.Size = new System.Drawing.Size(97, 15);
		this.label151.TabIndex = 18;
		this.label151.Text = "包边压线偏移";
		this.label153.AutoSize = true;
		this.label153.Location = new System.Drawing.Point(23, 300);
		this.label153.Name = "label153";
		this.label153.Size = new System.Drawing.Size(67, 15);
		this.label153.TabIndex = 21;
		this.label153.Text = "吐丝宽度";
		this.label152.AutoSize = true;
		this.label152.Location = new System.Drawing.Point(262, 237);
		this.label152.Name = "label152";
		this.label152.Size = new System.Drawing.Size(23, 15);
		this.label152.TabIndex = 19;
		this.label152.Text = "mm";
		this.radioButton4.AutoSize = true;
		this.radioButton4.Location = new System.Drawing.Point(224, 24);
		this.radioButton4.Name = "radioButton4";
		this.radioButton4.Size = new System.Drawing.Size(58, 19);
		this.radioButton4.TabIndex = 32;
		this.radioButton4.TabStop = true;
		this.radioButton4.Text = "内部";
		this.radioButton4.UseVisualStyleBackColor = true;
		this.label128.AutoSize = true;
		this.label128.Location = new System.Drawing.Point(23, 102);
		this.label128.Name = "label128";
		this.label128.Size = new System.Drawing.Size(67, 15);
		this.label128.TabIndex = 6;
		this.label128.Text = "包边高度";
		this.radioButton3.AutoSize = true;
		this.radioButton3.Location = new System.Drawing.Point(225, 59);
		this.radioButton3.Name = "radioButton3";
		this.radioButton3.Size = new System.Drawing.Size(58, 19);
		this.radioButton3.TabIndex = 31;
		this.radioButton3.TabStop = true;
		this.radioButton3.Text = "外部";
		this.radioButton3.UseVisualStyleBackColor = true;
		this.label149.AutoSize = true;
		this.label149.Location = new System.Drawing.Point(262, 301);
		this.label149.Name = "label149";
		this.label149.Size = new System.Drawing.Size(23, 15);
		this.label149.TabIndex = 16;
		this.label149.Text = "mm";
		this.label145.AutoSize = true;
		this.label145.Location = new System.Drawing.Point(262, 171);
		this.label145.Name = "label145";
		this.label145.Size = new System.Drawing.Size(23, 15);
		this.label145.TabIndex = 13;
		this.label145.Text = "mm";
		this.label129.AutoSize = true;
		this.label129.Location = new System.Drawing.Point(262, 105);
		this.label129.Name = "label129";
		this.label129.Size = new System.Drawing.Size(23, 15);
		this.label129.TabIndex = 7;
		this.label129.Text = "mm";
		this.textBox86.BackColor = System.Drawing.Color.Red;
		this.textBox86.Location = new System.Drawing.Point(181, 300);
		this.textBox86.Name = "textBox86";
		this.textBox86.Size = new System.Drawing.Size(61, 25);
		this.textBox86.TabIndex = 23;
		this.label131.AutoSize = true;
		this.label131.Location = new System.Drawing.Point(262, 136);
		this.label131.Name = "label131";
		this.label131.Size = new System.Drawing.Size(23, 15);
		this.label131.TabIndex = 10;
		this.label131.Text = "mm";
		this.textBox85.BackColor = System.Drawing.Color.Red;
		this.textBox85.Location = new System.Drawing.Point(181, 199);
		this.textBox85.Name = "textBox85";
		this.textBox85.Size = new System.Drawing.Size(61, 25);
		this.textBox85.TabIndex = 17;
		this.label127.AutoSize = true;
		this.label127.Location = new System.Drawing.Point(23, 133);
		this.label127.Name = "label127";
		this.label127.Size = new System.Drawing.Size(67, 15);
		this.label127.TabIndex = 9;
		this.label127.Text = "勾边高度";
		this.textBox87.BackColor = System.Drawing.Color.Red;
		this.textBox87.Location = new System.Drawing.Point(181, 234);
		this.textBox87.Name = "textBox87";
		this.textBox87.Size = new System.Drawing.Size(61, 25);
		this.textBox87.TabIndex = 20;
		this.textBox74.Location = new System.Drawing.Point(181, 102);
		this.textBox74.Name = "textBox74";
		this.textBox74.Size = new System.Drawing.Size(61, 25);
		this.textBox74.TabIndex = 8;
		this.textBox83.Location = new System.Drawing.Point(181, 168);
		this.textBox83.Name = "textBox83";
		this.textBox83.Size = new System.Drawing.Size(61, 25);
		this.textBox83.TabIndex = 14;
		this.textBox75.Location = new System.Drawing.Point(181, 133);
		this.textBox75.Name = "textBox75";
		this.textBox75.Size = new System.Drawing.Size(61, 25);
		this.textBox75.TabIndex = 11;
		this.button10.BackColor = System.Drawing.Color.Yellow;
		this.button10.Location = new System.Drawing.Point(387, 617);
		this.button10.Name = "button10";
		this.button10.Size = new System.Drawing.Size(184, 32);
		this.button10.TabIndex = 56;
		this.button10.Text = "预览字边类型";
		this.button10.UseVisualStyleBackColor = false;
		this.button10.Click += new System.EventHandler(this.button1_Click);
		this.progressBar6.Location = new System.Drawing.Point(143, 578);
		this.progressBar6.Name = "progressBar6";
		this.progressBar6.Size = new System.Drawing.Size(215, 23);
		this.progressBar6.TabIndex = 55;
		this.textBox32.Location = new System.Drawing.Point(14, 617);
		this.textBox32.Multiline = true;
		this.textBox32.Name = "textBox32";
		this.textBox32.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this.textBox32.Size = new System.Drawing.Size(344, 84);
		this.textBox32.TabIndex = 54;
		this.button11.ForeColor = System.Drawing.Color.Red;
		this.button11.Location = new System.Drawing.Point(14, 568);
		this.button11.Name = "button11";
		this.button11.Size = new System.Drawing.Size(122, 43);
		this.button11.TabIndex = 52;
		this.button11.Text = "计算路径";
		this.button11.UseVisualStyleBackColor = true;
		this.button11.Click += new System.EventHandler(this.button48_Click);
		this.tabPage2.Controls.Add(this.button23);
		this.tabPage2.Controls.Add(this.button8);
		this.tabPage2.Controls.Add(this.progressBar5);
		this.tabPage2.Controls.Add(this.textBox5);
		this.tabPage2.Controls.Add(this.button9);
		this.tabPage2.Controls.Add(this.groupBox27);
		this.tabPage2.Location = new System.Drawing.Point(4, 29);
		this.tabPage2.Name = "tabPage2";
		this.tabPage2.Size = new System.Drawing.Size(912, 767);
		this.tabPage2.TabIndex = 9;
		this.tabPage2.Text = "连襟字";
		this.tabPage2.UseVisualStyleBackColor = true;
		this.button23.BackColor = System.Drawing.Color.CornflowerBlue;
		this.button23.ForeColor = System.Drawing.Color.Red;
		this.button23.Location = new System.Drawing.Point(387, 669);
		this.button23.Name = "button23";
		this.button23.Size = new System.Drawing.Size(184, 32);
		this.button23.TabIndex = 57;
		this.button23.Text = "文件输出";
		this.button23.UseVisualStyleBackColor = false;
		this.button23.Click += new System.EventHandler(this.button12_Click);
		this.button8.BackColor = System.Drawing.Color.Yellow;
		this.button8.Location = new System.Drawing.Point(387, 617);
		this.button8.Name = "button8";
		this.button8.Size = new System.Drawing.Size(184, 32);
		this.button8.TabIndex = 56;
		this.button8.Text = "预览字边类型";
		this.button8.UseVisualStyleBackColor = false;
		this.button8.Click += new System.EventHandler(this.button1_Click);
		this.progressBar5.Location = new System.Drawing.Point(143, 578);
		this.progressBar5.Name = "progressBar5";
		this.progressBar5.Size = new System.Drawing.Size(215, 23);
		this.progressBar5.TabIndex = 55;
		this.textBox5.Location = new System.Drawing.Point(14, 617);
		this.textBox5.Multiline = true;
		this.textBox5.Name = "textBox5";
		this.textBox5.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this.textBox5.Size = new System.Drawing.Size(344, 84);
		this.textBox5.TabIndex = 54;
		this.button9.ForeColor = System.Drawing.Color.Red;
		this.button9.Location = new System.Drawing.Point(14, 568);
		this.button9.Name = "button9";
		this.button9.Size = new System.Drawing.Size(122, 43);
		this.button9.TabIndex = 52;
		this.button9.Text = "计算路径";
		this.button9.UseVisualStyleBackColor = true;
		this.button9.Click += new System.EventHandler(this.button48_Click);
		this.groupBox27.Controls.Add(this.textBox55);
		this.groupBox27.Controls.Add(this.label8);
		this.groupBox27.Controls.Add(this.label92);
		this.groupBox27.Controls.Add(this.label9);
		this.groupBox27.Controls.Add(this.textBox115);
		this.groupBox27.Controls.Add(this.label6);
		this.groupBox27.Controls.Add(this.label7);
		this.groupBox27.Controls.Add(this.label162);
		this.groupBox27.Controls.Add(this.radioButton8);
		this.groupBox27.Controls.Add(this.textBox92);
		this.groupBox27.Controls.Add(this.radioButton7);
		this.groupBox27.Controls.Add(this.label160);
		this.groupBox27.Controls.Add(this.label159);
		this.groupBox27.Controls.Add(this.checkBox18);
		this.groupBox27.Controls.Add(this.label158);
		this.groupBox27.Controls.Add(this.textBox90);
		this.groupBox27.Controls.Add(this.textBox91);
		this.groupBox27.Controls.Add(this.label102);
		this.groupBox27.Controls.Add(this.label157);
		this.groupBox27.Controls.Add(this.label150);
		this.groupBox27.Location = new System.Drawing.Point(14, 35);
		this.groupBox27.Name = "groupBox27";
		this.groupBox27.Size = new System.Drawing.Size(290, 303);
		this.groupBox27.TabIndex = 45;
		this.groupBox27.TabStop = false;
		this.textBox55.Location = new System.Drawing.Point(144, 255);
		this.textBox55.Name = "textBox55";
		this.textBox55.Size = new System.Drawing.Size(61, 25);
		this.textBox55.TabIndex = 50;
		this.label8.AutoSize = true;
		this.label8.Location = new System.Drawing.Point(212, 258);
		this.label8.Name = "label8";
		this.label8.Size = new System.Drawing.Size(23, 15);
		this.label8.TabIndex = 49;
		this.label8.Text = "mm";
		this.label92.AutoSize = true;
		this.label92.Location = new System.Drawing.Point(30, 261);
		this.label92.Name = "label92";
		this.label92.Size = new System.Drawing.Size(97, 15);
		this.label92.TabIndex = 48;
		this.label92.Text = "整板排序行距";
		this.label9.AutoSize = true;
		this.label9.Location = new System.Drawing.Point(28, 257);
		this.label9.Name = "label9";
		this.label9.Size = new System.Drawing.Size(0, 15);
		this.label9.TabIndex = 47;
		this.label9.Visible = false;
		this.textBox115.BackColor = System.Drawing.Color.Red;
		this.textBox115.Location = new System.Drawing.Point(143, 215);
		this.textBox115.Name = "textBox115";
		this.textBox115.Size = new System.Drawing.Size(61, 25);
		this.textBox115.TabIndex = 46;
		this.label6.AutoSize = true;
		this.label6.Location = new System.Drawing.Point(211, 218);
		this.label6.Name = "label6";
		this.label6.Size = new System.Drawing.Size(23, 15);
		this.label6.TabIndex = 45;
		this.label6.Text = "mm";
		this.label7.AutoSize = true;
		this.label7.Location = new System.Drawing.Point(29, 221);
		this.label7.Name = "label7";
		this.label7.Size = new System.Drawing.Size(97, 15);
		this.label7.TabIndex = 44;
		this.label7.Text = "连襟支撑偏移";
		this.label162.AutoSize = true;
		this.label162.Location = new System.Drawing.Point(29, 71);
		this.label162.Name = "label162";
		this.label162.Size = new System.Drawing.Size(67, 15);
		this.label162.TabIndex = 42;
		this.label162.Text = "连襟类型";
		this.radioButton8.ForeColor = System.Drawing.SystemColors.ControlText;
		this.radioButton8.Image = (System.Drawing.Image)resources.GetObject("radioButton8.Image");
		this.radioButton8.Location = new System.Drawing.Point(132, 62);
		this.radioButton8.Name = "radioButton8";
		this.radioButton8.Size = new System.Drawing.Size(66, 33);
		this.radioButton8.TabIndex = 43;
		this.radioButton8.TabStop = true;
		this.radioButton8.UseVisualStyleBackColor = true;
		this.textBox92.Location = new System.Drawing.Point(143, 110);
		this.textBox92.Name = "textBox92";
		this.textBox92.Size = new System.Drawing.Size(61, 25);
		this.textBox92.TabIndex = 34;
		this.radioButton7.Image = (System.Drawing.Image)resources.GetObject("radioButton7.Image");
		this.radioButton7.Location = new System.Drawing.Point(216, 62);
		this.radioButton7.Name = "radioButton7";
		this.radioButton7.Size = new System.Drawing.Size(66, 33);
		this.radioButton7.TabIndex = 41;
		this.radioButton7.TabStop = true;
		this.radioButton7.UseVisualStyleBackColor = true;
		this.label160.AutoSize = true;
		this.label160.Location = new System.Drawing.Point(29, 147);
		this.label160.Name = "label160";
		this.label160.Size = new System.Drawing.Size(67, 15);
		this.label160.TabIndex = 35;
		this.label160.Text = "连襟高度";
		this.label159.AutoSize = true;
		this.label159.Location = new System.Drawing.Point(211, 143);
		this.label159.Name = "label159";
		this.label159.Size = new System.Drawing.Size(23, 15);
		this.label159.TabIndex = 33;
		this.label159.Text = "mm";
		this.checkBox18.AutoSize = true;
		this.checkBox18.Location = new System.Drawing.Point(40, 25);
		this.checkBox18.Name = "checkBox18";
		this.checkBox18.Size = new System.Drawing.Size(104, 19);
		this.checkBox18.TabIndex = 40;
		this.checkBox18.Text = "连襟字有效";
		this.checkBox18.UseVisualStyleBackColor = true;
		this.label158.AutoSize = true;
		this.label158.Location = new System.Drawing.Point(29, 116);
		this.label158.Name = "label158";
		this.label158.Size = new System.Drawing.Size(67, 15);
		this.label158.TabIndex = 32;
		this.label158.Text = "连襟宽度";
		this.textBox90.Location = new System.Drawing.Point(143, 179);
		this.textBox90.Name = "textBox90";
		this.textBox90.Size = new System.Drawing.Size(61, 25);
		this.textBox90.TabIndex = 39;
		this.textBox91.Location = new System.Drawing.Point(143, 141);
		this.textBox91.Name = "textBox91";
		this.textBox91.Size = new System.Drawing.Size(61, 25);
		this.textBox91.TabIndex = 36;
		this.label102.AutoSize = true;
		this.label102.Location = new System.Drawing.Point(211, 182);
		this.label102.Name = "label102";
		this.label102.Size = new System.Drawing.Size(23, 15);
		this.label102.TabIndex = 38;
		this.label102.Text = "mm";
		this.label157.AutoSize = true;
		this.label157.Location = new System.Drawing.Point(211, 113);
		this.label157.Name = "label157";
		this.label157.Size = new System.Drawing.Size(23, 15);
		this.label157.TabIndex = 31;
		this.label157.Text = "mm";
		this.label150.AutoSize = true;
		this.label150.Location = new System.Drawing.Point(29, 185);
		this.label150.Name = "label150";
		this.label150.Size = new System.Drawing.Size(97, 15);
		this.label150.TabIndex = 37;
		this.label150.Text = "连襟底座高度";
		this.tabPage9.Controls.Add(this.button22);
		this.tabPage9.Controls.Add(this.button6);
		this.tabPage9.Controls.Add(this.progressBar4);
		this.tabPage9.Controls.Add(this.textBox4);
		this.tabPage9.Controls.Add(this.button7);
		this.tabPage9.Controls.Add(this.groupBox25);
		this.tabPage9.Location = new System.Drawing.Point(4, 29);
		this.tabPage9.Name = "tabPage9";
		this.tabPage9.Padding = new System.Windows.Forms.Padding(3);
		this.tabPage9.Size = new System.Drawing.Size(912, 767);
		this.tabPage9.TabIndex = 3;
		this.tabPage9.Text = "防翘裙边";
		this.tabPage9.UseVisualStyleBackColor = true;
		this.button22.BackColor = System.Drawing.Color.CornflowerBlue;
		this.button22.ForeColor = System.Drawing.Color.Red;
		this.button22.Location = new System.Drawing.Point(387, 669);
		this.button22.Name = "button22";
		this.button22.Size = new System.Drawing.Size(184, 32);
		this.button22.TabIndex = 57;
		this.button22.Text = "文件输出";
		this.button22.UseVisualStyleBackColor = false;
		this.button22.Click += new System.EventHandler(this.button12_Click);
		this.button6.BackColor = System.Drawing.Color.Yellow;
		this.button6.Location = new System.Drawing.Point(387, 617);
		this.button6.Name = "button6";
		this.button6.Size = new System.Drawing.Size(184, 32);
		this.button6.TabIndex = 56;
		this.button6.Text = "预览字边类型";
		this.button6.UseVisualStyleBackColor = false;
		this.button6.Click += new System.EventHandler(this.button1_Click);
		this.progressBar4.Location = new System.Drawing.Point(143, 578);
		this.progressBar4.Name = "progressBar4";
		this.progressBar4.Size = new System.Drawing.Size(215, 23);
		this.progressBar4.TabIndex = 55;
		this.textBox4.Location = new System.Drawing.Point(14, 617);
		this.textBox4.Multiline = true;
		this.textBox4.Name = "textBox4";
		this.textBox4.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this.textBox4.Size = new System.Drawing.Size(344, 84);
		this.textBox4.TabIndex = 54;
		this.button7.ForeColor = System.Drawing.Color.Red;
		this.button7.Location = new System.Drawing.Point(14, 568);
		this.button7.Name = "button7";
		this.button7.Size = new System.Drawing.Size(122, 43);
		this.button7.TabIndex = 52;
		this.button7.Text = "计算路径";
		this.button7.UseVisualStyleBackColor = true;
		this.button7.Click += new System.EventHandler(this.button48_Click);
		this.groupBox25.Controls.Add(this.textBox76);
		this.groupBox25.Controls.Add(this.label133);
		this.groupBox25.Controls.Add(this.label130);
		this.groupBox25.Controls.Add(this.label134);
		this.groupBox25.Controls.Add(this.checkBox11);
		this.groupBox25.Controls.Add(this.label143);
		this.groupBox25.Controls.Add(this.label132);
		this.groupBox25.Controls.Add(this.checkBox9);
		this.groupBox25.Controls.Add(this.label144);
		this.groupBox25.Controls.Add(this.textBox77);
		this.groupBox25.Controls.Add(this.textBox82);
		this.groupBox25.Controls.Add(this.textBox63);
		this.groupBox25.Controls.Add(this.label106);
		this.groupBox25.Controls.Add(this.label107);
		this.groupBox25.Controls.Add(this.textBox67);
		this.groupBox25.Controls.Add(this.label114);
		this.groupBox25.Controls.Add(this.label115);
		this.groupBox25.Controls.Add(this.textBox68);
		this.groupBox25.Controls.Add(this.label116);
		this.groupBox25.Controls.Add(this.label117);
		this.groupBox25.Controls.Add(this.label118);
		this.groupBox25.Controls.Add(this.textBox69);
		this.groupBox25.Location = new System.Drawing.Point(16, 40);
		this.groupBox25.Name = "groupBox25";
		this.groupBox25.Size = new System.Drawing.Size(555, 248);
		this.groupBox25.TabIndex = 38;
		this.groupBox25.TabStop = false;
		this.groupBox25.Text = "防翘边";
		this.textBox76.BackColor = System.Drawing.Color.Red;
		this.textBox76.Location = new System.Drawing.Point(414, 138);
		this.textBox76.Name = "textBox76";
		this.textBox76.Size = new System.Drawing.Size(61, 25);
		this.textBox76.TabIndex = 23;
		this.label133.AutoSize = true;
		this.label133.Location = new System.Drawing.Point(486, 143);
		this.label133.Name = "label133";
		this.label133.Size = new System.Drawing.Size(23, 15);
		this.label133.TabIndex = 19;
		this.label133.Text = "mm";
		this.label130.AutoSize = true;
		this.label130.Location = new System.Drawing.Point(486, 63);
		this.label130.Name = "label130";
		this.label130.Size = new System.Drawing.Size(23, 15);
		this.label130.TabIndex = 16;
		this.label130.Text = "mm";
		this.label134.AutoSize = true;
		this.label134.Location = new System.Drawing.Point(299, 143);
		this.label134.Name = "label134";
		this.label134.Size = new System.Drawing.Size(90, 15);
		this.label134.TabIndex = 21;
		this.label134.Text = "V型开口宽度";
		this.checkBox11.AutoSize = true;
		this.checkBox11.Location = new System.Drawing.Point(100, 196);
		this.checkBox11.Name = "checkBox11";
		this.checkBox11.Size = new System.Drawing.Size(74, 19);
		this.checkBox11.TabIndex = 31;
		this.checkBox11.Text = "内防翘";
		this.checkBox11.UseVisualStyleBackColor = true;
		this.label143.AutoSize = true;
		this.label143.Location = new System.Drawing.Point(486, 101);
		this.label143.Name = "label143";
		this.label143.Size = new System.Drawing.Size(23, 15);
		this.label143.TabIndex = 30;
		this.label143.Text = "mm";
		this.label132.AutoSize = true;
		this.label132.Location = new System.Drawing.Point(299, 62);
		this.label132.Name = "label132";
		this.label132.Size = new System.Drawing.Size(67, 15);
		this.label132.TabIndex = 18;
		this.label132.Text = "防翘长度";
		this.checkBox9.AutoSize = true;
		this.checkBox9.Location = new System.Drawing.Point(6, 196);
		this.checkBox9.Name = "checkBox9";
		this.checkBox9.Size = new System.Drawing.Size(74, 19);
		this.checkBox9.TabIndex = 30;
		this.checkBox9.Text = "外防翘";
		this.checkBox9.UseVisualStyleBackColor = true;
		this.label144.AutoSize = true;
		this.label144.Location = new System.Drawing.Point(299, 100);
		this.label144.Name = "label144";
		this.label144.Size = new System.Drawing.Size(67, 15);
		this.label144.TabIndex = 31;
		this.label144.Text = "防翘宽度";
		this.textBox77.Location = new System.Drawing.Point(414, 57);
		this.textBox77.Name = "textBox77";
		this.textBox77.Size = new System.Drawing.Size(61, 25);
		this.textBox77.TabIndex = 20;
		this.textBox82.BackColor = System.Drawing.Color.Red;
		this.textBox82.Location = new System.Drawing.Point(414, 95);
		this.textBox82.Name = "textBox82";
		this.textBox82.Size = new System.Drawing.Size(61, 25);
		this.textBox82.TabIndex = 32;
		this.textBox63.BackColor = System.Drawing.Color.Red;
		this.textBox63.Location = new System.Drawing.Point(414, 24);
		this.textBox63.Name = "textBox63";
		this.textBox63.Size = new System.Drawing.Size(61, 25);
		this.textBox63.TabIndex = 29;
		this.label106.AutoSize = true;
		this.label106.Location = new System.Drawing.Point(486, 30);
		this.label106.Name = "label106";
		this.label106.Size = new System.Drawing.Size(23, 15);
		this.label106.TabIndex = 28;
		this.label106.Text = "mm";
		this.label107.AutoSize = true;
		this.label107.Location = new System.Drawing.Point(299, 29);
		this.label107.Name = "label107";
		this.label107.Size = new System.Drawing.Size(67, 15);
		this.label107.TabIndex = 27;
		this.label107.Text = "防翘高度";
		this.textBox67.BackColor = System.Drawing.Color.Red;
		this.textBox67.Location = new System.Drawing.Point(121, 87);
		this.textBox67.Name = "textBox67";
		this.textBox67.Size = new System.Drawing.Size(61, 25);
		this.textBox67.TabIndex = 26;
		this.label114.AutoSize = true;
		this.label114.Location = new System.Drawing.Point(192, 27);
		this.label114.Name = "label114";
		this.label114.Size = new System.Drawing.Size(23, 15);
		this.label114.TabIndex = 16;
		this.label114.Text = "mm";
		this.label115.AutoSize = true;
		this.label115.Location = new System.Drawing.Point(6, 92);
		this.label115.Name = "label115";
		this.label115.Size = new System.Drawing.Size(67, 15);
		this.label115.TabIndex = 24;
		this.label115.Text = "防翘速度";
		this.textBox68.BackColor = System.Drawing.Color.Red;
		this.textBox68.Location = new System.Drawing.Point(121, 52);
		this.textBox68.Name = "textBox68";
		this.textBox68.Size = new System.Drawing.Size(61, 25);
		this.textBox68.TabIndex = 23;
		this.label116.AutoSize = true;
		this.label116.Location = new System.Drawing.Point(6, 26);
		this.label116.Name = "label116";
		this.label116.Size = new System.Drawing.Size(67, 15);
		this.label116.TabIndex = 18;
		this.label116.Text = "压线宽度";
		this.label117.AutoSize = true;
		this.label117.Location = new System.Drawing.Point(192, 57);
		this.label117.Name = "label117";
		this.label117.Size = new System.Drawing.Size(23, 15);
		this.label117.TabIndex = 19;
		this.label117.Text = "mm";
		this.label118.AutoSize = true;
		this.label118.Location = new System.Drawing.Point(6, 57);
		this.label118.Name = "label118";
		this.label118.Size = new System.Drawing.Size(67, 15);
		this.label118.TabIndex = 21;
		this.label118.Text = "吐丝宽度";
		this.textBox69.BackColor = System.Drawing.SystemColors.Window;
		this.textBox69.Location = new System.Drawing.Point(121, 21);
		this.textBox69.Name = "textBox69";
		this.textBox69.Size = new System.Drawing.Size(61, 25);
		this.textBox69.TabIndex = 20;
		this.tabPage8.Controls.Add(this.button21);
		this.tabPage8.Controls.Add(this.button4);
		this.tabPage8.Controls.Add(this.progressBar3);
		this.tabPage8.Controls.Add(this.textBox3);
		this.tabPage8.Controls.Add(this.button5);
		this.tabPage8.Controls.Add(this.groupBox24);
		this.tabPage8.Controls.Add(this.groupBox21);
		this.tabPage8.Location = new System.Drawing.Point(4, 29);
		this.tabPage8.Name = "tabPage8";
		this.tabPage8.Padding = new System.Windows.Forms.Padding(3);
		this.tabPage8.Size = new System.Drawing.Size(912, 767);
		this.tabPage8.TabIndex = 2;
		this.tabPage8.Text = "台阶V槽";
		this.tabPage8.UseVisualStyleBackColor = true;
		this.button21.BackColor = System.Drawing.Color.CornflowerBlue;
		this.button21.ForeColor = System.Drawing.Color.Red;
		this.button21.Location = new System.Drawing.Point(387, 669);
		this.button21.Name = "button21";
		this.button21.Size = new System.Drawing.Size(184, 32);
		this.button21.TabIndex = 57;
		this.button21.Text = "文件输出";
		this.button21.UseVisualStyleBackColor = false;
		this.button21.Click += new System.EventHandler(this.button12_Click);
		this.button4.BackColor = System.Drawing.Color.Yellow;
		this.button4.Location = new System.Drawing.Point(387, 617);
		this.button4.Name = "button4";
		this.button4.Size = new System.Drawing.Size(184, 32);
		this.button4.TabIndex = 56;
		this.button4.Text = "预览字边类型";
		this.button4.UseVisualStyleBackColor = false;
		this.button4.Click += new System.EventHandler(this.button1_Click);
		this.progressBar3.Location = new System.Drawing.Point(143, 578);
		this.progressBar3.Name = "progressBar3";
		this.progressBar3.Size = new System.Drawing.Size(215, 23);
		this.progressBar3.TabIndex = 55;
		this.textBox3.Location = new System.Drawing.Point(14, 617);
		this.textBox3.Multiline = true;
		this.textBox3.Name = "textBox3";
		this.textBox3.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this.textBox3.Size = new System.Drawing.Size(344, 84);
		this.textBox3.TabIndex = 54;
		this.button5.ForeColor = System.Drawing.Color.Red;
		this.button5.Location = new System.Drawing.Point(14, 568);
		this.button5.Name = "button5";
		this.button5.Size = new System.Drawing.Size(122, 43);
		this.button5.TabIndex = 52;
		this.button5.Text = "计算路径";
		this.button5.UseVisualStyleBackColor = true;
		this.button5.Click += new System.EventHandler(this.button48_Click);
		this.groupBox24.Controls.Add(this.textBox117);
		this.groupBox24.Controls.Add(this.textBox64);
		this.groupBox24.Controls.Add(this.label58);
		this.groupBox24.Controls.Add(this.label108);
		this.groupBox24.Controls.Add(this.label110);
		this.groupBox24.Controls.Add(this.label180);
		this.groupBox24.Controls.Add(this.textBox65);
		this.groupBox24.Controls.Add(this.label111);
		this.groupBox24.Controls.Add(this.label112);
		this.groupBox24.Controls.Add(this.label113);
		this.groupBox24.Controls.Add(this.textBox66);
		this.groupBox24.Location = new System.Drawing.Point(12, 340);
		this.groupBox24.Name = "groupBox24";
		this.groupBox24.Size = new System.Drawing.Size(224, 215);
		this.groupBox24.TabIndex = 38;
		this.groupBox24.TabStop = false;
		this.textBox117.Location = new System.Drawing.Point(123, 130);
		this.textBox117.Name = "textBox117";
		this.textBox117.Size = new System.Drawing.Size(61, 25);
		this.textBox117.TabIndex = 33;
		this.textBox64.BackColor = System.Drawing.Color.Red;
		this.textBox64.Location = new System.Drawing.Point(123, 91);
		this.textBox64.Name = "textBox64";
		this.textBox64.Size = new System.Drawing.Size(61, 25);
		this.textBox64.TabIndex = 26;
		this.label58.AutoSize = true;
		this.label58.Location = new System.Drawing.Point(189, 133);
		this.label58.Name = "label58";
		this.label58.Size = new System.Drawing.Size(23, 15);
		this.label58.TabIndex = 32;
		this.label58.Text = "mm";
		this.label108.AutoSize = true;
		this.label108.Location = new System.Drawing.Point(189, 96);
		this.label108.Name = "label108";
		this.label108.Size = new System.Drawing.Size(23, 15);
		this.label108.TabIndex = 25;
		this.label108.Text = "mm";
		this.label110.AutoSize = true;
		this.label110.Location = new System.Drawing.Point(5, 97);
		this.label110.Name = "label110";
		this.label110.Size = new System.Drawing.Size(97, 15);
		this.label110.TabIndex = 24;
		this.label110.Text = "喷头吐丝宽度";
		this.label180.AutoSize = true;
		this.label180.Location = new System.Drawing.Point(5, 133);
		this.label180.Name = "label180";
		this.label180.Size = new System.Drawing.Size(67, 15);
		this.label180.TabIndex = 31;
		this.label180.Text = "台阶厚度";
		this.textBox65.BackColor = System.Drawing.Color.Red;
		this.textBox65.Location = new System.Drawing.Point(123, 56);
		this.textBox65.Name = "textBox65";
		this.textBox65.Size = new System.Drawing.Size(61, 25);
		this.textBox65.TabIndex = 23;
		this.label111.AutoSize = true;
		this.label111.Location = new System.Drawing.Point(5, 31);
		this.label111.Name = "label111";
		this.label111.Size = new System.Drawing.Size(67, 15);
		this.label111.TabIndex = 18;
		this.label111.Text = "台阶速度";
		this.label112.AutoSize = true;
		this.label112.Location = new System.Drawing.Point(189, 60);
		this.label112.Name = "label112";
		this.label112.Size = new System.Drawing.Size(23, 15);
		this.label112.TabIndex = 19;
		this.label112.Text = "mm";
		this.label113.AutoSize = true;
		this.label113.Location = new System.Drawing.Point(5, 62);
		this.label113.Name = "label113";
		this.label113.Size = new System.Drawing.Size(97, 15);
		this.label113.TabIndex = 21;
		this.label113.Text = "喷头水平偏移";
		this.textBox66.BackColor = System.Drawing.Color.Red;
		this.textBox66.Location = new System.Drawing.Point(123, 25);
		this.textBox66.Name = "textBox66";
		this.textBox66.Size = new System.Drawing.Size(61, 25);
		this.textBox66.TabIndex = 20;
		this.groupBox21.Controls.Add(this.textBox49);
		this.groupBox21.Controls.Add(this.label125);
		this.groupBox21.Controls.Add(this.checkBox17);
		this.groupBox21.Controls.Add(this.label126);
		this.groupBox21.Controls.Add(this.textBox50);
		this.groupBox21.Controls.Add(this.label137);
		this.groupBox21.Controls.Add(this.label138);
		this.groupBox21.Controls.Add(this.label139);
		this.groupBox21.Controls.Add(this.label140);
		this.groupBox21.Controls.Add(this.textBox51);
		this.groupBox21.Controls.Add(this.textBox37);
		this.groupBox21.Controls.Add(this.label72);
		this.groupBox21.Controls.Add(this.checkBox10);
		this.groupBox21.Controls.Add(this.textBox39);
		this.groupBox21.Controls.Add(this.label73);
		this.groupBox21.Controls.Add(this.checkBox13);
		this.groupBox21.Controls.Add(this.label75);
		this.groupBox21.Controls.Add(this.label76);
		this.groupBox21.Controls.Add(this.checkBox16);
		this.groupBox21.Controls.Add(this.textBox41);
		this.groupBox21.Controls.Add(this.label77);
		this.groupBox21.Controls.Add(this.label78);
		this.groupBox21.Controls.Add(this.label80);
		this.groupBox21.Controls.Add(this.textBox42);
		this.groupBox21.Controls.Add(this.textBox43);
		this.groupBox21.Controls.Add(this.label83);
		this.groupBox21.Controls.Add(this.label84);
		this.groupBox21.Controls.Add(this.label85);
		this.groupBox21.Controls.Add(this.label86);
		this.groupBox21.Controls.Add(this.textBox44);
		this.groupBox21.Controls.Add(this.label87);
		this.groupBox21.Controls.Add(this.label88);
		this.groupBox21.Controls.Add(this.label89);
		this.groupBox21.Controls.Add(this.label90);
		this.groupBox21.Controls.Add(this.textBox45);
		this.groupBox21.Controls.Add(this.label91);
		this.groupBox21.Controls.Add(this.textBox46);
		this.groupBox21.Controls.Add(this.label95);
		this.groupBox21.Controls.Add(this.label109);
		this.groupBox21.Controls.Add(this.textBox48);
		this.groupBox21.Controls.Add(this.textBox7);
		this.groupBox21.Controls.Add(this.label12);
		this.groupBox21.Controls.Add(this.checkBox5);
		this.groupBox21.Controls.Add(this.textBox59);
		this.groupBox21.Controls.Add(this.label98);
		this.groupBox21.Controls.Add(this.checkBox6);
		this.groupBox21.Controls.Add(this.label99);
		this.groupBox21.Controls.Add(this.label55);
		this.groupBox21.Controls.Add(this.checkBox4);
		this.groupBox21.Controls.Add(this.textBox61);
		this.groupBox21.Controls.Add(this.label104);
		this.groupBox21.Controls.Add(this.label101);
		this.groupBox21.Controls.Add(this.label105);
		this.groupBox21.Controls.Add(this.textBox38);
		this.groupBox21.Controls.Add(this.textBox40);
		this.groupBox21.Controls.Add(this.label103);
		this.groupBox21.Controls.Add(this.label70);
		this.groupBox21.Controls.Add(this.label61);
		this.groupBox21.Controls.Add(this.label97);
		this.groupBox21.Controls.Add(this.textBox62);
		this.groupBox21.Controls.Add(this.label64);
		this.groupBox21.Controls.Add(this.label67);
		this.groupBox21.Controls.Add(this.label66);
		this.groupBox21.Controls.Add(this.label79);
		this.groupBox21.Controls.Add(this.textBox57);
		this.groupBox21.Controls.Add(this.label82);
		this.groupBox21.Controls.Add(this.textBox56);
		this.groupBox21.Controls.Add(this.label93);
		this.groupBox21.Controls.Add(this.label96);
		this.groupBox21.Controls.Add(this.textBox58);
		this.groupBox21.Location = new System.Drawing.Point(14, 12);
		this.groupBox21.Name = "groupBox21";
		this.groupBox21.Size = new System.Drawing.Size(560, 323);
		this.groupBox21.TabIndex = 37;
		this.groupBox21.TabStop = false;
		this.textBox49.Location = new System.Drawing.Point(451, 250);
		this.textBox49.Name = "textBox49";
		this.textBox49.Size = new System.Drawing.Size(61, 25);
		this.textBox49.TabIndex = 69;
		this.label125.AutoSize = true;
		this.label125.Location = new System.Drawing.Point(517, 254);
		this.label125.Name = "label125";
		this.label125.Size = new System.Drawing.Size(23, 15);
		this.label125.TabIndex = 68;
		this.label125.Text = "mm";
		this.checkBox17.AutoSize = true;
		this.checkBox17.Location = new System.Drawing.Point(6, 250);
		this.checkBox17.Name = "checkBox17";
		this.checkBox17.Size = new System.Drawing.Size(97, 19);
		this.checkBox17.TabIndex = 70;
		this.checkBox17.Text = "台阶7有效";
		this.checkBox17.UseVisualStyleBackColor = true;
		this.label126.AutoSize = true;
		this.label126.Location = new System.Drawing.Point(406, 255);
		this.label126.Name = "label126";
		this.label126.Size = new System.Drawing.Size(37, 15);
		this.label126.TabIndex = 67;
		this.label126.Text = "宽度";
		this.textBox50.Location = new System.Drawing.Point(306, 250);
		this.textBox50.Name = "textBox50";
		this.textBox50.Size = new System.Drawing.Size(61, 25);
		this.textBox50.TabIndex = 66;
		this.label137.AutoSize = true;
		this.label137.Location = new System.Drawing.Point(372, 253);
		this.label137.Name = "label137";
		this.label137.Size = new System.Drawing.Size(23, 15);
		this.label137.TabIndex = 63;
		this.label137.Text = "mm";
		this.label138.AutoSize = true;
		this.label138.Location = new System.Drawing.Point(227, 254);
		this.label138.Name = "label138";
		this.label138.Size = new System.Drawing.Size(23, 15);
		this.label138.TabIndex = 61;
		this.label138.Text = "mm";
		this.label139.AutoSize = true;
		this.label139.Location = new System.Drawing.Point(256, 255);
		this.label139.Name = "label139";
		this.label139.Size = new System.Drawing.Size(37, 15);
		this.label139.TabIndex = 65;
		this.label139.Text = "高度";
		this.label140.AutoSize = true;
		this.label140.Location = new System.Drawing.Point(120, 255);
		this.label140.Name = "label140";
		this.label140.Size = new System.Drawing.Size(37, 15);
		this.label140.TabIndex = 62;
		this.label140.Text = "位置";
		this.textBox51.Location = new System.Drawing.Point(161, 250);
		this.textBox51.Name = "textBox51";
		this.textBox51.Size = new System.Drawing.Size(61, 25);
		this.textBox51.TabIndex = 64;
		this.textBox37.Location = new System.Drawing.Point(451, 173);
		this.textBox37.Name = "textBox37";
		this.textBox37.Size = new System.Drawing.Size(61, 25);
		this.textBox37.TabIndex = 56;
		this.label72.AutoSize = true;
		this.label72.Location = new System.Drawing.Point(517, 178);
		this.label72.Name = "label72";
		this.label72.Size = new System.Drawing.Size(23, 15);
		this.label72.TabIndex = 53;
		this.label72.Text = "mm";
		this.checkBox10.AutoSize = true;
		this.checkBox10.Location = new System.Drawing.Point(6, 176);
		this.checkBox10.Name = "checkBox10";
		this.checkBox10.Size = new System.Drawing.Size(97, 19);
		this.checkBox10.TabIndex = 60;
		this.checkBox10.Text = "台阶5有效";
		this.checkBox10.UseVisualStyleBackColor = true;
		this.textBox39.Location = new System.Drawing.Point(451, 211);
		this.textBox39.Name = "textBox39";
		this.textBox39.Size = new System.Drawing.Size(61, 25);
		this.textBox39.TabIndex = 55;
		this.label73.AutoSize = true;
		this.label73.Location = new System.Drawing.Point(517, 216);
		this.label73.Name = "label73";
		this.label73.Size = new System.Drawing.Size(23, 15);
		this.label73.TabIndex = 52;
		this.label73.Text = "mm";
		this.checkBox13.AutoSize = true;
		this.checkBox13.Location = new System.Drawing.Point(6, 211);
		this.checkBox13.Name = "checkBox13";
		this.checkBox13.Size = new System.Drawing.Size(97, 19);
		this.checkBox13.TabIndex = 59;
		this.checkBox13.Text = "台阶6有效";
		this.checkBox13.UseVisualStyleBackColor = true;
		this.label75.AutoSize = true;
		this.label75.Location = new System.Drawing.Point(406, 216);
		this.label75.Name = "label75";
		this.label75.Size = new System.Drawing.Size(37, 15);
		this.label75.TabIndex = 51;
		this.label75.Text = "宽度";
		this.label76.AutoSize = true;
		this.label76.Location = new System.Drawing.Point(406, 177);
		this.label76.Name = "label76";
		this.label76.Size = new System.Drawing.Size(37, 15);
		this.label76.TabIndex = 50;
		this.label76.Text = "宽度";
		this.checkBox16.AutoSize = true;
		this.checkBox16.Location = new System.Drawing.Point(6, 141);
		this.checkBox16.Name = "checkBox16";
		this.checkBox16.Size = new System.Drawing.Size(97, 19);
		this.checkBox16.TabIndex = 58;
		this.checkBox16.Text = "台阶4有效";
		this.checkBox16.UseVisualStyleBackColor = true;
		this.textBox41.Location = new System.Drawing.Point(306, 211);
		this.textBox41.Name = "textBox41";
		this.textBox41.Size = new System.Drawing.Size(61, 25);
		this.textBox41.TabIndex = 47;
		this.label77.AutoSize = true;
		this.label77.Location = new System.Drawing.Point(372, 213);
		this.label77.Name = "label77";
		this.label77.Size = new System.Drawing.Size(23, 15);
		this.label77.TabIndex = 38;
		this.label77.Text = "mm";
		this.label78.AutoSize = true;
		this.label78.Location = new System.Drawing.Point(227, 215);
		this.label78.Name = "label78";
		this.label78.Size = new System.Drawing.Size(23, 15);
		this.label78.TabIndex = 32;
		this.label78.Text = "mm";
		this.label80.AutoSize = true;
		this.label80.Location = new System.Drawing.Point(256, 216);
		this.label80.Name = "label80";
		this.label80.Size = new System.Drawing.Size(37, 15);
		this.label80.TabIndex = 43;
		this.label80.Text = "高度";
		this.textBox42.Location = new System.Drawing.Point(451, 136);
		this.textBox42.Name = "textBox42";
		this.textBox42.Size = new System.Drawing.Size(61, 25);
		this.textBox42.TabIndex = 57;
		this.textBox43.Location = new System.Drawing.Point(306, 173);
		this.textBox43.Name = "textBox43";
		this.textBox43.Size = new System.Drawing.Size(61, 25);
		this.textBox43.TabIndex = 48;
		this.label83.AutoSize = true;
		this.label83.Location = new System.Drawing.Point(120, 216);
		this.label83.Name = "label83";
		this.label83.Size = new System.Drawing.Size(37, 15);
		this.label83.TabIndex = 34;
		this.label83.Text = "位置";
		this.label84.AutoSize = true;
		this.label84.Location = new System.Drawing.Point(372, 175);
		this.label84.Name = "label84";
		this.label84.Size = new System.Drawing.Size(23, 15);
		this.label84.TabIndex = 39;
		this.label84.Text = "mm";
		this.label85.AutoSize = true;
		this.label85.Location = new System.Drawing.Point(227, 175);
		this.label85.Name = "label85";
		this.label85.Size = new System.Drawing.Size(23, 15);
		this.label85.TabIndex = 33;
		this.label85.Text = "mm";
		this.label86.AutoSize = true;
		this.label86.Location = new System.Drawing.Point(256, 177);
		this.label86.Name = "label86";
		this.label86.Size = new System.Drawing.Size(37, 15);
		this.label86.TabIndex = 44;
		this.label86.Text = "高度";
		this.textBox44.Location = new System.Drawing.Point(161, 211);
		this.textBox44.Name = "textBox44";
		this.textBox44.Size = new System.Drawing.Size(61, 25);
		this.textBox44.TabIndex = 41;
		this.label87.AutoSize = true;
		this.label87.Location = new System.Drawing.Point(517, 139);
		this.label87.Name = "label87";
		this.label87.Size = new System.Drawing.Size(23, 15);
		this.label87.TabIndex = 54;
		this.label87.Text = "mm";
		this.label88.AutoSize = true;
		this.label88.Location = new System.Drawing.Point(406, 142);
		this.label88.Name = "label88";
		this.label88.Size = new System.Drawing.Size(37, 15);
		this.label88.TabIndex = 49;
		this.label88.Text = "宽度";
		this.label89.AutoSize = true;
		this.label89.Location = new System.Drawing.Point(120, 177);
		this.label89.Name = "label89";
		this.label89.Size = new System.Drawing.Size(37, 15);
		this.label89.TabIndex = 36;
		this.label89.Text = "位置";
		this.label90.AutoSize = true;
		this.label90.Location = new System.Drawing.Point(227, 139);
		this.label90.Name = "label90";
		this.label90.Size = new System.Drawing.Size(23, 15);
		this.label90.TabIndex = 31;
		this.label90.Text = "mm";
		this.textBox45.Location = new System.Drawing.Point(306, 136);
		this.textBox45.Name = "textBox45";
		this.textBox45.Size = new System.Drawing.Size(61, 25);
		this.textBox45.TabIndex = 46;
		this.label91.AutoSize = true;
		this.label91.Location = new System.Drawing.Point(120, 142);
		this.label91.Name = "label91";
		this.label91.Size = new System.Drawing.Size(37, 15);
		this.label91.TabIndex = 35;
		this.label91.Text = "位置";
		this.textBox46.Location = new System.Drawing.Point(161, 173);
		this.textBox46.Name = "textBox46";
		this.textBox46.Size = new System.Drawing.Size(61, 25);
		this.textBox46.TabIndex = 42;
		this.label95.AutoSize = true;
		this.label95.Location = new System.Drawing.Point(372, 139);
		this.label95.Name = "label95";
		this.label95.Size = new System.Drawing.Size(23, 15);
		this.label95.TabIndex = 37;
		this.label95.Text = "mm";
		this.label109.AutoSize = true;
		this.label109.Location = new System.Drawing.Point(256, 142);
		this.label109.Name = "label109";
		this.label109.Size = new System.Drawing.Size(37, 15);
		this.label109.TabIndex = 45;
		this.label109.Text = "高度";
		this.textBox48.Location = new System.Drawing.Point(161, 136);
		this.textBox48.Name = "textBox48";
		this.textBox48.Size = new System.Drawing.Size(61, 25);
		this.textBox48.TabIndex = 40;
		this.textBox7.Location = new System.Drawing.Point(453, 61);
		this.textBox7.Name = "textBox7";
		this.textBox7.Size = new System.Drawing.Size(61, 25);
		this.textBox7.TabIndex = 29;
		this.label12.AutoSize = true;
		this.label12.Location = new System.Drawing.Point(519, 66);
		this.label12.Name = "label12";
		this.label12.Size = new System.Drawing.Size(23, 15);
		this.label12.TabIndex = 28;
		this.label12.Text = "mm";
		this.checkBox5.AutoSize = true;
		this.checkBox5.Location = new System.Drawing.Point(8, 66);
		this.checkBox5.Name = "checkBox5";
		this.checkBox5.Size = new System.Drawing.Size(97, 19);
		this.checkBox5.TabIndex = 30;
		this.checkBox5.Text = "台阶2有效";
		this.checkBox5.UseVisualStyleBackColor = true;
		this.textBox59.Location = new System.Drawing.Point(453, 99);
		this.textBox59.Name = "textBox59";
		this.textBox59.Size = new System.Drawing.Size(61, 25);
		this.textBox59.TabIndex = 29;
		this.label98.AutoSize = true;
		this.label98.Location = new System.Drawing.Point(519, 105);
		this.label98.Name = "label98";
		this.label98.Size = new System.Drawing.Size(23, 15);
		this.label98.TabIndex = 28;
		this.label98.Text = "mm";
		this.checkBox6.AutoSize = true;
		this.checkBox6.Location = new System.Drawing.Point(8, 102);
		this.checkBox6.Name = "checkBox6";
		this.checkBox6.Size = new System.Drawing.Size(97, 19);
		this.checkBox6.TabIndex = 30;
		this.checkBox6.Text = "台阶3有效";
		this.checkBox6.UseVisualStyleBackColor = true;
		this.label99.AutoSize = true;
		this.label99.Location = new System.Drawing.Point(408, 104);
		this.label99.Name = "label99";
		this.label99.Size = new System.Drawing.Size(37, 15);
		this.label99.TabIndex = 27;
		this.label99.Text = "宽度";
		this.label55.AutoSize = true;
		this.label55.Location = new System.Drawing.Point(408, 65);
		this.label55.Name = "label55";
		this.label55.Size = new System.Drawing.Size(37, 15);
		this.label55.TabIndex = 27;
		this.label55.Text = "宽度";
		this.checkBox4.AutoSize = true;
		this.checkBox4.Location = new System.Drawing.Point(8, 31);
		this.checkBox4.Name = "checkBox4";
		this.checkBox4.Size = new System.Drawing.Size(97, 19);
		this.checkBox4.TabIndex = 30;
		this.checkBox4.Text = "台阶1有效";
		this.checkBox4.UseVisualStyleBackColor = true;
		this.textBox61.Location = new System.Drawing.Point(308, 99);
		this.textBox61.Name = "textBox61";
		this.textBox61.Size = new System.Drawing.Size(61, 25);
		this.textBox61.TabIndex = 23;
		this.label104.AutoSize = true;
		this.label104.Location = new System.Drawing.Point(374, 97);
		this.label104.Name = "label104";
		this.label104.Size = new System.Drawing.Size(23, 15);
		this.label104.TabIndex = 19;
		this.label104.Text = "mm";
		this.label101.AutoSize = true;
		this.label101.Location = new System.Drawing.Point(229, 103);
		this.label101.Name = "label101";
		this.label101.Size = new System.Drawing.Size(23, 15);
		this.label101.TabIndex = 16;
		this.label101.Text = "mm";
		this.label105.AutoSize = true;
		this.label105.Location = new System.Drawing.Point(258, 104);
		this.label105.Name = "label105";
		this.label105.Size = new System.Drawing.Size(37, 15);
		this.label105.TabIndex = 21;
		this.label105.Text = "高度";
		this.textBox38.Location = new System.Drawing.Point(453, 24);
		this.textBox38.Name = "textBox38";
		this.textBox38.Size = new System.Drawing.Size(61, 25);
		this.textBox38.TabIndex = 29;
		this.textBox40.Location = new System.Drawing.Point(308, 61);
		this.textBox40.Name = "textBox40";
		this.textBox40.Size = new System.Drawing.Size(61, 25);
		this.textBox40.TabIndex = 23;
		this.label103.AutoSize = true;
		this.label103.Location = new System.Drawing.Point(122, 104);
		this.label103.Name = "label103";
		this.label103.Size = new System.Drawing.Size(37, 15);
		this.label103.TabIndex = 18;
		this.label103.Text = "位置";
		this.label70.AutoSize = true;
		this.label70.Location = new System.Drawing.Point(374, 63);
		this.label70.Name = "label70";
		this.label70.Size = new System.Drawing.Size(23, 15);
		this.label70.TabIndex = 19;
		this.label70.Text = "mm";
		this.label61.AutoSize = true;
		this.label61.Location = new System.Drawing.Point(229, 63);
		this.label61.Name = "label61";
		this.label61.Size = new System.Drawing.Size(23, 15);
		this.label61.TabIndex = 16;
		this.label61.Text = "mm";
		this.label97.AutoSize = true;
		this.label97.Location = new System.Drawing.Point(258, 65);
		this.label97.Name = "label97";
		this.label97.Size = new System.Drawing.Size(37, 15);
		this.label97.TabIndex = 21;
		this.label97.Text = "高度";
		this.textBox62.Location = new System.Drawing.Point(163, 99);
		this.textBox62.Name = "textBox62";
		this.textBox62.Size = new System.Drawing.Size(61, 25);
		this.textBox62.TabIndex = 20;
		this.label64.AutoSize = true;
		this.label64.Location = new System.Drawing.Point(519, 27);
		this.label64.Name = "label64";
		this.label64.Size = new System.Drawing.Size(23, 15);
		this.label64.TabIndex = 28;
		this.label64.Text = "mm";
		this.label67.AutoSize = true;
		this.label67.Location = new System.Drawing.Point(408, 30);
		this.label67.Name = "label67";
		this.label67.Size = new System.Drawing.Size(37, 15);
		this.label67.TabIndex = 27;
		this.label67.Text = "宽度";
		this.label66.AutoSize = true;
		this.label66.Location = new System.Drawing.Point(122, 65);
		this.label66.Name = "label66";
		this.label66.Size = new System.Drawing.Size(37, 15);
		this.label66.TabIndex = 18;
		this.label66.Text = "位置";
		this.label79.AutoSize = true;
		this.label79.Location = new System.Drawing.Point(229, 27);
		this.label79.Name = "label79";
		this.label79.Size = new System.Drawing.Size(23, 15);
		this.label79.TabIndex = 16;
		this.label79.Text = "mm";
		this.textBox57.Location = new System.Drawing.Point(308, 24);
		this.textBox57.Name = "textBox57";
		this.textBox57.Size = new System.Drawing.Size(61, 25);
		this.textBox57.TabIndex = 23;
		this.label82.AutoSize = true;
		this.label82.Location = new System.Drawing.Point(122, 30);
		this.label82.Name = "label82";
		this.label82.Size = new System.Drawing.Size(37, 15);
		this.label82.TabIndex = 18;
		this.label82.Text = "位置";
		this.textBox56.Location = new System.Drawing.Point(163, 61);
		this.textBox56.Name = "textBox56";
		this.textBox56.Size = new System.Drawing.Size(61, 25);
		this.textBox56.TabIndex = 20;
		this.label93.AutoSize = true;
		this.label93.Location = new System.Drawing.Point(374, 27);
		this.label93.Name = "label93";
		this.label93.Size = new System.Drawing.Size(23, 15);
		this.label93.TabIndex = 19;
		this.label93.Text = "mm";
		this.label96.AutoSize = true;
		this.label96.Location = new System.Drawing.Point(258, 30);
		this.label96.Name = "label96";
		this.label96.Size = new System.Drawing.Size(37, 15);
		this.label96.TabIndex = 21;
		this.label96.Text = "高度";
		this.textBox58.Location = new System.Drawing.Point(163, 24);
		this.textBox58.Name = "textBox58";
		this.textBox58.Size = new System.Drawing.Size(61, 25);
		this.textBox58.TabIndex = 20;
		this.tabPage1.Controls.Add(this.button13);
		this.tabPage1.Controls.Add(this.groupBox4);
		this.tabPage1.Controls.Add(this.button2);
		this.tabPage1.Controls.Add(this.progressBar2);
		this.tabPage1.Controls.Add(this.textBox2);
		this.tabPage1.Controls.Add(this.button3);
		this.tabPage1.Controls.Add(this.groupBox18);
		this.tabPage1.Location = new System.Drawing.Point(4, 29);
		this.tabPage1.Name = "tabPage1";
		this.tabPage1.Size = new System.Drawing.Size(912, 767);
		this.tabPage1.TabIndex = 8;
		this.tabPage1.Text = "换色层数";
		this.tabPage1.UseVisualStyleBackColor = true;
		this.button13.BackColor = System.Drawing.Color.CornflowerBlue;
		this.button13.ForeColor = System.Drawing.Color.Red;
		this.button13.Location = new System.Drawing.Point(387, 669);
		this.button13.Name = "button13";
		this.button13.Size = new System.Drawing.Size(184, 32);
		this.button13.TabIndex = 58;
		this.button13.Text = "文件输出";
		this.button13.UseVisualStyleBackColor = false;
		this.button13.Click += new System.EventHandler(this.button12_Click);
		this.groupBox4.Controls.Add(this.textBox123);
		this.groupBox4.Controls.Add(this.label199);
		this.groupBox4.Controls.Add(this.label200);
		this.groupBox4.Controls.Add(this.textBox122);
		this.groupBox4.Controls.Add(this.label182);
		this.groupBox4.Controls.Add(this.textBox118);
		this.groupBox4.Controls.Add(this.label185);
		this.groupBox4.Controls.Add(this.checkBox2);
		this.groupBox4.Controls.Add(this.textBox119);
		this.groupBox4.Controls.Add(this.label186);
		this.groupBox4.Controls.Add(this.label187);
		this.groupBox4.Location = new System.Drawing.Point(384, 35);
		this.groupBox4.Name = "groupBox4";
		this.groupBox4.Size = new System.Drawing.Size(233, 349);
		this.groupBox4.TabIndex = 57;
		this.groupBox4.TabStop = false;
		this.textBox123.Location = new System.Drawing.Point(124, 56);
		this.textBox123.Name = "textBox123";
		this.textBox123.Size = new System.Drawing.Size(61, 25);
		this.textBox123.TabIndex = 38;
		this.label199.AutoSize = true;
		this.label199.Location = new System.Drawing.Point(200, 58);
		this.label199.Name = "label199";
		this.label199.Size = new System.Drawing.Size(23, 15);
		this.label199.TabIndex = 36;
		this.label199.Text = "ms";
		this.label200.AutoSize = true;
		this.label200.Location = new System.Drawing.Point(11, 62);
		this.label200.Name = "label200";
		this.label200.Size = new System.Drawing.Size(67, 15);
		this.label200.TabIndex = 37;
		this.label200.Text = "吐丝宽度";
		this.textBox122.Location = new System.Drawing.Point(123, 173);
		this.textBox122.Name = "textBox122";
		this.textBox122.Size = new System.Drawing.Size(61, 25);
		this.textBox122.TabIndex = 35;
		this.label182.AutoSize = true;
		this.label182.Location = new System.Drawing.Point(11, 179);
		this.label182.Name = "label182";
		this.label182.Size = new System.Drawing.Size(67, 15);
		this.label182.TabIndex = 34;
		this.label182.Text = "走线速度";
		this.textBox118.BackColor = System.Drawing.Color.Red;
		this.textBox118.Location = new System.Drawing.Point(124, 133);
		this.textBox118.Name = "textBox118";
		this.textBox118.Size = new System.Drawing.Size(61, 25);
		this.textBox118.TabIndex = 33;
		this.label185.AutoSize = true;
		this.label185.Location = new System.Drawing.Point(11, 139);
		this.label185.Name = "label185";
		this.label185.Size = new System.Drawing.Size(67, 15);
		this.label185.TabIndex = 31;
		this.label185.Text = "走线次数";
		this.checkBox2.AutoSize = true;
		this.checkBox2.Location = new System.Drawing.Point(15, 24);
		this.checkBox2.Name = "checkBox2";
		this.checkBox2.Size = new System.Drawing.Size(97, 19);
		this.checkBox2.TabIndex = 30;
		this.checkBox2.Text = "启用喷头2";
		this.checkBox2.UseVisualStyleBackColor = true;
		this.textBox119.BackColor = System.Drawing.Color.Red;
		this.textBox119.Location = new System.Drawing.Point(124, 94);
		this.textBox119.Name = "textBox119";
		this.textBox119.Size = new System.Drawing.Size(61, 25);
		this.textBox119.TabIndex = 29;
		this.label186.AutoSize = true;
		this.label186.Location = new System.Drawing.Point(200, 97);
		this.label186.Name = "label186";
		this.label186.Size = new System.Drawing.Size(23, 15);
		this.label186.TabIndex = 28;
		this.label186.Text = "mm";
		this.label187.AutoSize = true;
		this.label187.Location = new System.Drawing.Point(11, 98);
		this.label187.Name = "label187";
		this.label187.Size = new System.Drawing.Size(67, 15);
		this.label187.TabIndex = 27;
		this.label187.Text = "走线偏移";
		this.button2.BackColor = System.Drawing.Color.Yellow;
		this.button2.Location = new System.Drawing.Point(387, 617);
		this.button2.Name = "button2";
		this.button2.Size = new System.Drawing.Size(184, 32);
		this.button2.TabIndex = 55;
		this.button2.Text = "预览字边类型";
		this.button2.UseVisualStyleBackColor = false;
		this.button2.Click += new System.EventHandler(this.button1_Click);
		this.progressBar2.Location = new System.Drawing.Point(143, 578);
		this.progressBar2.Name = "progressBar2";
		this.progressBar2.Size = new System.Drawing.Size(215, 23);
		this.progressBar2.TabIndex = 54;
		this.textBox2.Location = new System.Drawing.Point(14, 617);
		this.textBox2.Multiline = true;
		this.textBox2.Name = "textBox2";
		this.textBox2.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this.textBox2.Size = new System.Drawing.Size(344, 84);
		this.textBox2.TabIndex = 53;
		this.button3.ForeColor = System.Drawing.Color.Red;
		this.button3.Location = new System.Drawing.Point(14, 568);
		this.button3.Name = "button3";
		this.button3.Size = new System.Drawing.Size(122, 43);
		this.button3.TabIndex = 52;
		this.button3.Text = "计算路径";
		this.button3.UseVisualStyleBackColor = true;
		this.button3.Click += new System.EventHandler(this.button48_Click);
		this.groupBox18.Controls.Add(this.textBox25);
		this.groupBox18.Controls.Add(this.textBox26);
		this.groupBox18.Controls.Add(this.textBox27);
		this.groupBox18.Controls.Add(this.textBox28);
		this.groupBox18.Controls.Add(this.textBox29);
		this.groupBox18.Controls.Add(this.textBox30);
		this.groupBox18.Controls.Add(this.textBox31);
		this.groupBox18.Controls.Add(this.label53);
		this.groupBox18.Controls.Add(this.label51);
		this.groupBox18.Controls.Add(this.label52);
		this.groupBox18.Controls.Add(this.label49);
		this.groupBox18.Controls.Add(this.label50);
		this.groupBox18.Controls.Add(this.label30);
		this.groupBox18.Controls.Add(this.textBox16);
		this.groupBox18.Controls.Add(this.label31);
		this.groupBox18.Controls.Add(this.label32);
		this.groupBox18.Controls.Add(this.label33);
		this.groupBox18.Controls.Add(this.label34);
		this.groupBox18.Controls.Add(this.textBox17);
		this.groupBox18.Controls.Add(this.label35);
		this.groupBox18.Controls.Add(this.label36);
		this.groupBox18.Controls.Add(this.textBox18);
		this.groupBox18.Controls.Add(this.textBox19);
		this.groupBox18.Controls.Add(this.label37);
		this.groupBox18.Controls.Add(this.label38);
		this.groupBox18.Controls.Add(this.label39);
		this.groupBox18.Controls.Add(this.label40);
		this.groupBox18.Controls.Add(this.textBox20);
		this.groupBox18.Controls.Add(this.textBox21);
		this.groupBox18.Controls.Add(this.label41);
		this.groupBox18.Controls.Add(this.label42);
		this.groupBox18.Controls.Add(this.label43);
		this.groupBox18.Controls.Add(this.label44);
		this.groupBox18.Controls.Add(this.textBox22);
		this.groupBox18.Controls.Add(this.textBox23);
		this.groupBox18.Controls.Add(this.label45);
		this.groupBox18.Controls.Add(this.label46);
		this.groupBox18.Controls.Add(this.label47);
		this.groupBox18.Controls.Add(this.label48);
		this.groupBox18.Controls.Add(this.textBox24);
		this.groupBox18.Location = new System.Drawing.Point(14, 35);
		this.groupBox18.Name = "groupBox18";
		this.groupBox18.Size = new System.Drawing.Size(356, 349);
		this.groupBox18.TabIndex = 36;
		this.groupBox18.TabStop = false;
		this.groupBox18.Text = "换色控制";
		this.textBox25.BackColor = System.Drawing.SystemColors.Window;
		this.textBox25.Location = new System.Drawing.Point(272, 310);
		this.textBox25.Name = "textBox25";
		this.textBox25.Size = new System.Drawing.Size(61, 25);
		this.textBox25.TabIndex = 47;
		this.textBox26.Location = new System.Drawing.Point(272, 271);
		this.textBox26.Name = "textBox26";
		this.textBox26.Size = new System.Drawing.Size(61, 25);
		this.textBox26.TabIndex = 46;
		this.textBox27.Location = new System.Drawing.Point(272, 76);
		this.textBox27.Name = "textBox27";
		this.textBox27.Size = new System.Drawing.Size(61, 25);
		this.textBox27.TabIndex = 41;
		this.textBox28.Location = new System.Drawing.Point(272, 232);
		this.textBox28.Name = "textBox28";
		this.textBox28.Size = new System.Drawing.Size(61, 25);
		this.textBox28.TabIndex = 45;
		this.textBox29.Location = new System.Drawing.Point(272, 115);
		this.textBox29.Name = "textBox29";
		this.textBox29.Size = new System.Drawing.Size(61, 25);
		this.textBox29.TabIndex = 42;
		this.textBox30.Location = new System.Drawing.Point(272, 193);
		this.textBox30.Name = "textBox30";
		this.textBox30.Size = new System.Drawing.Size(61, 25);
		this.textBox30.TabIndex = 44;
		this.textBox31.Location = new System.Drawing.Point(272, 154);
		this.textBox31.Name = "textBox31";
		this.textBox31.Size = new System.Drawing.Size(61, 25);
		this.textBox31.TabIndex = 43;
		this.label53.AutoSize = true;
		this.label53.Location = new System.Drawing.Point(207, 314);
		this.label53.Name = "label53";
		this.label53.Size = new System.Drawing.Size(52, 15);
		this.label53.TabIndex = 40;
		this.label53.Text = "挤出机";
		this.label51.AutoSize = true;
		this.label51.Location = new System.Drawing.Point(207, 236);
		this.label51.Name = "label51";
		this.label51.Size = new System.Drawing.Size(52, 15);
		this.label51.TabIndex = 38;
		this.label51.Text = "挤出机";
		this.label52.AutoSize = true;
		this.label52.Location = new System.Drawing.Point(207, 276);
		this.label52.Name = "label52";
		this.label52.Size = new System.Drawing.Size(52, 15);
		this.label52.TabIndex = 37;
		this.label52.Text = "挤出机";
		this.label49.AutoSize = true;
		this.label49.Location = new System.Drawing.Point(207, 159);
		this.label49.Name = "label49";
		this.label49.Size = new System.Drawing.Size(52, 15);
		this.label49.TabIndex = 36;
		this.label49.Text = "挤出机";
		this.label50.AutoSize = true;
		this.label50.Location = new System.Drawing.Point(207, 198);
		this.label50.Name = "label50";
		this.label50.Size = new System.Drawing.Size(52, 15);
		this.label50.TabIndex = 35;
		this.label50.Text = "挤出机";
		this.label30.AutoSize = true;
		this.label30.Location = new System.Drawing.Point(13, 317);
		this.label30.Name = "label30";
		this.label30.Size = new System.Drawing.Size(82, 15);
		this.label30.TabIndex = 9;
		this.label30.Text = "第一层层高";
		this.textBox16.Location = new System.Drawing.Point(105, 310);
		this.textBox16.Name = "textBox16";
		this.textBox16.Size = new System.Drawing.Size(61, 25);
		this.textBox16.TabIndex = 34;
		this.label31.AutoSize = true;
		this.label31.Location = new System.Drawing.Point(13, 36);
		this.label31.Name = "label31";
		this.label31.Size = new System.Drawing.Size(37, 15);
		this.label31.TabIndex = 6;
		this.label31.Text = "层数";
		this.label32.AutoSize = true;
		this.label32.Location = new System.Drawing.Point(207, 80);
		this.label32.Name = "label32";
		this.label32.Size = new System.Drawing.Size(52, 15);
		this.label32.TabIndex = 33;
		this.label32.Text = "挤出机";
		this.label33.AutoSize = true;
		this.label33.Location = new System.Drawing.Point(176, 317);
		this.label33.Name = "label33";
		this.label33.Size = new System.Drawing.Size(23, 15);
		this.label33.TabIndex = 7;
		this.label33.Text = "mm";
		this.label34.AutoSize = true;
		this.label34.Location = new System.Drawing.Point(195, 31);
		this.label34.Name = "label34";
		this.label34.Size = new System.Drawing.Size(67, 15);
		this.label34.TabIndex = 32;
		this.label34.Text = "换色偏移";
		this.textBox17.Location = new System.Drawing.Point(103, 30);
		this.textBox17.Name = "textBox17";
		this.textBox17.Size = new System.Drawing.Size(61, 25);
		this.textBox17.TabIndex = 8;
		this.label35.AutoSize = true;
		this.label35.Location = new System.Drawing.Point(13, 83);
		this.label35.Name = "label35";
		this.label35.Size = new System.Drawing.Size(82, 15);
		this.label35.TabIndex = 31;
		this.label35.Text = "第七层层高";
		this.label36.AutoSize = true;
		this.label36.Location = new System.Drawing.Point(333, 32);
		this.label36.Name = "label36";
		this.label36.Size = new System.Drawing.Size(23, 15);
		this.label36.TabIndex = 10;
		this.label36.Text = "mm";
		this.textBox18.BackColor = System.Drawing.Color.Red;
		this.textBox18.Location = new System.Drawing.Point(268, 27);
		this.textBox18.Name = "textBox18";
		this.textBox18.Size = new System.Drawing.Size(61, 25);
		this.textBox18.TabIndex = 11;
		this.textBox19.Location = new System.Drawing.Point(105, 271);
		this.textBox19.Name = "textBox19";
		this.textBox19.Size = new System.Drawing.Size(61, 25);
		this.textBox19.TabIndex = 29;
		this.label37.AutoSize = true;
		this.label37.Location = new System.Drawing.Point(207, 119);
		this.label37.Name = "label37";
		this.label37.Size = new System.Drawing.Size(52, 15);
		this.label37.TabIndex = 12;
		this.label37.Text = "挤出机";
		this.label38.AutoSize = true;
		this.label38.Location = new System.Drawing.Point(176, 277);
		this.label38.Name = "label38";
		this.label38.Size = new System.Drawing.Size(23, 15);
		this.label38.TabIndex = 28;
		this.label38.Text = "mm";
		this.label39.AutoSize = true;
		this.label39.Location = new System.Drawing.Point(176, 74);
		this.label39.Name = "label39";
		this.label39.Size = new System.Drawing.Size(23, 15);
		this.label39.TabIndex = 13;
		this.label39.Text = "mm";
		this.label40.AutoSize = true;
		this.label40.Location = new System.Drawing.Point(13, 278);
		this.label40.Name = "label40";
		this.label40.Size = new System.Drawing.Size(82, 15);
		this.label40.TabIndex = 27;
		this.label40.Text = "第二层层高";
		this.textBox20.Location = new System.Drawing.Point(105, 76);
		this.textBox20.Name = "textBox20";
		this.textBox20.Size = new System.Drawing.Size(61, 25);
		this.textBox20.TabIndex = 14;
		this.textBox21.Location = new System.Drawing.Point(105, 232);
		this.textBox21.Name = "textBox21";
		this.textBox21.Size = new System.Drawing.Size(61, 25);
		this.textBox21.TabIndex = 26;
		this.label41.AutoSize = true;
		this.label41.Location = new System.Drawing.Point(13, 122);
		this.label41.Name = "label41";
		this.label41.Size = new System.Drawing.Size(82, 15);
		this.label41.TabIndex = 15;
		this.label41.Text = "第六层层高";
		this.label42.AutoSize = true;
		this.label42.Location = new System.Drawing.Point(176, 238);
		this.label42.Name = "label42";
		this.label42.Size = new System.Drawing.Size(23, 15);
		this.label42.TabIndex = 25;
		this.label42.Text = "mm";
		this.label43.AutoSize = true;
		this.label43.Location = new System.Drawing.Point(176, 113);
		this.label43.Name = "label43";
		this.label43.Size = new System.Drawing.Size(23, 15);
		this.label43.TabIndex = 16;
		this.label43.Text = "mm";
		this.label44.AutoSize = true;
		this.label44.Location = new System.Drawing.Point(13, 239);
		this.label44.Name = "label44";
		this.label44.Size = new System.Drawing.Size(82, 15);
		this.label44.TabIndex = 24;
		this.label44.Text = "第三层层高";
		this.textBox22.Location = new System.Drawing.Point(105, 115);
		this.textBox22.Name = "textBox22";
		this.textBox22.Size = new System.Drawing.Size(61, 25);
		this.textBox22.TabIndex = 17;
		this.textBox23.Location = new System.Drawing.Point(105, 193);
		this.textBox23.Name = "textBox23";
		this.textBox23.Size = new System.Drawing.Size(61, 25);
		this.textBox23.TabIndex = 23;
		this.label45.AutoSize = true;
		this.label45.Location = new System.Drawing.Point(13, 161);
		this.label45.Name = "label45";
		this.label45.Size = new System.Drawing.Size(82, 15);
		this.label45.TabIndex = 18;
		this.label45.Text = "第五层层高";
		this.label46.AutoSize = true;
		this.label46.Location = new System.Drawing.Point(176, 195);
		this.label46.Name = "label46";
		this.label46.Size = new System.Drawing.Size(23, 15);
		this.label46.TabIndex = 22;
		this.label46.Text = "mm";
		this.label47.AutoSize = true;
		this.label47.Location = new System.Drawing.Point(176, 156);
		this.label47.Name = "label47";
		this.label47.Size = new System.Drawing.Size(23, 15);
		this.label47.TabIndex = 19;
		this.label47.Text = "mm";
		this.label48.AutoSize = true;
		this.label48.Location = new System.Drawing.Point(13, 200);
		this.label48.Name = "label48";
		this.label48.Size = new System.Drawing.Size(82, 15);
		this.label48.TabIndex = 21;
		this.label48.Text = "第四层层高";
		this.textBox24.Location = new System.Drawing.Point(105, 154);
		this.textBox24.Name = "textBox24";
		this.textBox24.Size = new System.Drawing.Size(61, 25);
		this.textBox24.TabIndex = 20;
		this.tabPage6.Controls.Add(this.groupBox6);
		this.tabPage6.Controls.Add(this.button12);
		this.tabPage6.Controls.Add(this.button20);
		this.tabPage6.Controls.Add(this.button1);
		this.tabPage6.Controls.Add(this.progressBar1);
		this.tabPage6.Controls.Add(this.textBox98);
		this.tabPage6.Controls.Add(this.button48);
		this.tabPage6.Controls.Add(this.groupBox17);
		this.tabPage6.Location = new System.Drawing.Point(4, 29);
		this.tabPage6.Name = "tabPage6";
		this.tabPage6.Padding = new System.Windows.Forms.Padding(3);
		this.tabPage6.Size = new System.Drawing.Size(912, 767);
		this.tabPage6.TabIndex = 0;
		this.tabPage6.Text = "字壳工艺";
		this.tabPage6.UseVisualStyleBackColor = true;
		this.groupBox6.Controls.Add(this.pictureBox1);
		this.groupBox6.Controls.Add(this.button18);
		this.groupBox6.Controls.Add(this.button16);
		this.groupBox6.Controls.Add(this.button17);
		this.groupBox6.Location = new System.Drawing.Point(14, 23);
		this.groupBox6.Name = "groupBox6";
		this.groupBox6.Size = new System.Drawing.Size(555, 132);
		this.groupBox6.TabIndex = 54;
		this.groupBox6.TabStop = false;
		this.groupBox6.Text = " 异形边选择";
		this.pictureBox1.Location = new System.Drawing.Point(16, 24);
		this.pictureBox1.Name = "pictureBox1";
		this.pictureBox1.Size = new System.Drawing.Size(107, 102);
		this.pictureBox1.TabIndex = 58;
		this.pictureBox1.TabStop = false;
		this.button18.BackColor = System.Drawing.Color.Plum;
		this.button18.Location = new System.Drawing.Point(431, 44);
		this.button18.Name = "button18";
		this.button18.Size = new System.Drawing.Size(110, 46);
		this.button18.TabIndex = 57;
		this.button18.Text = "删除";
		this.button18.UseVisualStyleBackColor = false;
		this.button18.Click += new System.EventHandler(this.button18_Click);
		this.button16.BackColor = System.Drawing.Color.Plum;
		this.button16.Location = new System.Drawing.Point(178, 44);
		this.button16.Name = "button16";
		this.button16.Size = new System.Drawing.Size(110, 46);
		this.button16.TabIndex = 55;
		this.button16.Text = "添加";
		this.button16.UseVisualStyleBackColor = false;
		this.button16.Click += new System.EventHandler(this.button16_Click);
		this.button17.BackColor = System.Drawing.Color.Plum;
		this.button17.Location = new System.Drawing.Point(305, 44);
		this.button17.Name = "button17";
		this.button17.Size = new System.Drawing.Size(110, 46);
		this.button17.TabIndex = 56;
		this.button17.Text = "选中";
		this.button17.UseVisualStyleBackColor = false;
		this.button17.Click += new System.EventHandler(this.button17_Click);
		this.button12.BackColor = System.Drawing.Color.CornflowerBlue;
		this.button12.Font = new System.Drawing.Font("宋体", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		this.button12.ForeColor = System.Drawing.Color.Red;
		this.button12.Location = new System.Drawing.Point(387, 669);
		this.button12.Name = "button12";
		this.button12.Size = new System.Drawing.Size(184, 32);
		this.button12.TabIndex = 53;
		this.button12.Text = "文件输出";
		this.button12.UseVisualStyleBackColor = false;
		this.button12.Click += new System.EventHandler(this.button12_Click);
		this.button20.Location = new System.Drawing.Point(478, 565);
		this.button20.Name = "button20";
		this.button20.Size = new System.Drawing.Size(90, 33);
		this.button20.TabIndex = 52;
		this.button20.Text = "导入dxf";
		this.button20.UseVisualStyleBackColor = true;
		this.button20.Click += new System.EventHandler(this.button20_Click);
		this.button1.BackColor = System.Drawing.Color.Yellow;
		this.button1.Location = new System.Drawing.Point(387, 617);
		this.button1.Name = "button1";
		this.button1.Size = new System.Drawing.Size(184, 32);
		this.button1.TabIndex = 51;
		this.button1.Text = "预览字边类型";
		this.button1.UseVisualStyleBackColor = false;
		this.button1.Click += new System.EventHandler(this.button1_Click);
		this.progressBar1.Location = new System.Drawing.Point(143, 578);
		this.progressBar1.Name = "progressBar1";
		this.progressBar1.Size = new System.Drawing.Size(215, 23);
		this.progressBar1.TabIndex = 50;
		this.textBox98.Location = new System.Drawing.Point(14, 617);
		this.textBox98.Multiline = true;
		this.textBox98.Name = "textBox98";
		this.textBox98.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this.textBox98.Size = new System.Drawing.Size(344, 84);
		this.textBox98.TabIndex = 49;
		this.button48.ForeColor = System.Drawing.Color.Red;
		this.button48.Location = new System.Drawing.Point(14, 568);
		this.button48.Name = "button48";
		this.button48.Size = new System.Drawing.Size(122, 43);
		this.button48.TabIndex = 36;
		this.button48.Text = "计算路径";
		this.button48.UseVisualStyleBackColor = true;
		this.button48.Click += new System.EventHandler(this.button48_Click);
		this.groupBox17.Controls.Add(this.textBox114);
		this.groupBox17.Controls.Add(this.label4);
		this.groupBox17.Controls.Add(this.label5);
		this.groupBox17.Controls.Add(this.textBox113);
		this.groupBox17.Controls.Add(this.label2);
		this.groupBox17.Controls.Add(this.label3);
		this.groupBox17.Controls.Add(this.textBox110);
		this.groupBox17.Controls.Add(this.textBox1);
		this.groupBox17.Controls.Add(this.label81);
		this.groupBox17.Controls.Add(this.label1);
		this.groupBox17.Controls.Add(this.label100);
		this.groupBox17.Controls.Add(this.comboBox2);
		this.groupBox17.Controls.Add(this.textBox112);
		this.groupBox17.Controls.Add(this.label62);
		this.groupBox17.Controls.Add(this.textBox78);
		this.groupBox17.Controls.Add(this.label74);
		this.groupBox17.Controls.Add(this.label136);
		this.groupBox17.Controls.Add(this.radioButton2);
		this.groupBox17.Controls.Add(this.radioButton1);
		this.groupBox17.Controls.Add(this.label14);
		this.groupBox17.Controls.Add(this.textBox15);
		this.groupBox17.Controls.Add(this.label11);
		this.groupBox17.Controls.Add(this.label28);
		this.groupBox17.Controls.Add(this.label10);
		this.groupBox17.Controls.Add(this.label29);
		this.groupBox17.Controls.Add(this.textBox6);
		this.groupBox17.Controls.Add(this.label27);
		this.groupBox17.Controls.Add(this.label13);
		this.groupBox17.Controls.Add(this.textBox8);
		this.groupBox17.Controls.Add(this.textBox11);
		this.groupBox17.Controls.Add(this.label18);
		this.groupBox17.Controls.Add(this.label19);
		this.groupBox17.Controls.Add(this.label17);
		this.groupBox17.Controls.Add(this.label20);
		this.groupBox17.Controls.Add(this.textBox10);
		this.groupBox17.Controls.Add(this.textBox12);
		this.groupBox17.Controls.Add(this.label16);
		this.groupBox17.Controls.Add(this.label21);
		this.groupBox17.Controls.Add(this.label15);
		this.groupBox17.Controls.Add(this.label22);
		this.groupBox17.Controls.Add(this.textBox9);
		this.groupBox17.Controls.Add(this.textBox13);
		this.groupBox17.Controls.Add(this.label26);
		this.groupBox17.Controls.Add(this.label23);
		this.groupBox17.Controls.Add(this.label25);
		this.groupBox17.Controls.Add(this.label24);
		this.groupBox17.Controls.Add(this.textBox14);
		this.groupBox17.Location = new System.Drawing.Point(14, 173);
		this.groupBox17.Name = "groupBox17";
		this.groupBox17.Size = new System.Drawing.Size(555, 344);
		this.groupBox17.TabIndex = 35;
		this.groupBox17.TabStop = false;
		this.groupBox17.Text = "字壳工艺";
		this.textBox114.BackColor = System.Drawing.Color.Red;
		this.textBox114.Location = new System.Drawing.Point(434, 183);
		this.textBox114.Name = "textBox114";
		this.textBox114.Size = new System.Drawing.Size(61, 25);
		this.textBox114.TabIndex = 63;
		this.label4.AutoSize = true;
		this.label4.Location = new System.Drawing.Point(502, 187);
		this.label4.Name = "label4";
		this.label4.Size = new System.Drawing.Size(23, 15);
		this.label4.TabIndex = 62;
		this.label4.Text = "mm";
		this.label5.AutoSize = true;
		this.label5.Location = new System.Drawing.Point(306, 189);
		this.label5.Name = "label5";
		this.label5.Size = new System.Drawing.Size(67, 15);
		this.label5.TabIndex = 61;
		this.label5.Text = "走线高度";
		this.textBox113.BackColor = System.Drawing.Color.Red;
		this.textBox113.Location = new System.Drawing.Point(434, 217);
		this.textBox113.Name = "textBox113";
		this.textBox113.Size = new System.Drawing.Size(61, 25);
		this.textBox113.TabIndex = 60;
		this.label2.AutoSize = true;
		this.label2.Location = new System.Drawing.Point(502, 222);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(23, 15);
		this.label2.TabIndex = 59;
		this.label2.Text = "mm";
		this.label3.AutoSize = true;
		this.label3.Location = new System.Drawing.Point(306, 223);
		this.label3.Name = "label3";
		this.label3.Size = new System.Drawing.Size(67, 15);
		this.label3.TabIndex = 58;
		this.label3.Text = "走线偏移";
		this.textBox110.BackColor = System.Drawing.Color.Red;
		this.textBox110.Location = new System.Drawing.Point(435, 284);
		this.textBox110.Name = "textBox110";
		this.textBox110.Size = new System.Drawing.Size(61, 25);
		this.textBox110.TabIndex = 57;
		this.textBox1.BackColor = System.Drawing.SystemColors.Window;
		this.textBox1.Location = new System.Drawing.Point(434, 150);
		this.textBox1.Name = "textBox1";
		this.textBox1.Size = new System.Drawing.Size(61, 25);
		this.textBox1.TabIndex = 41;
		this.label81.AutoSize = true;
		this.label81.Location = new System.Drawing.Point(503, 287);
		this.label81.Name = "label81";
		this.label81.Size = new System.Drawing.Size(23, 15);
		this.label81.TabIndex = 56;
		this.label81.Text = "mm";
		this.label1.AutoSize = true;
		this.label1.ForeColor = System.Drawing.SystemColors.ControlText;
		this.label1.Location = new System.Drawing.Point(26, 61);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(67, 15);
		this.label1.TabIndex = 40;
		this.label1.Text = "字边类型";
		this.label100.AutoSize = true;
		this.label100.Location = new System.Drawing.Point(307, 290);
		this.label100.Name = "label100";
		this.label100.Size = new System.Drawing.Size(97, 15);
		this.label100.TabIndex = 55;
		this.label100.Text = "字芯斜边宽度";
		this.comboBox2.FormattingEnabled = true;
		this.comboBox2.Location = new System.Drawing.Point(129, 57);
		this.comboBox2.Name = "comboBox2";
		this.comboBox2.Size = new System.Drawing.Size(121, 23);
		this.comboBox2.TabIndex = 39;
		this.comboBox2.Text = "直边";
		this.comboBox2.SelectedIndexChanged += new System.EventHandler(this.comboBox2_SelectedIndexChanged);
		this.textBox112.BackColor = System.Drawing.Color.Red;
		this.textBox112.Location = new System.Drawing.Point(434, 251);
		this.textBox112.Name = "textBox112";
		this.textBox112.Size = new System.Drawing.Size(61, 25);
		this.textBox112.TabIndex = 54;
		this.label62.AutoSize = true;
		this.label62.Location = new System.Drawing.Point(502, 255);
		this.label62.Name = "label62";
		this.label62.Size = new System.Drawing.Size(23, 15);
		this.label62.TabIndex = 53;
		this.label62.Text = "mm";
		this.textBox78.BackColor = System.Drawing.SystemColors.Window;
		this.textBox78.Location = new System.Drawing.Point(154, 285);
		this.textBox78.Name = "textBox78";
		this.textBox78.Size = new System.Drawing.Size(61, 25);
		this.textBox78.TabIndex = 38;
		this.label74.AutoSize = true;
		this.label74.Location = new System.Drawing.Point(306, 257);
		this.label74.Name = "label74";
		this.label74.Size = new System.Drawing.Size(67, 15);
		this.label74.TabIndex = 52;
		this.label74.Text = "字芯高度";
		this.label136.AutoSize = true;
		this.label136.Location = new System.Drawing.Point(26, 291);
		this.label136.Name = "label136";
		this.label136.Size = new System.Drawing.Size(97, 15);
		this.label136.TabIndex = 37;
		this.label136.Text = "预打边线次数";
		this.radioButton2.AutoSize = true;
		this.radioButton2.Location = new System.Drawing.Point(161, 24);
		this.radioButton2.Name = "radioButton2";
		this.radioButton2.Size = new System.Drawing.Size(88, 19);
		this.radioButton2.TabIndex = 36;
		this.radioButton2.TabStop = true;
		this.radioButton2.Text = "正常打印";
		this.radioButton2.UseVisualStyleBackColor = true;
		this.radioButton1.AutoSize = true;
		this.radioButton1.Location = new System.Drawing.Point(21, 24);
		this.radioButton1.Name = "radioButton1";
		this.radioButton1.Size = new System.Drawing.Size(88, 19);
		this.radioButton1.TabIndex = 35;
		this.radioButton1.TabStop = true;
		this.radioButton1.Text = "镜像打印";
		this.radioButton1.UseVisualStyleBackColor = true;
		this.label14.AutoSize = true;
		this.label14.Location = new System.Drawing.Point(25, 128);
		this.label14.Name = "label14";
		this.label14.Size = new System.Drawing.Size(67, 15);
		this.label14.TabIndex = 9;
		this.label14.Text = "斜边宽度";
		this.textBox15.BackColor = System.Drawing.Color.Red;
		this.textBox15.Location = new System.Drawing.Point(434, 117);
		this.textBox15.Name = "textBox15";
		this.textBox15.Size = new System.Drawing.Size(61, 25);
		this.textBox15.TabIndex = 34;
		this.label11.AutoSize = true;
		this.label11.Location = new System.Drawing.Point(25, 97);
		this.label11.Name = "label11";
		this.label11.Size = new System.Drawing.Size(67, 15);
		this.label11.TabIndex = 6;
		this.label11.Text = "字壳高度";
		this.label28.AutoSize = true;
		this.label28.Location = new System.Drawing.Point(502, 123);
		this.label28.Name = "label28";
		this.label28.Size = new System.Drawing.Size(23, 15);
		this.label28.TabIndex = 33;
		this.label28.Text = "mm";
		this.label10.AutoSize = true;
		this.label10.Location = new System.Drawing.Point(221, 97);
		this.label10.Name = "label10";
		this.label10.Size = new System.Drawing.Size(23, 15);
		this.label10.TabIndex = 7;
		this.label10.Text = "mm";
		this.label29.AutoSize = true;
		this.label29.Location = new System.Drawing.Point(306, 123);
		this.label29.Name = "label29";
		this.label29.Size = new System.Drawing.Size(67, 15);
		this.label29.TabIndex = 32;
		this.label29.Text = "壁厚补偿";
		this.textBox6.Location = new System.Drawing.Point(153, 91);
		this.textBox6.Name = "textBox6";
		this.textBox6.Size = new System.Drawing.Size(61, 25);
		this.textBox6.TabIndex = 8;
		this.label27.AutoSize = true;
		this.label27.Location = new System.Drawing.Point(306, 155);
		this.label27.Name = "label27";
		this.label27.Size = new System.Drawing.Size(67, 15);
		this.label27.TabIndex = 31;
		this.label27.Text = "走线次数";
		this.label13.AutoSize = true;
		this.label13.Location = new System.Drawing.Point(221, 125);
		this.label13.Name = "label13";
		this.label13.Size = new System.Drawing.Size(23, 15);
		this.label13.TabIndex = 10;
		this.label13.Text = "mm";
		this.textBox8.Location = new System.Drawing.Point(153, 122);
		this.textBox8.Name = "textBox8";
		this.textBox8.Size = new System.Drawing.Size(61, 25);
		this.textBox8.TabIndex = 11;
		this.textBox11.Location = new System.Drawing.Point(434, 84);
		this.textBox11.Name = "textBox11";
		this.textBox11.Size = new System.Drawing.Size(61, 25);
		this.textBox11.TabIndex = 29;
		this.label18.AutoSize = true;
		this.label18.Location = new System.Drawing.Point(25, 163);
		this.label18.Name = "label18";
		this.label18.Size = new System.Drawing.Size(67, 15);
		this.label18.TabIndex = 12;
		this.label18.Text = "面板厚度";
		this.label19.AutoSize = true;
		this.label19.Location = new System.Drawing.Point(502, 87);
		this.label19.Name = "label19";
		this.label19.Size = new System.Drawing.Size(23, 15);
		this.label19.TabIndex = 28;
		this.label19.Text = "mm";
		this.label17.AutoSize = true;
		this.label17.Location = new System.Drawing.Point(221, 160);
		this.label17.Name = "label17";
		this.label17.Size = new System.Drawing.Size(23, 15);
		this.label17.TabIndex = 13;
		this.label17.Text = "mm";
		this.label20.AutoSize = true;
		this.label20.Location = new System.Drawing.Point(309, 90);
		this.label20.Name = "label20";
		this.label20.Size = new System.Drawing.Size(37, 15);
		this.label20.TabIndex = 27;
		this.label20.Text = "壁厚";
		this.textBox10.Location = new System.Drawing.Point(153, 157);
		this.textBox10.Name = "textBox10";
		this.textBox10.Size = new System.Drawing.Size(61, 25);
		this.textBox10.TabIndex = 14;
		this.textBox12.BackColor = System.Drawing.Color.Red;
		this.textBox12.Location = new System.Drawing.Point(434, 51);
		this.textBox12.Name = "textBox12";
		this.textBox12.Size = new System.Drawing.Size(61, 25);
		this.textBox12.TabIndex = 26;
		this.label16.AutoSize = true;
		this.label16.Location = new System.Drawing.Point(25, 194);
		this.label16.Name = "label16";
		this.label16.Size = new System.Drawing.Size(67, 15);
		this.label16.TabIndex = 15;
		this.label16.Text = "底板厚度";
		this.label21.AutoSize = true;
		this.label21.Location = new System.Drawing.Point(502, 54);
		this.label21.Name = "label21";
		this.label21.Size = new System.Drawing.Size(23, 15);
		this.label21.TabIndex = 25;
		this.label21.Text = "mm";
		this.label15.AutoSize = true;
		this.label15.Location = new System.Drawing.Point(221, 191);
		this.label15.Name = "label15";
		this.label15.Size = new System.Drawing.Size(23, 15);
		this.label15.TabIndex = 16;
		this.label15.Text = "mm";
		this.label22.AutoSize = true;
		this.label22.Location = new System.Drawing.Point(306, 57);
		this.label22.Name = "label22";
		this.label22.Size = new System.Drawing.Size(82, 15);
		this.label22.TabIndex = 24;
		this.label22.Text = "雕刻刀刃宽";
		this.textBox9.Location = new System.Drawing.Point(153, 188);
		this.textBox9.Name = "textBox9";
		this.textBox9.Size = new System.Drawing.Size(61, 25);
		this.textBox9.TabIndex = 17;
		this.textBox13.BackColor = System.Drawing.Color.Red;
		this.textBox13.Location = new System.Drawing.Point(153, 254);
		this.textBox13.Name = "textBox13";
		this.textBox13.Size = new System.Drawing.Size(61, 25);
		this.textBox13.TabIndex = 23;
		this.label26.AutoSize = true;
		this.label26.Location = new System.Drawing.Point(25, 229);
		this.label26.Name = "label26";
		this.label26.Size = new System.Drawing.Size(37, 15);
		this.label26.TabIndex = 18;
		this.label26.Text = "层高";
		this.label23.AutoSize = true;
		this.label23.Location = new System.Drawing.Point(221, 257);
		this.label23.Name = "label23";
		this.label23.Size = new System.Drawing.Size(23, 15);
		this.label23.TabIndex = 22;
		this.label23.Text = "mm";
		this.label25.AutoSize = true;
		this.label25.Location = new System.Drawing.Point(221, 226);
		this.label25.Name = "label25";
		this.label25.Size = new System.Drawing.Size(23, 15);
		this.label25.TabIndex = 19;
		this.label25.Text = "mm";
		this.label24.AutoSize = true;
		this.label24.Location = new System.Drawing.Point(25, 260);
		this.label24.Name = "label24";
		this.label24.Size = new System.Drawing.Size(97, 15);
		this.label24.TabIndex = 21;
		this.label24.Text = "预打边线偏移";
		this.textBox14.BackColor = System.Drawing.Color.Red;
		this.textBox14.Location = new System.Drawing.Point(153, 223);
		this.textBox14.Name = "textBox14";
		this.textBox14.Size = new System.Drawing.Size(61, 25);
		this.textBox14.TabIndex = 20;
		this.tabControl3.Controls.Add(this.tabPage6);
		this.tabControl3.Controls.Add(this.tabPage1);
		this.tabControl3.Controls.Add(this.tabPage8);
		this.tabControl3.Controls.Add(this.tabPage9);
		this.tabControl3.Controls.Add(this.tabPage2);
		this.tabControl3.Controls.Add(this.tabPage10);
		this.tabControl3.Controls.Add(this.tabPage12);
		this.tabControl3.Controls.Add(this.tabPage3);
		this.tabControl3.Dock = System.Windows.Forms.DockStyle.Fill;
		this.tabControl3.ItemSize = new System.Drawing.Size(120, 25);
		this.tabControl3.Location = new System.Drawing.Point(0, 0);
		this.tabControl3.Multiline = true;
		this.tabControl3.Name = "tabControl3";
		this.tabControl3.Padding = new System.Drawing.Point(8, 4);
		this.tabControl3.SelectedIndex = 0;
		this.tabControl3.Size = new System.Drawing.Size(920, 800);
		this.tabControl3.TabIndex = 4;
		this.tabControl3.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.tabControl3_DrawItem);
		this.tabControl3.SelectedIndexChanged += new System.EventHandler(this.tabControl3_SelectedIndexChanged);
		this.tabPage3.Controls.Add(this.button26);
		this.tabPage3.Controls.Add(this.button27);
		this.tabPage3.Controls.Add(this.progressBar7);
		this.tabPage3.Controls.Add(this.textBox79);
		this.tabPage3.Controls.Add(this.button28);
		this.tabPage3.Controls.Add(this.groupBox12);
		this.tabPage3.Controls.Add(this.groupBox8);
		this.tabPage3.Location = new System.Drawing.Point(4, 29);
		this.tabPage3.Name = "tabPage3";
		this.tabPage3.Size = new System.Drawing.Size(912, 767);
		this.tabPage3.TabIndex = 10;
		this.tabPage3.Text = "生成底板";
		this.tabPage3.UseVisualStyleBackColor = true;
		this.button26.BackColor = System.Drawing.Color.CornflowerBlue;
		this.button26.ForeColor = System.Drawing.Color.Red;
		this.button26.Location = new System.Drawing.Point(387, 669);
		this.button26.Name = "button26";
		this.button26.Size = new System.Drawing.Size(184, 32);
		this.button26.TabIndex = 81;
		this.button26.Text = "文件输出";
		this.button26.UseVisualStyleBackColor = false;
		this.button26.Click += new System.EventHandler(this.button12_Click);
		this.button27.BackColor = System.Drawing.Color.Yellow;
		this.button27.Location = new System.Drawing.Point(387, 617);
		this.button27.Name = "button27";
		this.button27.Size = new System.Drawing.Size(184, 32);
		this.button27.TabIndex = 80;
		this.button27.Text = "预览字边类型";
		this.button27.UseVisualStyleBackColor = false;
		this.button27.Click += new System.EventHandler(this.button1_Click);
		this.progressBar7.Location = new System.Drawing.Point(143, 578);
		this.progressBar7.Name = "progressBar7";
		this.progressBar7.Size = new System.Drawing.Size(215, 23);
		this.progressBar7.TabIndex = 79;
		this.textBox79.Location = new System.Drawing.Point(14, 617);
		this.textBox79.Multiline = true;
		this.textBox79.Name = "textBox79";
		this.textBox79.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this.textBox79.Size = new System.Drawing.Size(344, 84);
		this.textBox79.TabIndex = 78;
		this.button28.ForeColor = System.Drawing.Color.Red;
		this.button28.Location = new System.Drawing.Point(14, 568);
		this.button28.Name = "button28";
		this.button28.Size = new System.Drawing.Size(122, 43);
		this.button28.TabIndex = 77;
		this.button28.Text = "计算路径";
		this.button28.UseVisualStyleBackColor = true;
		this.button28.Click += new System.EventHandler(this.button48_Click);
		this.groupBox12.Controls.Add(this.textBox73);
		this.groupBox12.Controls.Add(this.radioButton12);
		this.groupBox12.Controls.Add(this.button19);
		this.groupBox12.Controls.Add(this.checkBox20);
		this.groupBox12.Controls.Add(this.textBox54);
		this.groupBox12.Controls.Add(this.label154);
		this.groupBox12.Controls.Add(this.radioButton11);
		this.groupBox12.Controls.Add(this.label148);
		this.groupBox12.Location = new System.Drawing.Point(12, 182);
		this.groupBox12.Name = "groupBox12";
		this.groupBox12.Size = new System.Drawing.Size(507, 131);
		this.groupBox12.TabIndex = 76;
		this.groupBox12.TabStop = false;
		this.textBox73.Location = new System.Drawing.Point(386, 36);
		this.textBox73.Name = "textBox73";
		this.textBox73.Size = new System.Drawing.Size(61, 25);
		this.textBox73.TabIndex = 69;
		this.radioButton12.AutoSize = true;
		this.radioButton12.Location = new System.Drawing.Point(209, 42);
		this.radioButton12.Name = "radioButton12";
		this.radioButton12.Size = new System.Drawing.Size(58, 19);
		this.radioButton12.TabIndex = 72;
		this.radioButton12.Text = "外扩";
		this.radioButton12.UseVisualStyleBackColor = true;
		this.radioButton12.Visible = false;
		this.button19.Location = new System.Drawing.Point(397, 79);
		this.button19.Name = "button19";
		this.button19.Size = new System.Drawing.Size(85, 25);
		this.button19.TabIndex = 74;
		this.button19.Text = "另存为";
		this.button19.UseVisualStyleBackColor = true;
		this.button19.Click += new System.EventHandler(this.button19_Click);
		this.checkBox20.AutoSize = true;
		this.checkBox20.Location = new System.Drawing.Point(13, 42);
		this.checkBox20.Name = "checkBox20";
		this.checkBox20.Size = new System.Drawing.Size(89, 19);
		this.checkBox20.TabIndex = 70;
		this.checkBox20.Text = "生成面板";
		this.checkBox20.UseVisualStyleBackColor = true;
		this.textBox54.Location = new System.Drawing.Point(13, 79);
		this.textBox54.Name = "textBox54";
		this.textBox54.Size = new System.Drawing.Size(378, 25);
		this.textBox54.TabIndex = 73;
		this.label154.AutoSize = true;
		this.label154.Location = new System.Drawing.Point(455, 39);
		this.label154.Name = "label154";
		this.label154.Size = new System.Drawing.Size(23, 15);
		this.label154.TabIndex = 68;
		this.label154.Text = "mm";
		this.radioButton11.AutoSize = true;
		this.radioButton11.Location = new System.Drawing.Point(135, 42);
		this.radioButton11.Name = "radioButton11";
		this.radioButton11.Size = new System.Drawing.Size(58, 19);
		this.radioButton11.TabIndex = 71;
		this.radioButton11.Text = "内嵌";
		this.radioButton11.UseVisualStyleBackColor = true;
		this.radioButton11.Visible = false;
		this.label148.AutoSize = true;
		this.label148.Location = new System.Drawing.Point(294, 42);
		this.label148.Name = "label148";
		this.label148.Size = new System.Drawing.Size(67, 15);
		this.label148.TabIndex = 67;
		this.label148.Text = "对齐补偿";
		this.groupBox8.Controls.Add(this.button50);
		this.groupBox8.Controls.Add(this.radioButton6);
		this.groupBox8.Controls.Add(this.checkBox19);
		this.groupBox8.Controls.Add(this.label146);
		this.groupBox8.Controls.Add(this.textBox52);
		this.groupBox8.Controls.Add(this.label142);
		this.groupBox8.Controls.Add(this.radioButton5);
		this.groupBox8.Controls.Add(this.textBox53);
		this.groupBox8.Location = new System.Drawing.Point(12, 35);
		this.groupBox8.Name = "groupBox8";
		this.groupBox8.Size = new System.Drawing.Size(507, 131);
		this.groupBox8.TabIndex = 75;
		this.groupBox8.TabStop = false;
		this.button50.Location = new System.Drawing.Point(397, 78);
		this.button50.Name = "button50";
		this.button50.Size = new System.Drawing.Size(85, 25);
		this.button50.TabIndex = 66;
		this.button50.Text = "另存为";
		this.button50.UseVisualStyleBackColor = true;
		this.button50.Click += new System.EventHandler(this.button50_Click);
		this.radioButton6.AutoSize = true;
		this.radioButton6.Location = new System.Drawing.Point(209, 41);
		this.radioButton6.Name = "radioButton6";
		this.radioButton6.Size = new System.Drawing.Size(58, 19);
		this.radioButton6.TabIndex = 64;
		this.radioButton6.Text = "外扩";
		this.radioButton6.UseVisualStyleBackColor = true;
		this.radioButton6.Visible = false;
		this.checkBox19.AutoSize = true;
		this.checkBox19.Location = new System.Drawing.Point(13, 41);
		this.checkBox19.Name = "checkBox19";
		this.checkBox19.Size = new System.Drawing.Size(89, 19);
		this.checkBox19.TabIndex = 62;
		this.checkBox19.Text = "生成底板";
		this.checkBox19.UseVisualStyleBackColor = true;
		this.label146.AutoSize = true;
		this.label146.Location = new System.Drawing.Point(455, 38);
		this.label146.Name = "label146";
		this.label146.Size = new System.Drawing.Size(23, 15);
		this.label146.TabIndex = 60;
		this.label146.Text = "mm";
		this.textBox52.Location = new System.Drawing.Point(386, 35);
		this.textBox52.Name = "textBox52";
		this.textBox52.Size = new System.Drawing.Size(61, 25);
		this.textBox52.TabIndex = 61;
		this.label142.AutoSize = true;
		this.label142.Location = new System.Drawing.Point(294, 41);
		this.label142.Name = "label142";
		this.label142.Size = new System.Drawing.Size(67, 15);
		this.label142.TabIndex = 59;
		this.label142.Text = "对齐补偿";
		this.radioButton5.AutoSize = true;
		this.radioButton5.Location = new System.Drawing.Point(135, 41);
		this.radioButton5.Name = "radioButton5";
		this.radioButton5.Size = new System.Drawing.Size(58, 19);
		this.radioButton5.TabIndex = 63;
		this.radioButton5.Text = "内嵌";
		this.radioButton5.UseVisualStyleBackColor = true;
		this.radioButton5.Visible = false;
		this.textBox53.Location = new System.Drawing.Point(13, 78);
		this.textBox53.Name = "textBox53";
		this.textBox53.Size = new System.Drawing.Size(378, 25);
		this.textBox53.TabIndex = 65;
		this.comboBox5.FormattingEnabled = true;
		this.comboBox5.Location = new System.Drawing.Point(149, 72);
		this.comboBox5.Name = "comboBox5";
		this.comboBox5.Size = new System.Drawing.Size(94, 23);
		this.comboBox5.TabIndex = 78;
		this.comboBox5.Text = "无";
		this.comboBox6.FormattingEnabled = true;
		this.comboBox6.Location = new System.Drawing.Point(149, 71);
		this.comboBox6.Name = "comboBox6";
		this.comboBox6.Size = new System.Drawing.Size(94, 23);
		this.comboBox6.TabIndex = 79;
		this.comboBox6.Text = "无";
		base.AutoScaleDimensions = new System.Drawing.SizeF(8f, 15f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.Controls.Add(this.tabControl3);
		base.Name = "OutKF";
		base.Size = new System.Drawing.Size(920, 800);
		this.tabPage12.ResumeLayout(false);
		this.tabPage12.PerformLayout();
		this.groupBox13.ResumeLayout(false);
		this.groupBox13.PerformLayout();
		this.groupBox3.ResumeLayout(false);
		this.groupBox3.PerformLayout();
		this.groupBox2.ResumeLayout(false);
		this.groupBox2.PerformLayout();
		this.groupBox29.ResumeLayout(false);
		this.groupBox29.PerformLayout();
		this.tabPage10.ResumeLayout(false);
		this.tabPage10.PerformLayout();
		this.groupBox5.ResumeLayout(false);
		this.groupBox5.PerformLayout();
		this.groupBox1.ResumeLayout(false);
		this.groupBox1.PerformLayout();
		this.tabPage2.ResumeLayout(false);
		this.tabPage2.PerformLayout();
		this.groupBox27.ResumeLayout(false);
		this.groupBox27.PerformLayout();
		this.tabPage9.ResumeLayout(false);
		this.tabPage9.PerformLayout();
		this.groupBox25.ResumeLayout(false);
		this.groupBox25.PerformLayout();
		this.tabPage8.ResumeLayout(false);
		this.tabPage8.PerformLayout();
		this.groupBox24.ResumeLayout(false);
		this.groupBox24.PerformLayout();
		this.groupBox21.ResumeLayout(false);
		this.groupBox21.PerformLayout();
		this.tabPage1.ResumeLayout(false);
		this.tabPage1.PerformLayout();
		this.groupBox4.ResumeLayout(false);
		this.groupBox4.PerformLayout();
		this.groupBox18.ResumeLayout(false);
		this.groupBox18.PerformLayout();
		this.tabPage6.ResumeLayout(false);
		this.tabPage6.PerformLayout();
		this.groupBox6.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.pictureBox1).EndInit();
		this.groupBox17.ResumeLayout(false);
		this.groupBox17.PerformLayout();
		this.tabControl3.ResumeLayout(false);
		this.tabPage3.ResumeLayout(false);
		this.tabPage3.PerformLayout();
		this.groupBox12.ResumeLayout(false);
		this.groupBox12.PerformLayout();
		this.groupBox8.ResumeLayout(false);
		this.groupBox8.PerformLayout();
		base.ResumeLayout(false);
	}
}
