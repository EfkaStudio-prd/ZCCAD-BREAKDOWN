using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using DevComponents.DotNetBar.Controls;

namespace ParaMeter;

public class UserControlPara : UserControl
{
	public const int USER = 1024;

	public const int PTotal = 14;

	public const int WM_PARATEST = 1325;

	public const int WM_SAVE = 1326;

	private IntPtr m_ᜀ;

	public int mLanguage;

	private IniFile m_ᜁ;

	public int TotalInputCount;

	private string[] m_ᜂ;

	private string[] m_ᜃ;

	private string[] m_ᜄ;

	private string[] m_ᜅ;

	private string[] m_ᜆ;

	private string[] m_ᜇ;

	private string[] m_ᜈ;

	private double[] m_ᜉ;

	private double[] m_ᜊ;

	private double[] m_ᜋ;

	private double[] m_ᜌ;

	private double[] m_ᜍ;

	private double[] m_ᜎ;

	private double[] m_ᜏ;

	private IContainer m_ᜐ;

	private LabelX m_ᜑ;

	private LabelX m__1712;

	private LabelX m__1713;

	private LabelX m__1714;

	private LabelX m__1715;

	private TabControl m__1716;

	private TabControlPanel m__1717;

	private TextBoxX m__1718;

	private LabelX m__1719;

	private LabelX m__171A;

	private TextBoxX m__171B;

	private LabelX m__171C;

	private LabelX m__171D;

	private TextBoxX m__171E;

	private LabelX m_ᜟ;

	private LabelX m_ᜠ;

	private TextBoxX m_ᜡ;

	private LabelX m_ᜢ;

	private TextBoxX m_ᜣ;

	private LabelX m_ᜤ;

	private LabelX m_ᜥ;

	private TextBoxX m_ᜦ;

	private LabelX m_ᜧ;

	private LabelX m_ᜨ;

	private LabelX m_ᜩ;

	private LabelX m_ᜪ;

	private LabelX m_ᜫ;

	private LabelX m_ᜬ;

	private LabelX m_ᜭ;

	private LabelX m_ᜮ;

	private LabelX m_ᜯ;

	private LabelX m_ᜰ;

	private LabelX m_ᜱ;

	private TextBoxX m__1732;

	private LabelX m__1733;

	private LabelX m__1734;

	private TextBoxX m__1735;

	private LabelX m__1736;

	private TextBoxX m__1737;

	private LabelX m__1738;

	private LabelX m__1739;

	private TextBoxX m__173A;

	private LabelX m__173B;

	private ButtonX m__173C;

	private TextBoxX m__173D;

	private LabelX m__173E;

	private TextBoxX m__173F;

	private LabelX m_ᝀ;

	private TextBoxX m_ᝁ;

	private LabelX m_ᝂ;

	private TextBoxX m_ᝃ;

	private LabelX m_ᝄ;

	private TextBoxX m_ᝅ;

	private LabelX m_ᝆ;

	private TextBoxX m_ᝇ;

	private LabelX m_ᝈ;

	private TextBoxX m_ᝉ;

	private LabelX m_ᝊ;

	private TextBoxX m_ᝋ;

	private LabelX m_ᝌ;

	private LabelX m_ᝍ;

	private TextBoxX m_ᝎ;

	private LabelX m_ᝏ;

	private LabelX m_ᝐ;

	private TextBoxX m_ᝑ;

	private LabelX m__1752;

	private LabelX m__1753;

	private TextBoxX m__1754;

	private LabelX m__1755;

	private LabelX m__1756;

	private TextBoxX m__1757;

	private LabelX m__1758;

	private LabelX m__1759;

	private TextBoxX _175A;

	private LabelX _175B;

	private LabelX _175C;

	private TextBoxX _175D;

	private LabelX _175E;

	private LabelX _175F;

	private TextBoxX ᝠ;

	private LabelX ᝡ;

	private LabelX ᝢ;

	private TextBoxX ᝣ;

	private LabelX ᝤ;

	private TabItem ᝥ;

	private TabControlPanel ᝦ;

	private TabItem ᝧ;

	private TextBoxX ᝨ;

	private LabelX ᝩ;

	private TextBoxX ᝪ;

	private LabelX ᝫ;

	private LabelX ᝬ;

	private LabelX _176D;

	private LabelX ᝮ;

	private LabelX ᝯ;

	private LabelX ᝰ;

	private LabelX _1771;

	private LabelX _1772;

	private LabelX _1773;

	private LabelX _1774;

	private LabelX _1775;

	private LabelX _1776;

	private LabelX _1777;

	private LabelX _1778;

	private LabelX _1779;

	private LabelX _177A;

	private LabelX _177B;

	private LabelX _177C;

	private LabelX _177D;

	private LabelX _177E;

	private LabelX _177F;

	private TextBoxX ក;

	private LabelX ខ;

	private TextBoxX គ;

	private LabelX ឃ;

	private TextBoxX ង;

	private LabelX ច;

	private TextBoxX ឆ;

	private LabelX ជ;

	private TextBoxX ឈ;

	private LabelX ញ;

	private TextBoxX ដ;

	private LabelX ឋ;

	private TextBoxX ឌ;

	private LabelX ឍ;

	private TextBoxX ណ;

	private LabelX ត;

	private TextBoxX ថ;

	private LabelX ទ;

	private TextBoxX ធ;

	private LabelX ន;

	private TextBoxX ប;

	private LabelX ផ;

	private TextBoxX ព;

	private LabelX ភ;

	private TextBoxX ម;

	private LabelX យ;

	private TextBoxX រ;

	private LabelX ល;

	private TextBoxX វ;

	private LabelX ឝ;

	private TextBoxX ឞ;

	private LabelX ស;

	private TextBoxX ហ;

	private LabelX ឡ;

	private TextBoxX អ;

	private LabelX ឣ;

	private TextBoxX ឤ;

	private LabelX ឥ;

	private TextBoxX ឦ;

	private LabelX ឧ;

	private ButtonX ឨ;

	private TabControlPanel ឩ;

	private ButtonX ឪ;

	private TextBoxX ឫ;

	private LabelX ឬ;

	private TextBoxX ឭ;

	private LabelX ឮ;

	private LabelX ឯ;

	private LabelX ឰ;

	private LabelX ឱ;

	private LabelX ឲ;

	private LabelX ឳ;

	private LabelX _17B4;

	private LabelX _17B5;

	private LabelX _17B6;

	private LabelX _17B7;

	private LabelX _17B8;

	private LabelX _17B9;

	private LabelX _17BA;

	private LabelX _17BB;

	private LabelX _17BC;

	private LabelX _17BD;

	private LabelX _17BE;

	private LabelX _17BF;

	private LabelX _17C0;

	private LabelX _17C1;

	private LabelX _17C2;

	private TextBoxX _17C3;

	private LabelX _17C4;

	private TextBoxX _17C5;

	private LabelX _17C6;

	private TextBoxX _17C7;

	private LabelX _17C8;

	private TextBoxX _17C9;

	private LabelX _17CA;

	private TextBoxX _17CB;

	private LabelX _17CC;

	private TextBoxX _17CD;

	private LabelX _17CE;

	private TextBoxX _17CF;

	private LabelX _17D0;

	private TextBoxX _17D1;

	private LabelX _17D2;

	private TextBoxX _17D3;

	private LabelX _17D4;

	private TextBoxX _17D5;

	private LabelX _17D6;

	private TextBoxX ៗ;

	private LabelX _17D8;

	private TextBoxX _17D9;

	private LabelX _17DA;

	private TextBoxX _17DB;

	private LabelX ៜ;

	private TextBoxX _17DD;

	private LabelX _17DE;

	private TextBoxX _17DF;

	private LabelX _០;

	private TextBoxX _១;

	private LabelX _២;

	private TextBoxX _៣;

	private LabelX _៤;

	private TextBoxX _៥;

	private LabelX _៦;

	private TextBoxX _៧;

	private LabelX _៨;

	private TextBoxX _៩;

	private LabelX _17EA;

	private TabItem _17EB;

	private ButtonX _17EC;

	private ButtonX _17ED;

	private TextBoxX _17EE;

	private LabelX _17EF;

	private TextBoxX _17F0;

	private LabelX _17F1;

	private TextBoxX _17F2;

	private LabelX _17F3;

	private TextBoxX _17F4;

	private LabelX _17F5;

	private TextBoxX _17F6;

	private LabelX _17F7;

	private TextBoxX _17F8;

	private LabelX _17F9;

	private TextBoxX _17FA;

	private LabelX _17FB;

	private TextBoxX _17FC;

	private LabelX _17FD;

	private TextBoxX _17FE;

	private LabelX _17FF;

	private TextBoxX _1800;

	private LabelX _1801;

	private TextBoxX _1802;

	private LabelX _1803;

	private TextBoxX _1804;

	private LabelX _1805;

	private TextBoxX _1806;

	private LabelX _1807;

	private TextBoxX _1808;

	private LabelX _1809;

	private TextBoxX _180A;

	private LabelX _180B;

	private TextBoxX _180C;

	private LabelX _180D;

	private TextBoxX _180E;

	private LabelX _180F;

	private TextBoxX _᠐;

	private LabelX _᠑;

	[DllImport("User32.dll")]
	private static extern int SendMessage(IntPtr A_0, uint A_1, uint A_2, ref SENDPARASTRUCT A_3);

	public UserControlPara(IntPtr Handle, int FormLanguage)
	{
		int a_ = 12;
		mLanguage = 0;
		this.m_ᜁ = null;
		TotalInputCount = 14;
		this.m_ᜂ = new string[14];
		this.m_ᜃ = new string[14];
		this.m_ᜄ = new string[14];
		this.m_ᜅ = new string[14];
		this.m_ᜆ = new string[14];
		this.m_ᜇ = new string[14];
		this.m_ᜈ = new string[14];
		this.m_ᜉ = new double[14];
		this.m_ᜊ = new double[14];
		this.m_ᜋ = new double[14];
		this.m_ᜌ = new double[14];
		this.m_ᜍ = new double[14];
		this.m_ᜎ = new double[14];
		this.m_ᜏ = new double[14];
		this.m_ᜐ = null;
		base._002Ector();
		ᜀ();
		this.m_ᜀ = Handle;
		string text = "";
		mLanguage = FormLanguage;
		if (mLanguage == 0)
		{
			text = Application.StartupPath + IniFile.b("雉鳋꿍ꋏ돑䀘뿕뛗동", a_);
			ᝥ.Text = IniFile.b("\uf0ae粣ಞꂪ\ue3d1", a_);
			ᝧ.Text = IniFile.b("\uf0ae粣ಞꂪ\ue0d1", a_);
			_17EB.Text = IniFile.b("\uf0ae粣ಞꂪ\ue1d1", a_);
			((Control)(object)this.m__173C).Text = IniFile.b("ឆ钐", a_);
			((Control)(object)ឨ).Text = IniFile.b("ឆ钐", a_);
			((Control)(object)ឪ).Text = IniFile.b("ឆ钐", a_);
		}
		else
		{
			text = Application.StartupPath + IniFile.b("雉鳋꿍ꋏ돑釓\uf8d5뇗듙뗛", a_);
			ᝥ.Text = IniFile.b("蟉귋귍룏믑뫓돕\uf8d7諙뷛곝臟迡韣ퟥ", a_);
			ᝧ.Text = IniFile.b("蟉귋귍룏믑뫓돕\uf8d7諙뷛곝臟迡韣퓥", a_);
			_17EB.Text = IniFile.b("蟉귋귍룏믑뫓돕\uf8d7諙뷛곝臟迡韣헥", a_);
			((Control)(object)this.m__173C).Text = IniFile.b("駉귋룍뗏", a_);
			((Control)(object)ឨ).Text = IniFile.b("駉귋룍뗏", a_);
			((Control)(object)ឪ).Text = IniFile.b("駉귋룍뗏", a_);
		}
		this.m_ᜁ = new IniFile(text);
		for (int i = 0; i < TotalInputCount; i++)
		{
			this.m_ᜂ[i] = IniFile.b("鋉", a_) + i;
		}
		for (int i = 0; i < TotalInputCount; i++)
		{
			this.m_ᜃ[i] = IniFile.b("鏉", a_) + i;
		}
		for (int i = 0; i < TotalInputCount; i++)
		{
			this.m_ᜄ[i] = IniFile.b("郉", a_) + i;
		}
		for (int i = 0; i < TotalInputCount; i++)
		{
			this.m_ᜅ[i] = IniFile.b("飉", a_) + i;
		}
		for (int i = 0; i < TotalInputCount; i++)
		{
			this.m_ᜆ[i] = IniFile.b("诉", a_) + i;
		}
		for (int i = 0; i < TotalInputCount; i++)
		{
			this.m_ᜇ[i] = IniFile.b("裉", a_) + i;
		}
		for (int i = 0; i < TotalInputCount; i++)
		{
			this.m_ᜈ[i] = IniFile.b("黉", a_) + i;
		}
		SetIOPara();
		SetSZTOPara();
	}

	public void SetLanguage(int mL)
	{
		mLanguage = mL;
	}

	public void SetParaTOSZ()
	{
		if (true)
		{
		}
		this.m_ᜉ[0] = Convert.ToDouble(((Control)(object)ᝣ).Text);
		this.m_ᜉ[1] = Convert.ToDouble(((Control)(object)ᝠ).Text);
		this.m_ᜉ[2] = Convert.ToDouble(((Control)(object)_175D).Text);
		this.m_ᜉ[3] = Convert.ToDouble(((Control)(object)_175A).Text);
		this.m_ᜉ[4] = Convert.ToDouble(((Control)(object)this.m__1757).Text);
		this.m_ᜉ[5] = Convert.ToDouble(((Control)(object)this.m__1754).Text);
		this.m_ᜉ[6] = Convert.ToDouble(((Control)(object)this.m_ᝑ).Text);
		this.m_ᜉ[7] = Convert.ToDouble(((Control)(object)this.m_ᝎ).Text);
		this.m_ᜉ[8] = Convert.ToDouble(((Control)(object)this.m__173A).Text);
		this.m_ᜉ[9] = Convert.ToDouble(((Control)(object)this.m__1735).Text);
		this.m_ᜉ[10] = Convert.ToDouble(((Control)(object)this.m__171E).Text);
		this.m_ᜉ[11] = Convert.ToDouble(((Control)(object)_17F8).Text);
		this.m_ᜉ[12] = Convert.ToDouble(((Control)(object)_17FC).Text);
		this.m_ᜉ[13] = Convert.ToDouble(((Control)(object)_᠐).Text);
		this.m_ᜊ[0] = Convert.ToDouble(((Control)(object)this.m_ᝋ).Text);
		this.m_ᜊ[1] = Convert.ToDouble(((Control)(object)this.m_ᝉ).Text);
		this.m_ᜊ[2] = Convert.ToDouble(((Control)(object)this.m_ᝇ).Text);
		this.m_ᜊ[3] = Convert.ToDouble(((Control)(object)this.m_ᝅ).Text);
		this.m_ᜊ[4] = Convert.ToDouble(((Control)(object)this.m_ᝃ).Text);
		this.m_ᜊ[5] = Convert.ToDouble(((Control)(object)this.m_ᝁ).Text);
		this.m_ᜊ[6] = Convert.ToDouble(((Control)(object)this.m__173F).Text);
		this.m_ᜊ[7] = Convert.ToDouble(((Control)(object)this.m__173D).Text);
		this.m_ᜊ[8] = Convert.ToDouble(((Control)(object)this.m__1737).Text);
		this.m_ᜊ[9] = Convert.ToDouble(((Control)(object)this.m__1732).Text);
		this.m_ᜊ[10] = Convert.ToDouble(((Control)(object)this.m__171B).Text);
		this.m_ᜊ[11] = Convert.ToDouble(((Control)(object)_17F6).Text);
		this.m_ᜊ[12] = Convert.ToDouble(((Control)(object)_17FA).Text);
		this.m_ᜊ[13] = Convert.ToDouble(((Control)(object)_180E).Text);
		this.m_ᜋ[0] = Convert.ToDouble(((Control)(object)ឦ).Text);
		this.m_ᜋ[1] = Convert.ToDouble(((Control)(object)ឤ).Text);
		this.m_ᜋ[2] = Convert.ToDouble(((Control)(object)អ).Text);
		this.m_ᜋ[3] = Convert.ToDouble(((Control)(object)ហ).Text);
		this.m_ᜋ[4] = Convert.ToDouble(((Control)(object)ឞ).Text);
		this.m_ᜋ[5] = Convert.ToDouble(((Control)(object)វ).Text);
		this.m_ᜋ[6] = Convert.ToDouble(((Control)(object)រ).Text);
		this.m_ᜋ[7] = Convert.ToDouble(((Control)(object)ម).Text);
		this.m_ᜋ[8] = Convert.ToDouble(((Control)(object)ឆ).Text);
		this.m_ᜋ[9] = Convert.ToDouble(((Control)(object)គ).Text);
		this.m_ᜋ[10] = Convert.ToDouble(((Control)(object)ᝪ).Text);
		this.m_ᜋ[11] = Convert.ToDouble(((Control)(object)_17F4).Text);
		this.m_ᜋ[12] = Convert.ToDouble(((Control)(object)_1800).Text);
		this.m_ᜋ[13] = Convert.ToDouble(((Control)(object)_180C).Text);
		this.m_ᜌ[0] = Convert.ToDouble(((Control)(object)ព).Text);
		this.m_ᜌ[1] = Convert.ToDouble(((Control)(object)ប).Text);
		this.m_ᜌ[2] = Convert.ToDouble(((Control)(object)ធ).Text);
		this.m_ᜌ[3] = Convert.ToDouble(((Control)(object)ថ).Text);
		this.m_ᜌ[4] = Convert.ToDouble(((Control)(object)ណ).Text);
		this.m_ᜌ[5] = Convert.ToDouble(((Control)(object)ឌ).Text);
		this.m_ᜌ[6] = Convert.ToDouble(((Control)(object)ដ).Text);
		this.m_ᜌ[7] = Convert.ToDouble(((Control)(object)ឈ).Text);
		this.m_ᜌ[8] = Convert.ToDouble(((Control)(object)ង).Text);
		this.m_ᜌ[9] = Convert.ToDouble(((Control)(object)ក).Text);
		this.m_ᜌ[10] = Convert.ToDouble(((Control)(object)ᝨ).Text);
		this.m_ᜌ[11] = Convert.ToDouble(((Control)(object)_17F2).Text);
		this.m_ᜌ[12] = Convert.ToDouble(((Control)(object)_17FE).Text);
		this.m_ᜌ[13] = Convert.ToDouble(((Control)(object)_180A).Text);
		this.m_ᜍ[0] = Convert.ToDouble(((Control)(object)_៩).Text);
		this.m_ᜍ[1] = Convert.ToDouble(((Control)(object)_៧).Text);
		this.m_ᜍ[2] = Convert.ToDouble(((Control)(object)_៥).Text);
		this.m_ᜍ[3] = Convert.ToDouble(((Control)(object)_៣).Text);
		this.m_ᜍ[4] = Convert.ToDouble(((Control)(object)_១).Text);
		this.m_ᜍ[5] = Convert.ToDouble(((Control)(object)_17DF).Text);
		this.m_ᜍ[6] = Convert.ToDouble(((Control)(object)_17DD).Text);
		this.m_ᜍ[7] = Convert.ToDouble(((Control)(object)_17DB).Text);
		this.m_ᜍ[8] = Convert.ToDouble(((Control)(object)_17C9).Text);
		this.m_ᜍ[9] = Convert.ToDouble(((Control)(object)_17C5).Text);
		this.m_ᜍ[10] = Convert.ToDouble(((Control)(object)ឭ).Text);
		this.m_ᜍ[11] = Convert.ToDouble(((Control)(object)_17F0).Text);
		this.m_ᜍ[12] = Convert.ToDouble(((Control)(object)_1804).Text);
		this.m_ᜍ[13] = Convert.ToDouble(((Control)(object)_1808).Text);
		this.m_ᜎ[0] = Convert.ToDouble(((Control)(object)_17D9).Text);
		this.m_ᜎ[1] = Convert.ToDouble(((Control)(object)ៗ).Text);
		this.m_ᜎ[2] = Convert.ToDouble(((Control)(object)_17D5).Text);
		this.m_ᜎ[3] = Convert.ToDouble(((Control)(object)_17D3).Text);
		this.m_ᜎ[4] = Convert.ToDouble(((Control)(object)_17D1).Text);
		this.m_ᜎ[5] = Convert.ToDouble(((Control)(object)_17CF).Text);
		this.m_ᜎ[6] = Convert.ToDouble(((Control)(object)_17CD).Text);
		this.m_ᜎ[7] = Convert.ToDouble(((Control)(object)_17CB).Text);
		this.m_ᜎ[8] = Convert.ToDouble(((Control)(object)_17C7).Text);
		this.m_ᜎ[9] = Convert.ToDouble(((Control)(object)_17C3).Text);
		this.m_ᜎ[10] = Convert.ToDouble(((Control)(object)ឫ).Text);
		this.m_ᜎ[11] = Convert.ToDouble(((Control)(object)_17EE).Text);
		this.m_ᜎ[12] = Convert.ToDouble(((Control)(object)_1802).Text);
		this.m_ᜎ[13] = Convert.ToDouble(((Control)(object)_1806).Text);
		this.m_ᜏ[0] = Convert.ToDouble(((Control)(object)this.m_ᜦ).Text);
		this.m_ᜏ[1] = Convert.ToDouble(((Control)(object)this.m_ᜣ).Text);
		this.m_ᜏ[2] = Convert.ToDouble(((Control)(object)this.m_ᜡ).Text);
		this.m_ᜏ[3] = Convert.ToDouble(((Control)(object)this.m__1718).Text);
	}

	public void ParaUpdata(double[] mXP, double[] mYP, double[] mZP, double[] mRP, double[] mAP, double[] mBP, double[] mAllP)
	{
		bool flag = default;
		while (true)
		{
			int num = 0;
			if (true)
			{
			}
			int num2 = 0;
			while (true)
			{
				switch (num2)
				{
				case 0:
				case 3:
					flag = num < TotalInputCount;
					num2 = 2;
					continue;
				case 2:
					if (!flag)
					{
						num2 = 1;
						continue;
					}
					this.m_ᜉ[num] = mXP[num];
					this.m_ᜊ[num] = mYP[num];
					this.m_ᜋ[num] = mZP[num];
					this.m_ᜌ[num] = mRP[num];
					this.m_ᜍ[num] = mAP[num];
					this.m_ᜎ[num] = mBP[num];
					this.m_ᜏ[num] = mAllP[num];
					num++;
					num2 = 3;
					continue;
				case 1:
					SetSZTOPara();
					return;
				}
				break;
			}
		}
	}

	public void SetSZTOPara()
	{
		int a_ = 11;
		if (true)
		{
		}
		((Control)(object)ᝣ).Text = this.m_ᜉ[0].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)ᝠ).Text = this.m_ᜉ[1].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)_175D).Text = this.m_ᜉ[2].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)_175A).Text = this.m_ᜉ[3].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)this.m__1757).Text = this.m_ᜉ[4].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)this.m__1754).Text = this.m_ᜉ[5].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)this.m_ᝑ).Text = this.m_ᜉ[6].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)this.m_ᝎ).Text = this.m_ᜉ[7].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)this.m__173A).Text = this.m_ᜉ[8].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)this.m__1735).Text = this.m_ᜉ[9].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)this.m__171E).Text = this.m_ᜉ[10].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)_17F8).Text = this.m_ᜉ[11].ToString(IniFile.b("迈響", a_));
		((Control)(object)_17FC).Text = this.m_ᜉ[12].ToString(IniFile.b("迈響", a_));
		((Control)(object)_᠐).Text = this.m_ᜉ[13].ToString(IniFile.b("迈響", a_));
		((Control)(object)this.m_ᝋ).Text = this.m_ᜊ[0].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)this.m_ᝉ).Text = this.m_ᜊ[1].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)this.m_ᝇ).Text = this.m_ᜊ[2].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)this.m_ᝅ).Text = this.m_ᜊ[3].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)this.m_ᝃ).Text = this.m_ᜊ[4].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)this.m_ᝁ).Text = this.m_ᜊ[5].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)this.m__173F).Text = this.m_ᜊ[6].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)this.m__173D).Text = this.m_ᜊ[7].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)this.m__1737).Text = this.m_ᜊ[8].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)this.m__1732).Text = this.m_ᜊ[9].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)this.m__171B).Text = this.m_ᜊ[10].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)_17F6).Text = this.m_ᜊ[11].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)_17FA).Text = this.m_ᜊ[12].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)_180E).Text = this.m_ᜊ[13].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)ឦ).Text = this.m_ᜋ[0].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)ឤ).Text = this.m_ᜋ[1].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)អ).Text = this.m_ᜋ[2].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)ហ).Text = this.m_ᜋ[3].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)ឞ).Text = this.m_ᜋ[4].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)វ).Text = this.m_ᜋ[5].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)រ).Text = this.m_ᜋ[6].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)ម).Text = this.m_ᜋ[7].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)ឆ).Text = this.m_ᜋ[8].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)គ).Text = this.m_ᜋ[9].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)ᝪ).Text = this.m_ᜋ[10].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)_17F4).Text = this.m_ᜋ[11].ToString(IniFile.b("迈響", a_));
		((Control)(object)_1800).Text = this.m_ᜋ[12].ToString(IniFile.b("迈響", a_));
		((Control)(object)_180C).Text = this.m_ᜋ[13].ToString(IniFile.b("迈響", a_));
		((Control)(object)ព).Text = this.m_ᜌ[0].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)ប).Text = this.m_ᜌ[1].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)ធ).Text = this.m_ᜌ[2].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)ថ).Text = this.m_ᜌ[3].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)ណ).Text = this.m_ᜌ[4].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)ឌ).Text = this.m_ᜌ[5].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)ដ).Text = this.m_ᜌ[6].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)ឈ).Text = this.m_ᜌ[7].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)ង).Text = this.m_ᜌ[8].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)ក).Text = this.m_ᜌ[9].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)ᝨ).Text = this.m_ᜌ[10].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)_17F2).Text = this.m_ᜌ[11].ToString(IniFile.b("迈響", a_));
		((Control)(object)_17FE).Text = this.m_ᜌ[12].ToString(IniFile.b("迈響", a_));
		((Control)(object)_180A).Text = this.m_ᜌ[13].ToString(IniFile.b("迈響", a_));
		((Control)(object)_៩).Text = this.m_ᜍ[0].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)_៧).Text = this.m_ᜍ[1].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)_៥).Text = this.m_ᜍ[2].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)_៣).Text = this.m_ᜍ[3].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)_១).Text = this.m_ᜍ[4].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)_17DF).Text = this.m_ᜍ[5].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)_17DD).Text = this.m_ᜍ[6].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)_17DB).Text = this.m_ᜍ[7].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)_17C9).Text = this.m_ᜍ[8].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)_17C5).Text = this.m_ᜍ[9].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)ឭ).Text = this.m_ᜍ[10].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)_17F0).Text = this.m_ᜍ[11].ToString(IniFile.b("迈響", a_));
		((Control)(object)_1804).Text = this.m_ᜍ[12].ToString(IniFile.b("迈響", a_));
		((Control)(object)_1808).Text = this.m_ᜍ[13].ToString(IniFile.b("迈響", a_));
		((Control)(object)_17D9).Text = this.m_ᜎ[0].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)ៗ).Text = this.m_ᜎ[1].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)_17D5).Text = this.m_ᜎ[2].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)_17D3).Text = this.m_ᜎ[3].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)_17D1).Text = this.m_ᜎ[4].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)_17CF).Text = this.m_ᜎ[5].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)_17CD).Text = this.m_ᜎ[6].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)_17CB).Text = this.m_ᜎ[7].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)_17C7).Text = this.m_ᜎ[8].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)_17C3).Text = this.m_ᜎ[9].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)ឫ).Text = this.m_ᜎ[10].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)_17EE).Text = this.m_ᜎ[11].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)_1802).Text = this.m_ᜎ[12].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)_1806).Text = this.m_ᜎ[13].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)this.m_ᜦ).Text = this.m_ᜏ[0].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)this.m_ᜣ).Text = this.m_ᜏ[1].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)this.m_ᜡ).Text = this.m_ᜏ[2].ToString(IniFile.b("迈\uf8ca", a_));
		((Control)(object)this.m__1718).Text = this.m_ᜏ[3].ToString(IniFile.b("迈\uf8ca", a_));
	}

	public void SetIOPara()
	{
		int a_ = 12;
		switch (0)
		{
		}
		bool flag = default;
		while (true)
		{
			string section = IniFile.b("鋉鳋꿍ꋏ돑", a_);
			string text = IniFile.b("藉駋髍胏蟑胓", a_);
			string[] array = new string[TotalInputCount];
			string[] array2 = new string[TotalInputCount];
			string[] array3 = new string[TotalInputCount];
			string[] array4 = new string[TotalInputCount];
			string[] array5 = new string[TotalInputCount];
			string[] array6 = new string[TotalInputCount];
			int num = 0;
			int num2 = 15;
			while (true)
			{
				switch (num2)
				{
				case 2:
					((Control)(object)_17EA).Text = array5[0];
					((Control)(object)_៨).Text = array5[1];
					((Control)(object)_៦).Text = array5[2];
					((Control)(object)_៤).Text = array5[3];
					((Control)(object)_២).Text = array5[4];
					((Control)(object)_០).Text = array5[5];
					((Control)(object)_17DE).Text = array5[6];
					((Control)(object)ៜ).Text = array5[7];
					((Control)(object)_17CA).Text = array5[8];
					((Control)(object)_17C6).Text = array5[9];
					((Control)(object)ឮ).Text = array5[10];
					((Control)(object)_17F1).Text = array5[11];
					((Control)(object)_1805).Text = array5[12];
					((Control)(object)_1809).Text = array5[13];
					section = IniFile.b("裉鳋꿍ꋏ돑", a_);
					num = 0;
					num2 = 5;
					continue;
				case 23:
				case 25:
					flag = num < TotalInputCount;
					num2 = 6;
					continue;
				case 6:
					if (!flag)
					{
						num2 = 9;
						continue;
					}
					array4[num] = this.m_ᜁ.readIni(section, this.m_ᜅ[num]);
					num++;
					num2 = 23;
					continue;
				case 5:
				case 17:
					flag = num < TotalInputCount;
					num2 = 20;
					continue;
				case 20:
					if (!flag)
					{
						num2 = 12;
						continue;
					}
					if (true)
					{
					}
					array6[num] = this.m_ᜁ.readIni(section, this.m_ᜇ[num]);
					num++;
					num2 = 17;
					continue;
				case 0:
					((Control)(object)ᝤ).Text = array[0];
					((Control)(object)ᝡ).Text = array[1];
					((Control)(object)_175E).Text = array[2];
					((Control)(object)_175B).Text = array[3];
					((Control)(object)this.m__1758).Text = array[4];
					((Control)(object)this.m__1755).Text = array[5];
					((Control)(object)this.m__1752).Text = array[6];
					((Control)(object)this.m_ᝏ).Text = array[7];
					((Control)(object)this.m__173B).Text = array[8];
					((Control)(object)this.m__1736).Text = array[9];
					((Control)(object)this.m_ᜟ).Text = array[10];
					((Control)(object)_17F9).Text = array[11];
					((Control)(object)_17FD).Text = array[12];
					((Control)(object)_᠑).Text = array[13];
					section = IniFile.b("鏉鳋꿍ꋏ돑", a_);
					num = 0;
					num2 = 8;
					continue;
				case 1:
				case 14:
					flag = num < TotalInputCount;
					num2 = 21;
					continue;
				case 21:
					if (!flag)
					{
						num2 = 2;
						continue;
					}
					array5[num] = this.m_ᜁ.readIni(section, this.m_ᜆ[num]);
					num++;
					num2 = 14;
					continue;
				case 8:
				case 22:
					flag = num < TotalInputCount;
					num2 = 27;
					continue;
				case 27:
					if (flag)
					{
						array2[num] = this.m_ᜁ.readIni(section, this.m_ᜃ[num]);
						num++;
						num2 = 22;
					}
					else
					{
						num2 = 13;
					}
					continue;
				case 12:
					((Control)(object)_17DA).Text = array6[0];
					((Control)(object)_17D8).Text = array6[1];
					((Control)(object)_17D6).Text = array6[2];
					((Control)(object)_17D4).Text = array6[3];
					((Control)(object)_17D2).Text = array6[4];
					((Control)(object)_17D0).Text = array6[5];
					((Control)(object)_17CE).Text = array6[6];
					((Control)(object)_17CC).Text = array6[7];
					((Control)(object)_17C8).Text = array6[8];
					((Control)(object)_17C4).Text = array6[9];
					((Control)(object)ឬ).Text = array6[10];
					((Control)(object)_17EF).Text = array6[11];
					((Control)(object)_1803).Text = array6[12];
					((Control)(object)_1807).Text = array6[13];
					section = IniFile.b("诉胋苍胏돑ꛓ럕", a_);
					num = 0;
					num2 = 7;
					continue;
				case 7:
				case 26:
					flag = num < TotalInputCount;
					num2 = 3;
					continue;
				case 3:
					if (flag)
					{
						array4[num] = this.m_ᜁ.readIni(section, this.m_ᜈ[num]);
						num++;
						num2 = 26;
					}
					else
					{
						num2 = 4;
					}
					continue;
				case 10:
				case 11:
					flag = num < TotalInputCount;
					num2 = 16;
					continue;
				case 16:
					if (!flag)
					{
						num2 = 19;
						continue;
					}
					array3[num] = this.m_ᜁ.readIni(section, this.m_ᜄ[num]);
					num++;
					num2 = 10;
					continue;
				case 13:
					((Control)(object)this.m_ᝌ).Text = array2[0];
					((Control)(object)this.m_ᝊ).Text = array2[1];
					((Control)(object)this.m_ᝈ).Text = array2[2];
					((Control)(object)this.m_ᝆ).Text = array2[3];
					((Control)(object)this.m_ᝄ).Text = array2[4];
					((Control)(object)this.m_ᝂ).Text = array2[5];
					((Control)(object)this.m_ᝀ).Text = array2[6];
					((Control)(object)this.m__173E).Text = array2[7];
					((Control)(object)this.m__1738).Text = array2[8];
					((Control)(object)this.m__1733).Text = array2[9];
					((Control)(object)this.m__171C).Text = array2[10];
					((Control)(object)_17F7).Text = array2[11];
					((Control)(object)_17FB).Text = array2[12];
					((Control)(object)_180F).Text = array2[13];
					section = IniFile.b("郉鳋꿍ꋏ돑", a_);
					num = 0;
					num2 = 11;
					continue;
				case 15:
				case 18:
					flag = num < TotalInputCount;
					num2 = 24;
					continue;
				case 24:
					if (flag)
					{
						array[num] = this.m_ᜁ.readIni(section, this.m_ᜂ[num]);
						num++;
						num2 = 18;
					}
					else
					{
						num2 = 0;
					}
					continue;
				case 19:
					((Control)(object)ឧ).Text = array3[0];
					((Control)(object)ឥ).Text = array3[1];
					((Control)(object)ឣ).Text = array3[2];
					((Control)(object)ឡ).Text = array3[3];
					((Control)(object)ស).Text = array3[4];
					((Control)(object)ឝ).Text = array3[5];
					((Control)(object)ល).Text = array3[6];
					((Control)(object)យ).Text = array3[7];
					((Control)(object)ជ).Text = array3[8];
					((Control)(object)ឃ).Text = array3[9];
					((Control)(object)ᝫ).Text = array3[10];
					((Control)(object)_17F5).Text = array3[11];
					((Control)(object)_1801).Text = array3[12];
					((Control)(object)_180D).Text = array3[13];
					section = IniFile.b("飉鳋꿍ꋏ돑", a_);
					num = 0;
					num2 = 25;
					continue;
				case 9:
					((Control)(object)ភ).Text = array4[0];
					((Control)(object)ផ).Text = array4[1];
					((Control)(object)ន).Text = array4[2];
					((Control)(object)ទ).Text = array4[3];
					((Control)(object)ត).Text = array4[4];
					((Control)(object)ឍ).Text = array4[5];
					((Control)(object)ឋ).Text = array4[6];
					((Control)(object)ញ).Text = array4[7];
					((Control)(object)ច).Text = array4[8];
					((Control)(object)ខ).Text = array4[9];
					((Control)(object)ᝩ).Text = array4[10];
					((Control)(object)_17F3).Text = array4[11];
					((Control)(object)_17FF).Text = array4[12];
					((Control)(object)_180B).Text = array4[13];
					section = IniFile.b("诉鳋꿍ꋏ돑", a_);
					num = 0;
					num2 = 1;
					continue;
				case 4:
					((Control)(object)this.m_ᜧ).Text = array4[0];
					((Control)(object)this.m_ᜤ).Text = array4[1];
					((Control)(object)this.m_ᜢ).Text = array4[2];
					((Control)(object)this.m__1719).Text = array4[3];
					return;
				}
				break;
			}
		}
	}

	public void SavePara()
	{
		bool flag = default;
		while (true)
		{
			SetParaTOSZ();
			SENDPARASTRUCT A_ = new SENDPARASTRUCT
			{
				XPara = new double[TotalInputCount],
				YPara = new double[TotalInputCount],
				ZPara = new double[TotalInputCount],
				RPara = new double[TotalInputCount],
				APara = new double[TotalInputCount],
				BPara = new double[TotalInputCount],
				AllPara = new double[TotalInputCount]
			};
			int num = 0;
			int num2 = 1;
			while (true)
			{
				switch (num2)
				{
				case 0:
				case 1:
					flag = num < TotalInputCount;
					num2 = 3;
					continue;
				case 3:
					if (!flag)
					{
						num2 = 2;
						continue;
					}
					A_.XPara[num] = this.m_ᜉ[num];
					A_.YPara[num] = this.m_ᜊ[num];
					A_.ZPara[num] = this.m_ᜋ[num];
					A_.RPara[num] = this.m_ᜌ[num];
					A_.APara[num] = this.m_ᜍ[num];
					A_.BPara[num] = this.m_ᜎ[num];
					A_.AllPara[num] = this.m_ᜏ[num];
					num++;
					num2 = 0;
					continue;
				case 2:
					if (true)
					{
					}
					SendMessage(this.m_ᜀ, 1325u, 100u, ref A_);
					return;
				}
				break;
			}
		}
	}

	private void _1759(object A_0, EventArgs A_1)
	{
		SavePara();
	}

	private void _1758(object A_0, EventArgs A_1)
	{
		SavePara();
	}

	private void _1757(object A_0, EventArgs A_1)
	{
		SavePara();
	}

	public void LockJXpara(bool state)
	{
		if (true)
		{
		}
		((Control)(object)ᝣ).Enabled = state;
		((Control)(object)ᝠ).Enabled = state;
		((Control)(object)_175D).Enabled = state;
		((Control)(object)_175A).Enabled = state;
		((Control)(object)this.m__1757).Enabled = state;
		((Control)(object)this.m__1754).Enabled = state;
		((Control)(object)this.m_ᝑ).Enabled = state;
		((Control)(object)this.m_ᝎ).Enabled = state;
		((Control)(object)this.m__173A).Enabled = state;
		((Control)(object)this.m__1735).Enabled = state;
		((Control)(object)this.m__171E).Enabled = state;
		((Control)(object)_17F8).Enabled = state;
		((Control)(object)_17FC).Enabled = state;
		((Control)(object)this.m_ᝋ).Enabled = state;
		((Control)(object)this.m_ᝉ).Enabled = state;
		((Control)(object)this.m_ᝇ).Enabled = state;
		((Control)(object)this.m_ᝅ).Enabled = state;
		((Control)(object)this.m_ᝃ).Enabled = state;
		((Control)(object)this.m_ᝁ).Enabled = state;
		((Control)(object)this.m__173F).Enabled = state;
		((Control)(object)this.m__173D).Enabled = state;
		((Control)(object)this.m__1737).Enabled = state;
		((Control)(object)this.m__1732).Enabled = state;
		((Control)(object)this.m__171B).Enabled = state;
		((Control)(object)_17F6).Enabled = state;
		((Control)(object)_17FA).Enabled = state;
		((Control)(object)ឦ).Enabled = state;
		((Control)(object)ឤ).Enabled = state;
		((Control)(object)អ).Enabled = state;
		((Control)(object)ហ).Enabled = state;
		((Control)(object)ឞ).Enabled = state;
		((Control)(object)វ).Enabled = state;
		((Control)(object)រ).Enabled = state;
		((Control)(object)ម).Enabled = state;
		((Control)(object)ឆ).Enabled = state;
		((Control)(object)គ).Enabled = state;
		((Control)(object)ᝪ).Enabled = state;
		((Control)(object)_17F4).Enabled = state;
		((Control)(object)_1800).Enabled = state;
		((Control)(object)ព).Enabled = state;
		((Control)(object)ប).Enabled = state;
		((Control)(object)ធ).Enabled = state;
		((Control)(object)ថ).Enabled = state;
		((Control)(object)ណ).Enabled = state;
		((Control)(object)ឌ).Enabled = state;
		((Control)(object)ដ).Enabled = state;
		((Control)(object)ឈ).Enabled = state;
		((Control)(object)ង).Enabled = state;
		((Control)(object)ក).Enabled = state;
		((Control)(object)ᝨ).Enabled = state;
		((Control)(object)_17F2).Enabled = state;
		((Control)(object)_17FE).Enabled = state;
		((Control)(object)_៩).Enabled = state;
		((Control)(object)_៧).Enabled = state;
		((Control)(object)_៥).Enabled = state;
		((Control)(object)_៣).Enabled = state;
		((Control)(object)_១).Enabled = state;
		((Control)(object)_17DF).Enabled = state;
		((Control)(object)_17DD).Enabled = state;
		((Control)(object)_17DB).Enabled = state;
		((Control)(object)_17C9).Enabled = state;
		((Control)(object)_17C5).Enabled = state;
		((Control)(object)ឭ).Enabled = state;
		((Control)(object)_17F0).Enabled = state;
		((Control)(object)_1804).Enabled = state;
		((Control)(object)_17D9).Enabled = state;
		((Control)(object)ៗ).Enabled = state;
		((Control)(object)_17D5).Enabled = state;
		((Control)(object)_17D3).Enabled = state;
		((Control)(object)_17D1).Enabled = state;
		((Control)(object)_17CF).Enabled = state;
		((Control)(object)_17CD).Enabled = state;
		((Control)(object)_17CB).Enabled = state;
		((Control)(object)_17C7).Enabled = state;
		((Control)(object)_17C3).Enabled = state;
		((Control)(object)ឫ).Enabled = state;
		((Control)(object)_17EE).Enabled = state;
		((Control)(object)_1802).Enabled = state;
		((Control)(object)this.m_ᜦ).Enabled = state;
		((Control)(object)this.m_ᜣ).Enabled = state;
		((Control)(object)this.m_ᜡ).Enabled = state;
		((Control)(object)this.m__1718).Enabled = state;
	}

	private void _1756(object A_0, EventArgs A_1)
	{
		int a_ = 12;
		while (true)
		{
			password password2 = new password();
			password2.ShowDialog();
			bool flag = password2.DialogResult != DialogResult.Cancel;
			int num = 3;
			while (true)
			{
				int num2;
				int num3;
				switch (num)
				{
				case 3:
					if (!flag)
					{
						num = 13;
						continue;
					}
					return;
				case 12:
					num2 = 1;
					goto IL_0151;
				case 9:
					num = 5;
					continue;
				case 5:
					num = ((password2.mPasswordStr == IniFile.b("韛\uf5cbﻍ\ue4cf", a_)) ? 15 : 12);
					continue;
				case 15:
					if (true)
					{
					}
					num = 10;
					continue;
				case 8:
					num = 0;
					continue;
				case 0:
					num3 = ((!(password2.mUserName == IniFile.b("㺷⊄隙\uf642\ue5b3", a_))) ? 1 : 0);
					goto IL_01cc;
				case 14:
					LockJXpara(state: true);
					num = 2;
					continue;
				case 13:
					num = 6;
					continue;
				case 6:
					num = ((!(password2.mPasswordStr == IniFile.b("\ufbc9ﻋ\ufdcd", a_))) ? 1 : 8);
					continue;
				case 7:
					if (!flag)
					{
						num = 14;
						continue;
					}
					goto case 2;
				case 2:
					num = 11;
					continue;
				case 11:
					return;
				case 4:
					LockJXpara(state: true);
					num = 9;
					continue;
				case 1:
					num3 = 1;
					goto IL_01cc;
				case 10:
					num2 = ((!(password2.mUserName == IniFile.b("殲쪿隙\uf642\ue5b3", a_))) ? 1 : 0);
					goto IL_0151;
				case 16:
					{
						if (!flag)
						{
							num = 4;
							continue;
						}
						goto case 9;
					}
					IL_0151:
					flag = (byte)num2 != 0;
					num = 7;
					continue;
					IL_01cc:
					flag = (byte)num3 != 0;
					num = 16;
					continue;
				}
				break;
			}
		}
	}

	private void _1755(object A_0, EventArgs A_1)
	{
		LockJXpara(state: false);
	}

	private void _1754(object A_0, EventArgs A_1)
	{
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!flag)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					if (true)
					{
					}
					((Control)(object)ᝣ).Text = key.numberstr;
					num = 0;
					continue;
				case 0:
					return;
				}
				break;
			}
		}
	}

	private void _1753(object A_0, EventArgs A_1)
	{
		while (true)
		{
			if (true)
			{
			}
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!flag)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					((Control)(object)ᝠ).Text = key.numberstr;
					num = 1;
					continue;
				case 1:
					return;
				}
				break;
			}
		}
	}

	private void _1752(object A_0, EventArgs A_1)
	{
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!flag)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					((Control)(object)_175D).Text = key.numberstr;
					if (true)
					{
					}
					num = 2;
					continue;
				case 2:
					return;
				}
				break;
			}
		}
	}

	private void ᝑ(object A_0, EventArgs A_1)
	{
		if (true)
		{
		}
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!flag)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					((Control)(object)_175A).Text = key.numberstr;
					num = 0;
					continue;
				case 0:
					return;
				}
				break;
			}
		}
	}

	private void ᝐ(object A_0, EventArgs A_1)
	{
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			if (true)
			{
			}
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!flag)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					((Control)(object)this.m__1757).Text = key.numberstr;
					num = 2;
					continue;
				case 2:
					return;
				}
				break;
			}
		}
	}

	private void ᝏ(object A_0, EventArgs A_1)
	{
		while (true)
		{
			if (true)
			{
			}
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!flag)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					((Control)(object)this.m__1754).Text = key.numberstr;
					num = 1;
					continue;
				case 1:
					return;
				}
				break;
			}
		}
	}

	private void ᝎ(object A_0, EventArgs A_1)
	{
		while (true)
		{
			if (true)
			{
			}
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!flag)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					((Control)(object)this.m_ᝑ).Text = key.numberstr;
					num = 2;
					continue;
				case 2:
					return;
				}
				break;
			}
		}
	}

	private void ᝍ(object A_0, EventArgs A_1)
	{
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (true)
					{
					}
					if (!flag)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					((Control)(object)this.m_ᝎ).Text = key.numberstr;
					num = 2;
					continue;
				case 2:
					return;
				}
				break;
			}
		}
	}

	private void ᝌ(object A_0, EventArgs A_1)
	{
		if (true)
		{
		}
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!flag)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					((Control)(object)this.m__173A).Text = key.numberstr;
					num = 0;
					continue;
				case 0:
					return;
				}
				break;
			}
		}
	}

	private void ᝋ(object A_0, EventArgs A_1)
	{
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!flag)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					((Control)(object)this.m__1735).Text = key.numberstr;
					if (true)
					{
					}
					num = 0;
					continue;
				case 0:
					return;
				}
				break;
			}
		}
	}

	private void ᝊ(object A_0, EventArgs A_1)
	{
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			if (true)
			{
			}
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!flag)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					((Control)(object)this.m__171E).Text = key.numberstr;
					num = 2;
					continue;
				case 2:
					return;
				}
				break;
			}
		}
	}

	private void ᝉ(object A_0, EventArgs A_1)
	{
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!flag)
					{
						num = 2;
						continue;
					}
					goto case 1;
				case 2:
					((Control)(object)this.m_ᜦ).Text = key.numberstr;
					num = 1;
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

	private void ᝈ(object A_0, EventArgs A_1)
	{
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 2;
			while (true)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 2:
					if (!flag)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					((Control)(object)this.m_ᜡ).Text = key.numberstr;
					num = 1;
					continue;
				case 1:
					return;
				}
				break;
			}
		}
	}

	private void ᝇ(object A_0, EventArgs A_1)
	{
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!flag)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					if (true)
					{
					}
					((Control)(object)this.m_ᝋ).Text = key.numberstr;
					num = 0;
					continue;
				case 0:
					return;
				}
				break;
			}
		}
	}

	private void ᝆ(object A_0, EventArgs A_1)
	{
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!flag)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					((Control)(object)this.m_ᝉ).Text = key.numberstr;
					if (true)
					{
					}
					num = 2;
					continue;
				case 2:
					return;
				}
				break;
			}
		}
	}

	private void ᝅ(object A_0, EventArgs A_1)
	{
		if (true)
		{
		}
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!flag)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					((Control)(object)this.m_ᝇ).Text = key.numberstr;
					num = 2;
					continue;
				case 2:
					return;
				}
				break;
			}
		}
	}

	private void ᝄ(object A_0, EventArgs A_1)
	{
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!flag)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					((Control)(object)this.m_ᝅ).Text = key.numberstr;
					if (true)
					{
					}
					num = 2;
					continue;
				case 2:
					return;
				}
				break;
			}
		}
	}

	private void ᝃ(object A_0, EventArgs A_1)
	{
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!flag)
					{
						num = 1;
						continue;
					}
					goto case 0;
				case 1:
					((Control)(object)this.m_ᝃ).Text = key.numberstr;
					num = 0;
					continue;
				case 0:
					if (1 == 0)
					{
					}
					return;
				}
				break;
			}
		}
	}

	private void ᝂ(object A_0, EventArgs A_1)
	{
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!flag)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					((Control)(object)this.m_ᝁ).Text = key.numberstr;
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

	private void ᝁ(object A_0, EventArgs A_1)
	{
		while (true)
		{
			if (true)
			{
			}
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!flag)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					((Control)(object)this.m__173F).Text = key.numberstr;
					num = 1;
					continue;
				case 1:
					return;
				}
				break;
			}
		}
	}

	private void ᝀ(object A_0, EventArgs A_1)
	{
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!flag)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					if (true)
					{
					}
					((Control)(object)this.m__173D).Text = key.numberstr;
					num = 2;
					continue;
				case 2:
					return;
				}
				break;
			}
		}
	}

	private void _173F(object A_0, EventArgs A_1)
	{
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!flag)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					((Control)(object)this.m__1737).Text = key.numberstr;
					if (true)
					{
					}
					num = 2;
					continue;
				case 2:
					return;
				}
				break;
			}
		}
	}

	private void _173E(object A_0, EventArgs A_1)
	{
		while (true)
		{
			if (true)
			{
			}
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!flag)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					((Control)(object)this.m__1732).Text = key.numberstr;
					num = 0;
					continue;
				case 0:
					return;
				}
				break;
			}
		}
	}

	private void _173D(object A_0, EventArgs A_1)
	{
		if (true)
		{
		}
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!flag)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					((Control)(object)this.m__171B).Text = key.numberstr;
					num = 1;
					continue;
				case 1:
					return;
				}
				break;
			}
		}
	}

	private void _173C(object A_0, EventArgs A_1)
	{
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!flag)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					if (true)
					{
					}
					((Control)(object)this.m_ᜣ).Text = key.numberstr;
					num = 1;
					continue;
				case 1:
					return;
				}
				break;
			}
		}
	}

	private void _173B(object A_0, EventArgs A_1)
	{
		while (true)
		{
			if (true)
			{
			}
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!flag)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					((Control)(object)this.m__1718).Text = key.numberstr;
					num = 0;
					continue;
				case 0:
					return;
				}
				break;
			}
		}
	}

	private void _173A(object A_0, EventArgs A_1)
	{
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!flag)
					{
						if (true)
						{
						}
						num = 2;
						continue;
					}
					return;
				case 2:
					((Control)(object)ឦ).Text = key.numberstr;
					num = 0;
					continue;
				case 0:
					return;
				}
				break;
			}
		}
	}

	private void _1739(object A_0, EventArgs A_1)
	{
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!flag)
					{
						if (true)
						{
						}
						num = 2;
						continue;
					}
					return;
				case 2:
					((Control)(object)ឤ).Text = key.numberstr;
					num = 0;
					continue;
				case 0:
					return;
				}
				break;
			}
		}
	}

	private void _1738(object A_0, EventArgs A_1)
	{
		while (true)
		{
			if (true)
			{
			}
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!flag)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					((Control)(object)អ).Text = key.numberstr;
					num = 1;
					continue;
				case 1:
					return;
				}
				break;
			}
		}
	}

	private void _1737(object A_0, EventArgs A_1)
	{
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (true)
					{
					}
					if (!flag)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					((Control)(object)ហ).Text = key.numberstr;
					num = 1;
					continue;
				case 1:
					return;
				}
				break;
			}
		}
	}

	private void _1736(object A_0, EventArgs A_1)
	{
		if (true)
		{
		}
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!flag)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					((Control)(object)ឞ).Text = key.numberstr;
					num = 1;
					continue;
				case 1:
					return;
				}
				break;
			}
		}
	}

	private void _1735(object A_0, EventArgs A_1)
	{
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			if (true)
			{
			}
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!flag)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					((Control)(object)វ).Text = key.numberstr;
					num = 0;
					continue;
				case 0:
					return;
				}
				break;
			}
		}
	}

	private void _1734(object A_0, EventArgs A_1)
	{
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!flag)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					((Control)(object)រ).Text = key.numberstr;
					num = 0;
					continue;
				case 0:
					if (1 == 0)
					{
					}
					return;
				}
				break;
			}
		}
	}

	private void _1733(object A_0, EventArgs A_1)
	{
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 0;
			while (true)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 0:
					if (!flag)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					((Control)(object)ម).Text = key.numberstr;
					num = 1;
					continue;
				case 1:
					return;
				}
				break;
			}
		}
	}

	private void _1732(object A_0, EventArgs A_1)
	{
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!flag)
					{
						if (true)
						{
						}
						num = 1;
						continue;
					}
					return;
				case 1:
					((Control)(object)ឆ).Text = key.numberstr;
					num = 0;
					continue;
				case 0:
					return;
				}
				break;
			}
		}
	}

	private void ᜱ(object A_0, EventArgs A_1)
	{
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!flag)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					if (true)
					{
					}
					((Control)(object)គ).Text = key.numberstr;
					num = 1;
					continue;
				case 1:
					return;
				}
				break;
			}
		}
	}

	private void ᜰ(object A_0, EventArgs A_1)
	{
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!flag)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					if (true)
					{
					}
					((Control)(object)ᝪ).Text = key.numberstr;
					num = 0;
					continue;
				case 0:
					return;
				}
				break;
			}
		}
	}

	private void ᜯ(object A_0, EventArgs A_1)
	{
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (true)
					{
					}
					if (!flag)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					((Control)(object)ព).Text = key.numberstr;
					num = 1;
					continue;
				case 1:
					return;
				}
				break;
			}
		}
	}

	private void ᜮ(object A_0, EventArgs A_1)
	{
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			if (true)
			{
			}
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!flag)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					((Control)(object)ប).Text = key.numberstr;
					num = 1;
					continue;
				case 1:
					return;
				}
				break;
			}
		}
	}

	private void ᜭ(object A_0, EventArgs A_1)
	{
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			if (true)
			{
			}
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!flag)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					((Control)(object)ធ).Text = key.numberstr;
					num = 1;
					continue;
				case 1:
					return;
				}
				break;
			}
		}
	}

	private void ᜬ(object A_0, EventArgs A_1)
	{
		while (true)
		{
			if (true)
			{
			}
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!flag)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					((Control)(object)ថ).Text = key.numberstr;
					num = 2;
					continue;
				case 2:
					return;
				}
				break;
			}
		}
	}

	private void ᜫ(object A_0, EventArgs A_1)
	{
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			if (true)
			{
			}
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!flag)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					((Control)(object)ណ).Text = key.numberstr;
					num = 2;
					continue;
				case 2:
					return;
				}
				break;
			}
		}
	}

	private void ᜪ(object A_0, EventArgs A_1)
	{
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!flag)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					((Control)(object)ឌ).Text = key.numberstr;
					if (true)
					{
					}
					num = 0;
					continue;
				case 0:
					return;
				}
				break;
			}
		}
	}

	private void ᜩ(object A_0, EventArgs A_1)
	{
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!flag)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					((Control)(object)ដ).Text = key.numberstr;
					num = 0;
					continue;
				case 0:
					if (1 == 0)
					{
					}
					return;
				}
				break;
			}
		}
	}

	private void ᜨ(object A_0, EventArgs A_1)
	{
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!flag)
					{
						if (true)
						{
						}
						num = 0;
						continue;
					}
					return;
				case 0:
					((Control)(object)ឈ).Text = key.numberstr;
					num = 2;
					continue;
				case 2:
					return;
				}
				break;
			}
		}
	}

	private void ᜧ(object A_0, EventArgs A_1)
	{
		while (true)
		{
			if (true)
			{
			}
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!flag)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					((Control)(object)ង).Text = key.numberstr;
					num = 0;
					continue;
				case 0:
					return;
				}
				break;
			}
		}
	}

	private void ᜦ(object A_0, EventArgs A_1)
	{
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!flag)
					{
						num = 2;
						continue;
					}
					goto case 0;
				case 2:
					((Control)(object)ក).Text = key.numberstr;
					num = 0;
					continue;
				case 0:
					if (1 == 0)
					{
					}
					return;
				}
				break;
			}
		}
	}

	private void ᜥ(object A_0, EventArgs A_1)
	{
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!flag)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					if (true)
					{
					}
					((Control)(object)ᝨ).Text = key.numberstr;
					num = 0;
					continue;
				case 0:
					return;
				}
				break;
			}
		}
	}

	private void ᜤ(object A_0, EventArgs A_1)
	{
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (true)
					{
					}
					if (!flag)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					((TextBox)A_0).Text = key.numberstr;
					num = 1;
					continue;
				case 1:
					return;
				}
				break;
			}
		}
	}

	private void ᜣ(object A_0, EventArgs A_1)
	{
		while (true)
		{
			if (true)
			{
			}
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!flag)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					((TextBox)A_0).Text = key.numberstr;
					num = 1;
					continue;
				case 1:
					return;
				}
				break;
			}
		}
	}

	private void ᜢ(object A_0, EventArgs A_1)
	{
		if (true)
		{
		}
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!flag)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					((TextBox)A_0).Text = key.numberstr;
					num = 2;
					continue;
				case 2:
					return;
				}
				break;
			}
		}
	}

	private void ᜡ(object A_0, EventArgs A_1)
	{
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!flag)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					((TextBox)A_0).Text = key.numberstr;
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

	private void ᜠ(object A_0, EventArgs A_1)
	{
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!flag)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					((TextBox)A_0).Text = key.numberstr;
					if (true)
					{
					}
					num = 1;
					continue;
				case 1:
					return;
				}
				break;
			}
		}
	}

	private void ᜟ(object A_0, EventArgs A_1)
	{
		if (true)
		{
		}
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!flag)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					((TextBox)A_0).Text = key.numberstr;
					num = 2;
					continue;
				case 2:
					return;
				}
				break;
			}
		}
	}

	private void _171E(object A_0, EventArgs A_1)
	{
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!flag)
					{
						if (true)
						{
						}
						num = 0;
						continue;
					}
					return;
				case 0:
					((TextBox)A_0).Text = key.numberstr;
					num = 2;
					continue;
				case 2:
					return;
				}
				break;
			}
		}
	}

	private void _171D(object A_0, EventArgs A_1)
	{
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!flag)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					((TextBox)A_0).Text = key.numberstr;
					if (true)
					{
					}
					num = 2;
					continue;
				case 2:
					return;
				}
				break;
			}
		}
	}

	private void _171C(object A_0, EventArgs A_1)
	{
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 1;
			while (true)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 1:
					if (!flag)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					((TextBox)A_0).Text = key.numberstr;
					num = 2;
					continue;
				case 2:
					return;
				}
				break;
			}
		}
	}

	private void _171B(object A_0, EventArgs A_1)
	{
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!flag)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					((TextBox)A_0).Text = key.numberstr;
					if (true)
					{
					}
					num = 1;
					continue;
				case 1:
					return;
				}
				break;
			}
		}
	}

	private void _171A(object A_0, EventArgs A_1)
	{
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (true)
					{
					}
					if (!flag)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					((TextBox)A_0).Text = key.numberstr;
					num = 0;
					continue;
				case 0:
					return;
				}
				break;
			}
		}
	}

	private void _1719(object A_0, EventArgs A_1)
	{
		if (true)
		{
		}
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!flag)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					((TextBox)A_0).Text = key.numberstr;
					num = 1;
					continue;
				case 1:
					return;
				}
				break;
			}
		}
	}

	private void _1718(object A_0, EventArgs A_1)
	{
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!flag)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					((TextBox)A_0).Text = key.numberstr;
					if (true)
					{
					}
					num = 2;
					continue;
				case 2:
					return;
				}
				break;
			}
		}
	}

	private void _1717(object A_0, EventArgs A_1)
	{
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!flag)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					((TextBox)A_0).Text = key.numberstr;
					if (true)
					{
					}
					num = 0;
					continue;
				case 0:
					return;
				}
				break;
			}
		}
	}

	private void _1716(object A_0, EventArgs A_1)
	{
		while (true)
		{
			if (true)
			{
			}
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!flag)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					((TextBox)A_0).Text = key.numberstr;
					num = 0;
					continue;
				case 0:
					return;
				}
				break;
			}
		}
	}

	private void _1715(object A_0, EventArgs A_1)
	{
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!flag)
					{
						if (true)
						{
						}
						num = 0;
						continue;
					}
					return;
				case 0:
					((TextBox)A_0).Text = key.numberstr;
					num = 1;
					continue;
				case 1:
					return;
				}
				break;
			}
		}
	}

	private void _1714(object A_0, EventArgs A_1)
	{
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!flag)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					((TextBox)A_0).Text = key.numberstr;
					if (true)
					{
					}
					num = 2;
					continue;
				case 2:
					return;
				}
				break;
			}
		}
	}

	private void _1713(object A_0, EventArgs A_1)
	{
		if (true)
		{
		}
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!flag)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					((TextBox)A_0).Text = key.numberstr;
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
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 2;
			while (true)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 2:
					if (!flag)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					((TextBox)A_0).Text = key.numberstr;
					num = 0;
					continue;
				case 0:
					return;
				}
				break;
			}
		}
	}

	private void ᜑ(object A_0, EventArgs A_1)
	{
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!flag)
					{
						num = 0;
						continue;
					}
					goto case 2;
				case 0:
					((TextBox)A_0).Text = key.numberstr;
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

	private void ᜐ(object A_0, EventArgs A_1)
	{
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 0;
			while (true)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 0:
					if (!flag)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					((TextBox)A_0).Text = key.numberstr;
					num = 2;
					continue;
				case 2:
					return;
				}
				break;
			}
		}
	}

	private void ᜏ(object A_0, EventArgs A_1)
	{
		while (true)
		{
			if (true)
			{
			}
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!flag)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					((TextBox)A_0).Text = key.numberstr;
					num = 0;
					continue;
				case 0:
					return;
				}
				break;
			}
		}
	}

	private void ᜎ(object A_0, EventArgs A_1)
	{
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (true)
					{
					}
					if (!flag)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					((TextBox)A_0).Text = key.numberstr;
					num = 2;
					continue;
				case 2:
					return;
				}
				break;
			}
		}
	}

	private void ᜍ(object A_0, EventArgs A_1)
	{
		while (true)
		{
			if (true)
			{
			}
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!flag)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					((TextBox)A_0).Text = key.numberstr;
					num = 2;
					continue;
				case 2:
					return;
				}
				break;
			}
		}
	}

	private void ᜌ(object A_0, EventArgs A_1)
	{
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!flag)
					{
						if (true)
						{
						}
						num = 0;
						continue;
					}
					return;
				case 0:
					((TextBox)A_0).Text = key.numberstr;
					num = 1;
					continue;
				case 1:
					return;
				}
				break;
			}
		}
	}

	private void ᜋ(object A_0, EventArgs A_1)
	{
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (true)
					{
					}
					if (!flag)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					((TextBox)A_0).Text = key.numberstr;
					num = 0;
					continue;
				case 0:
					return;
				}
				break;
			}
		}
	}

	private void ᜊ(object A_0, EventArgs A_1)
	{
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 2;
			while (true)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 2:
					if (!flag)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					((TextBox)A_0).Text = key.numberstr;
					num = 1;
					continue;
				case 1:
					return;
				}
				break;
			}
		}
	}

	private void ᜉ(object A_0, EventArgs A_1)
	{
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			if (true)
			{
			}
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!flag)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					((TextBox)A_0).Text = key.numberstr;
					num = 2;
					continue;
				case 2:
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
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!flag)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					((TextBox)A_0).Text = key.numberstr;
					num = 1;
					continue;
				case 1:
					return;
				}
				break;
			}
		}
	}

	private void ᜇ(object A_0, EventArgs A_1)
	{
		while (true)
		{
			if (true)
			{
			}
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!flag)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					((TextBox)A_0).Text = key.numberstr;
					num = 2;
					continue;
				case 2:
					return;
				}
				break;
			}
		}
	}

	private void ᜆ(object A_0, EventArgs A_1)
	{
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!flag)
					{
						if (true)
						{
						}
						num = 2;
						continue;
					}
					return;
				case 2:
					((TextBox)A_0).Text = key.numberstr;
					num = 1;
					continue;
				case 1:
					return;
				}
				break;
			}
		}
	}

	private void ᜅ(object A_0, EventArgs A_1)
	{
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (true)
					{
					}
					if (!flag)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					((TextBox)A_0).Text = key.numberstr;
					num = 1;
					continue;
				case 1:
					return;
				}
				break;
			}
		}
	}

	private void ᜄ(object A_0, EventArgs A_1)
	{
		while (true)
		{
			if (true)
			{
			}
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!flag)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					((TextBox)A_0).Text = key.numberstr;
					num = 1;
					continue;
				case 1:
					return;
				}
				break;
			}
		}
	}

	private void ᜃ(object A_0, EventArgs A_1)
	{
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!flag)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					((TextBox)A_0).Text = key.numberstr;
					num = 0;
					continue;
				case 0:
					if (1 == 0)
					{
					}
					return;
				}
				break;
			}
		}
	}

	private void ᜂ(object A_0, EventArgs A_1)
	{
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 0;
			while (true)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 0:
					if (!flag)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					((TextBox)A_0).Text = key.numberstr;
					num = 1;
					continue;
				case 1:
					return;
				}
				break;
			}
		}
	}

	private void ᜁ(object A_0, EventArgs A_1)
	{
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!flag)
					{
						num = 2;
						continue;
					}
					goto case 1;
				case 2:
					((TextBox)A_0).Text = key.numberstr;
					num = 1;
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

	private void ᜀ(object A_0, EventArgs A_1)
	{
		while (true)
		{
			Key key = new Key();
			bool flag = key.ShowDialog() != DialogResult.OK;
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (true)
					{
					}
					if (!flag)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					((TextBox)A_0).Text = key.numberstr;
					num = 1;
					continue;
				case 1:
					return;
				}
				break;
			}
		}
	}

	protected override void Dispose(bool disposing)
	{
		bool flag = default;
		while (true)
		{
			if (true)
			{
			}
			int num = 0;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 0:
					num = ((!disposing) ? 2 : 6);
					continue;
				case 6:
					num = 4;
					continue;
				case 4:
					num2 = ((this.m_ᜐ == null) ? 1 : 0);
					goto IL_006d;
				case 5:
					this.m_ᜐ.Dispose();
					num = 3;
					continue;
				case 1:
					if (!flag)
					{
						num = 5;
						continue;
					}
					goto case 3;
				case 2:
					num2 = 1;
					goto IL_006d;
				case 3:
					{
						base.Dispose(disposing);
						return;
					}
					IL_006d:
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
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected Obj, but got Unknown
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Obj, but got Unknown
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected Obj, but got Unknown
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected Obj, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected Obj, but got Unknown
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected Obj, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected Obj, but got Unknown
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected Obj, but got Unknown
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected Obj, but got Unknown
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected Obj, but got Unknown
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected Obj, but got Unknown
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected Obj, but got Unknown
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected Obj, but got Unknown
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Expected Obj, but got Unknown
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Expected Obj, but got Unknown
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Expected Obj, but got Unknown
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Expected Obj, but got Unknown
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Expected Obj, but got Unknown
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Expected Obj, but got Unknown
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Expected Obj, but got Unknown
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Expected Obj, but got Unknown
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Expected Obj, but got Unknown
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Expected Obj, but got Unknown
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Expected Obj, but got Unknown
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Expected Obj, but got Unknown
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Expected Obj, but got Unknown
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Expected Obj, but got Unknown
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Expected Obj, but got Unknown
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Expected Obj, but got Unknown
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Expected Obj, but got Unknown
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Expected Obj, but got Unknown
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Expected Obj, but got Unknown
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Expected Obj, but got Unknown
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Expected Obj, but got Unknown
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Expected Obj, but got Unknown
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Expected Obj, but got Unknown
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Expected Obj, but got Unknown
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Expected Obj, but got Unknown
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Expected Obj, but got Unknown
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Expected Obj, but got Unknown
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Expected Obj, but got Unknown
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Expected Obj, but got Unknown
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Expected Obj, but got Unknown
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Expected Obj, but got Unknown
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Expected Obj, but got Unknown
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Expected Obj, but got Unknown
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Expected Obj, but got Unknown
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Expected Obj, but got Unknown
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Expected Obj, but got Unknown
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Expected Obj, but got Unknown
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Expected Obj, but got Unknown
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Expected Obj, but got Unknown
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Expected Obj, but got Unknown
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Expected Obj, but got Unknown
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Expected Obj, but got Unknown
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Expected Obj, but got Unknown
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Expected Obj, but got Unknown
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Expected Obj, but got Unknown
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Expected Obj, but got Unknown
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Expected Obj, but got Unknown
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Expected Obj, but got Unknown
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Expected Obj, but got Unknown
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Expected Obj, but got Unknown
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Expected Obj, but got Unknown
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Expected Obj, but got Unknown
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Expected Obj, but got Unknown
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Expected Obj, but got Unknown
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Expected Obj, but got Unknown
		//IL_030a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Expected Obj, but got Unknown
		//IL_0315: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Expected Obj, but got Unknown
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_032a: Expected Obj, but got Unknown
		//IL_032b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0335: Expected Obj, but got Unknown
		//IL_0336: Unknown result type (might be due to invalid IL or missing references)
		//IL_0340: Expected Obj, but got Unknown
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Expected Obj, but got Unknown
		//IL_034c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0356: Expected Obj, but got Unknown
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_0361: Expected Obj, but got Unknown
		//IL_0362: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Expected Obj, but got Unknown
		//IL_036d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Expected Obj, but got Unknown
		//IL_0378: Unknown result type (might be due to invalid IL or missing references)
		//IL_0382: Expected Obj, but got Unknown
		//IL_0383: Unknown result type (might be due to invalid IL or missing references)
		//IL_038d: Expected Obj, but got Unknown
		//IL_038e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0398: Expected Obj, but got Unknown
		//IL_0399: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a3: Expected Obj, but got Unknown
		//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ae: Expected Obj, but got Unknown
		//IL_03af: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b9: Expected Obj, but got Unknown
		//IL_03c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ca: Expected Obj, but got Unknown
		//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d5: Expected Obj, but got Unknown
		//IL_03d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e0: Expected Obj, but got Unknown
		//IL_03e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03eb: Expected Obj, but got Unknown
		//IL_03ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f6: Expected Obj, but got Unknown
		//IL_03f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0401: Expected Obj, but got Unknown
		//IL_0402: Unknown result type (might be due to invalid IL or missing references)
		//IL_040c: Expected Obj, but got Unknown
		//IL_040d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0417: Expected Obj, but got Unknown
		//IL_0418: Unknown result type (might be due to invalid IL or missing references)
		//IL_0422: Expected Obj, but got Unknown
		//IL_0423: Unknown result type (might be due to invalid IL or missing references)
		//IL_042d: Expected Obj, but got Unknown
		//IL_042e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0438: Expected Obj, but got Unknown
		//IL_0439: Unknown result type (might be due to invalid IL or missing references)
		//IL_0443: Expected Obj, but got Unknown
		//IL_0444: Unknown result type (might be due to invalid IL or missing references)
		//IL_044e: Expected Obj, but got Unknown
		//IL_044f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0459: Expected Obj, but got Unknown
		//IL_045a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0464: Expected Obj, but got Unknown
		//IL_0465: Unknown result type (might be due to invalid IL or missing references)
		//IL_046f: Expected Obj, but got Unknown
		//IL_0470: Unknown result type (might be due to invalid IL or missing references)
		//IL_047a: Expected Obj, but got Unknown
		//IL_047b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0485: Expected Obj, but got Unknown
		//IL_0486: Unknown result type (might be due to invalid IL or missing references)
		//IL_0490: Expected Obj, but got Unknown
		//IL_0491: Unknown result type (might be due to invalid IL or missing references)
		//IL_049b: Expected Obj, but got Unknown
		//IL_049c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a6: Expected Obj, but got Unknown
		//IL_04a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b1: Expected Obj, but got Unknown
		//IL_04b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bc: Expected Obj, but got Unknown
		//IL_04bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c7: Expected Obj, but got Unknown
		//IL_04c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d2: Expected Obj, but got Unknown
		//IL_04d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dd: Expected Obj, but got Unknown
		//IL_04de: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e8: Expected Obj, but got Unknown
		//IL_04e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f3: Expected Obj, but got Unknown
		//IL_04f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fe: Expected Obj, but got Unknown
		//IL_04ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0509: Expected Obj, but got Unknown
		//IL_050a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0514: Expected Obj, but got Unknown
		//IL_0515: Unknown result type (might be due to invalid IL or missing references)
		//IL_051f: Expected Obj, but got Unknown
		//IL_0520: Unknown result type (might be due to invalid IL or missing references)
		//IL_052a: Expected Obj, but got Unknown
		//IL_052b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0535: Expected Obj, but got Unknown
		//IL_0536: Unknown result type (might be due to invalid IL or missing references)
		//IL_0540: Expected Obj, but got Unknown
		//IL_0541: Unknown result type (might be due to invalid IL or missing references)
		//IL_054b: Expected Obj, but got Unknown
		//IL_054c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0556: Expected Obj, but got Unknown
		//IL_0557: Unknown result type (might be due to invalid IL or missing references)
		//IL_0561: Expected Obj, but got Unknown
		//IL_0562: Unknown result type (might be due to invalid IL or missing references)
		//IL_056c: Expected Obj, but got Unknown
		//IL_056d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0577: Expected Obj, but got Unknown
		//IL_0578: Unknown result type (might be due to invalid IL or missing references)
		//IL_0582: Expected Obj, but got Unknown
		//IL_0583: Unknown result type (might be due to invalid IL or missing references)
		//IL_058d: Expected Obj, but got Unknown
		//IL_058e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0598: Expected Obj, but got Unknown
		//IL_0599: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a3: Expected Obj, but got Unknown
		//IL_05a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ae: Expected Obj, but got Unknown
		//IL_05af: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b9: Expected Obj, but got Unknown
		//IL_05ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c4: Expected Obj, but got Unknown
		//IL_05c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cf: Expected Obj, but got Unknown
		//IL_05d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05da: Expected Obj, but got Unknown
		//IL_05db: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e5: Expected Obj, but got Unknown
		//IL_05e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f0: Expected Obj, but got Unknown
		//IL_05f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fb: Expected Obj, but got Unknown
		//IL_05fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0606: Expected Obj, but got Unknown
		//IL_0607: Unknown result type (might be due to invalid IL or missing references)
		//IL_0611: Expected Obj, but got Unknown
		//IL_0612: Unknown result type (might be due to invalid IL or missing references)
		//IL_061c: Expected Obj, but got Unknown
		//IL_061d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0627: Expected Obj, but got Unknown
		//IL_0628: Unknown result type (might be due to invalid IL or missing references)
		//IL_0632: Expected Obj, but got Unknown
		//IL_0633: Unknown result type (might be due to invalid IL or missing references)
		//IL_063d: Expected Obj, but got Unknown
		//IL_063e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0648: Expected Obj, but got Unknown
		//IL_0649: Unknown result type (might be due to invalid IL or missing references)
		//IL_0653: Expected Obj, but got Unknown
		//IL_0654: Unknown result type (might be due to invalid IL or missing references)
		//IL_065e: Expected Obj, but got Unknown
		//IL_065f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0669: Expected Obj, but got Unknown
		//IL_066a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0674: Expected Obj, but got Unknown
		//IL_0675: Unknown result type (might be due to invalid IL or missing references)
		//IL_067f: Expected Obj, but got Unknown
		//IL_0680: Unknown result type (might be due to invalid IL or missing references)
		//IL_068a: Expected Obj, but got Unknown
		//IL_068b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0695: Expected Obj, but got Unknown
		//IL_0696: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a0: Expected Obj, but got Unknown
		//IL_06a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ab: Expected Obj, but got Unknown
		//IL_06ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b6: Expected Obj, but got Unknown
		//IL_06b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c1: Expected Obj, but got Unknown
		//IL_06c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cc: Expected Obj, but got Unknown
		//IL_06cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d7: Expected Obj, but got Unknown
		//IL_06d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e2: Expected Obj, but got Unknown
		//IL_06e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ed: Expected Obj, but got Unknown
		//IL_06ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f8: Expected Obj, but got Unknown
		//IL_06f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0703: Expected Obj, but got Unknown
		//IL_0704: Unknown result type (might be due to invalid IL or missing references)
		//IL_070e: Expected Obj, but got Unknown
		//IL_070f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0719: Expected Obj, but got Unknown
		//IL_071a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0724: Expected Obj, but got Unknown
		//IL_072b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0735: Expected Obj, but got Unknown
		//IL_0736: Unknown result type (might be due to invalid IL or missing references)
		//IL_0740: Expected Obj, but got Unknown
		//IL_0741: Unknown result type (might be due to invalid IL or missing references)
		//IL_074b: Expected Obj, but got Unknown
		//IL_074c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0756: Expected Obj, but got Unknown
		//IL_0757: Unknown result type (might be due to invalid IL or missing references)
		//IL_0761: Expected Obj, but got Unknown
		//IL_0762: Unknown result type (might be due to invalid IL or missing references)
		//IL_076c: Expected Obj, but got Unknown
		//IL_076d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0777: Expected Obj, but got Unknown
		//IL_0778: Unknown result type (might be due to invalid IL or missing references)
		//IL_0782: Expected Obj, but got Unknown
		//IL_0783: Unknown result type (might be due to invalid IL or missing references)
		//IL_078d: Expected Obj, but got Unknown
		//IL_078e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0798: Expected Obj, but got Unknown
		//IL_0799: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a3: Expected Obj, but got Unknown
		//IL_07a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ae: Expected Obj, but got Unknown
		//IL_07af: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b9: Expected Obj, but got Unknown
		//IL_07ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c4: Expected Obj, but got Unknown
		//IL_07c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07cf: Expected Obj, but got Unknown
		//IL_07d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07da: Expected Obj, but got Unknown
		//IL_07db: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e5: Expected Obj, but got Unknown
		//IL_07e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f0: Expected Obj, but got Unknown
		//IL_07f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fb: Expected Obj, but got Unknown
		//IL_07fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0806: Expected Obj, but got Unknown
		//IL_0807: Unknown result type (might be due to invalid IL or missing references)
		//IL_0811: Expected Obj, but got Unknown
		//IL_0812: Unknown result type (might be due to invalid IL or missing references)
		//IL_081c: Expected Obj, but got Unknown
		//IL_081d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0827: Expected Obj, but got Unknown
		//IL_0828: Unknown result type (might be due to invalid IL or missing references)
		//IL_0832: Expected Obj, but got Unknown
		//IL_0833: Unknown result type (might be due to invalid IL or missing references)
		//IL_083d: Expected Obj, but got Unknown
		//IL_083e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0848: Expected Obj, but got Unknown
		//IL_0849: Unknown result type (might be due to invalid IL or missing references)
		//IL_0853: Expected Obj, but got Unknown
		//IL_0854: Unknown result type (might be due to invalid IL or missing references)
		//IL_085e: Expected Obj, but got Unknown
		//IL_085f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0869: Expected Obj, but got Unknown
		//IL_086a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0874: Expected Obj, but got Unknown
		//IL_0875: Unknown result type (might be due to invalid IL or missing references)
		//IL_087f: Expected Obj, but got Unknown
		//IL_0880: Unknown result type (might be due to invalid IL or missing references)
		//IL_088a: Expected Obj, but got Unknown
		//IL_088b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0895: Expected Obj, but got Unknown
		//IL_0896: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a0: Expected Obj, but got Unknown
		//IL_08a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ab: Expected Obj, but got Unknown
		//IL_08ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b6: Expected Obj, but got Unknown
		//IL_08b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c1: Expected Obj, but got Unknown
		//IL_08c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_08cc: Expected Obj, but got Unknown
		//IL_08cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d7: Expected Obj, but got Unknown
		//IL_08d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e2: Expected Obj, but got Unknown
		//IL_08e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ed: Expected Obj, but got Unknown
		//IL_08ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f8: Expected Obj, but got Unknown
		//IL_08f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0903: Expected Obj, but got Unknown
		//IL_0904: Unknown result type (might be due to invalid IL or missing references)
		//IL_090e: Expected Obj, but got Unknown
		//IL_090f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0919: Expected Obj, but got Unknown
		//IL_091a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0924: Expected Obj, but got Unknown
		//IL_0925: Unknown result type (might be due to invalid IL or missing references)
		//IL_092f: Expected Obj, but got Unknown
		//IL_0930: Unknown result type (might be due to invalid IL or missing references)
		//IL_093a: Expected Obj, but got Unknown
		//IL_093b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0945: Expected Obj, but got Unknown
		//IL_0946: Unknown result type (might be due to invalid IL or missing references)
		//IL_0950: Expected Obj, but got Unknown
		//IL_0951: Unknown result type (might be due to invalid IL or missing references)
		//IL_095b: Expected Obj, but got Unknown
		//IL_095c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0966: Expected Obj, but got Unknown
		//IL_0967: Unknown result type (might be due to invalid IL or missing references)
		//IL_0971: Expected Obj, but got Unknown
		//IL_0972: Unknown result type (might be due to invalid IL or missing references)
		//IL_097c: Expected Obj, but got Unknown
		//IL_097d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0987: Expected Obj, but got Unknown
		//IL_0988: Unknown result type (might be due to invalid IL or missing references)
		//IL_0992: Expected Obj, but got Unknown
		//IL_0993: Unknown result type (might be due to invalid IL or missing references)
		//IL_099d: Expected Obj, but got Unknown
		//IL_099e: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a8: Expected Obj, but got Unknown
		//IL_09a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b3: Expected Obj, but got Unknown
		//IL_09b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_09be: Expected Obj, but got Unknown
		//IL_09bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c9: Expected Obj, but got Unknown
		//IL_09ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d4: Expected Obj, but got Unknown
		//IL_09d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_09df: Expected Obj, but got Unknown
		//IL_09e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ea: Expected Obj, but got Unknown
		//IL_09eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f5: Expected Obj, but got Unknown
		//IL_09f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a00: Expected Obj, but got Unknown
		//IL_0a01: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a0b: Expected Obj, but got Unknown
		//IL_0a0c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a16: Expected Obj, but got Unknown
		//IL_0a17: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a21: Expected Obj, but got Unknown
		//IL_0a22: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a2c: Expected Obj, but got Unknown
		//IL_0a2d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a37: Expected Obj, but got Unknown
		//IL_0a38: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a42: Expected Obj, but got Unknown
		//IL_0a43: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a4d: Expected Obj, but got Unknown
		//IL_0a4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a58: Expected Obj, but got Unknown
		//IL_0a59: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a63: Expected Obj, but got Unknown
		//IL_0a64: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a6e: Expected Obj, but got Unknown
		//IL_0a6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a79: Expected Obj, but got Unknown
		//IL_0a7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a84: Expected Obj, but got Unknown
		//IL_0a85: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a8f: Expected Obj, but got Unknown
		//IL_0a90: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a9a: Expected Obj, but got Unknown
		//IL_0a9b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa5: Expected Obj, but got Unknown
		//IL_0aa6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab0: Expected Obj, but got Unknown
		//IL_0ab1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0abb: Expected Obj, but got Unknown
		//IL_0abc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac6: Expected Obj, but got Unknown
		//IL_0ac7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad1: Expected Obj, but got Unknown
		//IL_0ad2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0adc: Expected Obj, but got Unknown
		//IL_0add: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae7: Expected Obj, but got Unknown
		//IL_0ae8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af2: Expected Obj, but got Unknown
		//IL_0af3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0afd: Expected Obj, but got Unknown
		//IL_0afe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b08: Expected Obj, but got Unknown
		//IL_0b09: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b13: Expected Obj, but got Unknown
		//IL_0b14: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b1e: Expected Obj, but got Unknown
		//IL_0b1f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b29: Expected Obj, but got Unknown
		//IL_0b30: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b3a: Expected Obj, but got Unknown
		int a_ = 0;
		if (true)
		{
		}
		this.m_ᜐ = new Container();
		this.m_ᜑ = new LabelX();
		this.m__1712 = new LabelX();
		this.m__1713 = new LabelX();
		this.m__1714 = new LabelX();
		this.m__1715 = new LabelX();
		this.m__1716 = new TabControl();
		ឩ = new TabControlPanel();
		_1806 = new TextBoxX();
		_1807 = new LabelX();
		_1808 = new TextBoxX();
		_1809 = new LabelX();
		_1802 = new TextBoxX();
		_1803 = new LabelX();
		_1804 = new TextBoxX();
		_1805 = new LabelX();
		_17EE = new TextBoxX();
		_17EF = new LabelX();
		_17F0 = new TextBoxX();
		_17F1 = new LabelX();
		ឪ = new ButtonX();
		ឫ = new TextBoxX();
		ឬ = new LabelX();
		ឭ = new TextBoxX();
		ឮ = new LabelX();
		ឯ = new LabelX();
		ឰ = new LabelX();
		ឱ = new LabelX();
		ឲ = new LabelX();
		ឳ = new LabelX();
		_17B4 = new LabelX();
		_17B5 = new LabelX();
		_17B6 = new LabelX();
		_17B7 = new LabelX();
		_17B8 = new LabelX();
		_17B9 = new LabelX();
		_17BA = new LabelX();
		_17BB = new LabelX();
		_17BC = new LabelX();
		_17BD = new LabelX();
		_17BE = new LabelX();
		_17BF = new LabelX();
		_17C0 = new LabelX();
		_17C1 = new LabelX();
		_17C2 = new LabelX();
		_17C3 = new TextBoxX();
		_17C4 = new LabelX();
		_17C5 = new TextBoxX();
		_17C6 = new LabelX();
		_17C7 = new TextBoxX();
		_17C8 = new LabelX();
		_17C9 = new TextBoxX();
		_17CA = new LabelX();
		_17CB = new TextBoxX();
		_17CC = new LabelX();
		_17CD = new TextBoxX();
		_17CE = new LabelX();
		_17CF = new TextBoxX();
		_17D0 = new LabelX();
		_17D1 = new TextBoxX();
		_17D2 = new LabelX();
		_17D3 = new TextBoxX();
		_17D4 = new LabelX();
		_17D5 = new TextBoxX();
		_17D6 = new LabelX();
		ៗ = new TextBoxX();
		_17D8 = new LabelX();
		_17D9 = new TextBoxX();
		_17DA = new LabelX();
		_17DB = new TextBoxX();
		ៜ = new LabelX();
		_17DD = new TextBoxX();
		_17DE = new LabelX();
		_17DF = new TextBoxX();
		_០ = new LabelX();
		_១ = new TextBoxX();
		_២ = new LabelX();
		_៣ = new TextBoxX();
		_៤ = new LabelX();
		_៥ = new TextBoxX();
		_៦ = new LabelX();
		_៧ = new TextBoxX();
		_៨ = new LabelX();
		_៩ = new TextBoxX();
		_17EA = new LabelX();
		_17EB = new TabItem(this.m_ᜐ);
		ᝦ = new TabControlPanel();
		_180A = new TextBoxX();
		_180B = new LabelX();
		_180C = new TextBoxX();
		_180D = new LabelX();
		_17FE = new TextBoxX();
		_17FF = new LabelX();
		_1800 = new TextBoxX();
		_1801 = new LabelX();
		_17F2 = new TextBoxX();
		_17F3 = new LabelX();
		_17F4 = new TextBoxX();
		_17F5 = new LabelX();
		ឨ = new ButtonX();
		ᝨ = new TextBoxX();
		ᝩ = new LabelX();
		ᝪ = new TextBoxX();
		ᝫ = new LabelX();
		ᝬ = new LabelX();
		_176D = new LabelX();
		ᝮ = new LabelX();
		ᝯ = new LabelX();
		ᝰ = new LabelX();
		_1771 = new LabelX();
		_1772 = new LabelX();
		_1773 = new LabelX();
		_1774 = new LabelX();
		_1775 = new LabelX();
		_1776 = new LabelX();
		_1777 = new LabelX();
		_1778 = new LabelX();
		_1779 = new LabelX();
		_177A = new LabelX();
		_177B = new LabelX();
		_177C = new LabelX();
		_177D = new LabelX();
		_177E = new LabelX();
		_177F = new LabelX();
		ក = new TextBoxX();
		ខ = new LabelX();
		គ = new TextBoxX();
		ឃ = new LabelX();
		ង = new TextBoxX();
		ច = new LabelX();
		ឆ = new TextBoxX();
		ជ = new LabelX();
		ឈ = new TextBoxX();
		ញ = new LabelX();
		ដ = new TextBoxX();
		ឋ = new LabelX();
		ឌ = new TextBoxX();
		ឍ = new LabelX();
		ណ = new TextBoxX();
		ត = new LabelX();
		ថ = new TextBoxX();
		ទ = new LabelX();
		ធ = new TextBoxX();
		ន = new LabelX();
		ប = new TextBoxX();
		ផ = new LabelX();
		ព = new TextBoxX();
		ភ = new LabelX();
		ម = new TextBoxX();
		យ = new LabelX();
		រ = new TextBoxX();
		ល = new LabelX();
		វ = new TextBoxX();
		ឝ = new LabelX();
		ឞ = new TextBoxX();
		ស = new LabelX();
		ហ = new TextBoxX();
		ឡ = new LabelX();
		អ = new TextBoxX();
		ឣ = new LabelX();
		ឤ = new TextBoxX();
		ឥ = new LabelX();
		ឦ = new TextBoxX();
		ឧ = new LabelX();
		ᝧ = new TabItem(this.m_ᜐ);
		this.m__1717 = new TabControlPanel();
		_180E = new TextBoxX();
		_180F = new LabelX();
		_᠐ = new TextBoxX();
		_᠑ = new LabelX();
		_17FA = new TextBoxX();
		_17FB = new LabelX();
		_17FC = new TextBoxX();
		_17FD = new LabelX();
		_17F6 = new TextBoxX();
		_17F7 = new LabelX();
		_17F8 = new TextBoxX();
		_17F9 = new LabelX();
		_17EC = new ButtonX();
		_17ED = new ButtonX();
		this.m__1718 = new TextBoxX();
		this.m__1719 = new LabelX();
		this.m__171A = new LabelX();
		this.m__171B = new TextBoxX();
		this.m__171C = new LabelX();
		this.m__171D = new LabelX();
		this.m__171E = new TextBoxX();
		this.m_ᜟ = new LabelX();
		this.m_ᜠ = new LabelX();
		this.m_ᜡ = new TextBoxX();
		this.m_ᜢ = new LabelX();
		this.m_ᜣ = new TextBoxX();
		this.m_ᜤ = new LabelX();
		this.m_ᜥ = new LabelX();
		this.m_ᜦ = new TextBoxX();
		this.m_ᜧ = new LabelX();
		this.m_ᜨ = new LabelX();
		this.m_ᜩ = new LabelX();
		this.m_ᜪ = new LabelX();
		this.m_ᜫ = new LabelX();
		this.m_ᜬ = new LabelX();
		this.m_ᜭ = new LabelX();
		this.m_ᜮ = new LabelX();
		this.m_ᜯ = new LabelX();
		this.m_ᜰ = new LabelX();
		this.m_ᜱ = new LabelX();
		this.m__1732 = new TextBoxX();
		this.m__1733 = new LabelX();
		this.m__1734 = new LabelX();
		this.m__1735 = new TextBoxX();
		this.m__1736 = new LabelX();
		this.m__1737 = new TextBoxX();
		this.m__1738 = new LabelX();
		this.m__1739 = new LabelX();
		this.m__173A = new TextBoxX();
		this.m__173B = new LabelX();
		this.m__173C = new ButtonX();
		this.m__173D = new TextBoxX();
		this.m__173E = new LabelX();
		this.m__173F = new TextBoxX();
		this.m_ᝀ = new LabelX();
		this.m_ᝁ = new TextBoxX();
		this.m_ᝂ = new LabelX();
		this.m_ᝃ = new TextBoxX();
		this.m_ᝄ = new LabelX();
		this.m_ᝅ = new TextBoxX();
		this.m_ᝆ = new LabelX();
		this.m_ᝇ = new TextBoxX();
		this.m_ᝈ = new LabelX();
		this.m_ᝉ = new TextBoxX();
		this.m_ᝊ = new LabelX();
		this.m_ᝋ = new TextBoxX();
		this.m_ᝌ = new LabelX();
		this.m_ᝍ = new LabelX();
		this.m_ᝎ = new TextBoxX();
		this.m_ᝏ = new LabelX();
		this.m_ᝐ = new LabelX();
		this.m_ᝑ = new TextBoxX();
		this.m__1752 = new LabelX();
		this.m__1753 = new LabelX();
		this.m__1754 = new TextBoxX();
		this.m__1755 = new LabelX();
		this.m__1756 = new LabelX();
		this.m__1757 = new TextBoxX();
		this.m__1758 = new LabelX();
		this.m__1759 = new LabelX();
		_175A = new TextBoxX();
		_175B = new LabelX();
		_175C = new LabelX();
		_175D = new TextBoxX();
		_175E = new LabelX();
		_175F = new LabelX();
		ᝠ = new TextBoxX();
		ᝡ = new LabelX();
		ᝢ = new LabelX();
		ᝣ = new TextBoxX();
		ᝤ = new LabelX();
		ᝥ = new TabItem(this.m_ᜐ);
		((ISupportInitialize)this.m__1716).BeginInit();
		((Control)(object)this.m__1716).SuspendLayout();
		((Control)(object)ឩ).SuspendLayout();
		((Control)(object)ᝦ).SuspendLayout();
		((Control)(object)this.m__1717).SuspendLayout();
		SuspendLayout();
		((BaseItemControl)this.m_ᜑ).BackgroundStyle.Class = "";
		((BaseItemControl)this.m_ᜑ).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)this.m_ᜑ).Location = new Point(638, 339);
		((Control)(object)this.m_ᜑ).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\uf8c9ﳋ", a_);
		((Control)(object)this.m_ᜑ).Size = new Size(37, 23);
		((Control)(object)this.m_ᜑ).TabIndex = 139;
		((BaseItemControl)this.m__1712).BackgroundStyle.Class = "";
		((BaseItemControl)this.m__1712).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)this.m__1712).Location = new Point(639, 325);
		((Control)(object)this.m__1712).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇ﻉ\ufdcb", a_);
		((Control)(object)this.m__1712).Size = new Size(37, 23);
		((Control)(object)this.m__1712).TabIndex = 150;
		((BaseItemControl)this.m__1713).BackgroundStyle.Class = "";
		((BaseItemControl)this.m__1713).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)this.m__1713).Location = new Point(639, 401);
		((Control)(object)this.m__1713).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇ﻉﻋ", a_);
		((Control)(object)this.m__1713).Size = new Size(37, 23);
		((Control)(object)this.m__1713).TabIndex = 162;
		((BaseItemControl)this.m__1714).BackgroundStyle.Class = "";
		((BaseItemControl)this.m__1714).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)this.m__1714).Location = new Point(639, 327);
		((Control)(object)this.m__1714).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇ﻉ溜", a_);
		((Control)(object)this.m__1714).Size = new Size(37, 23);
		((Control)(object)this.m__1714).TabIndex = 174;
		((BaseItemControl)this.m__1715).BackgroundStyle.Class = "";
		((BaseItemControl)this.m__1715).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)this.m__1715).Location = new Point(639, 356);
		((Control)(object)this.m__1715).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇ﻉ頋", a_);
		((Control)(object)this.m__1715).Size = new Size(37, 23);
		((Control)(object)this.m__1715).TabIndex = 173;
		((Control)(object)this.m__1716).BackColor = Color.Transparent;
		this.m__1716.CanReorderTabs = true;
		((Control)(object)this.m__1716).Controls.Add((Control)(object)ឩ);
		((Control)(object)this.m__1716).Controls.Add((Control)(object)ᝦ);
		((Control)(object)this.m__1716).Controls.Add((Control)(object)this.m__1717);
		((Control)(object)this.m__1716).Dock = DockStyle.Fill;
		((Control)(object)this.m__1716).Location = new Point(0, 0);
		((Control)(object)this.m__1716).Name = IniFile.b("쪽ꆿꃁ蟃꧅ꛇ뻉뻋ꇍ볏\ue3d1", a_);
		this.m__1716.SelectedTabFont = new Font(IniFile.b("㗦鏰", a_), 9f, FontStyle.Bold);
		this.m__1716.SelectedTabIndex = 0;
		((Control)(object)this.m__1716).Size = new Size(544, 506);
		((Control)(object)this.m__1716).TabIndex = 175;
		this.m__1716.TabLayoutType = (eTabLayoutType)1;
		this.m__1716.Tabs.Add(ᝥ);
		this.m__1716.Tabs.Add(ᝧ);
		this.m__1716.Tabs.Add(_17EB);
		((Control)(object)this.m__1716).Text = IniFile.b("쪽ꆿꃁ蟃꧅ꛇ뻉뻋ꇍ볏\ue3d1", a_);
		((Control)(object)ឩ).Controls.Add((Control)(object)_1806);
		((Control)(object)ឩ).Controls.Add((Control)(object)_1807);
		((Control)(object)ឩ).Controls.Add((Control)(object)_1808);
		((Control)(object)ឩ).Controls.Add((Control)(object)_1809);
		((Control)(object)ឩ).Controls.Add((Control)(object)_1802);
		((Control)(object)ឩ).Controls.Add((Control)(object)_1803);
		((Control)(object)ឩ).Controls.Add((Control)(object)_1804);
		((Control)(object)ឩ).Controls.Add((Control)(object)_1805);
		((Control)(object)ឩ).Controls.Add((Control)(object)_17EE);
		((Control)(object)ឩ).Controls.Add((Control)(object)_17EF);
		((Control)(object)ឩ).Controls.Add((Control)(object)_17F0);
		((Control)(object)ឩ).Controls.Add((Control)(object)_17F1);
		((Control)(object)ឩ).Controls.Add((Control)(object)ឪ);
		((Control)(object)ឩ).Controls.Add((Control)(object)ឫ);
		((Control)(object)ឩ).Controls.Add((Control)(object)ឬ);
		((Control)(object)ឩ).Controls.Add((Control)(object)ឭ);
		((Control)(object)ឩ).Controls.Add((Control)(object)ឮ);
		((Control)(object)ឩ).Controls.Add((Control)(object)ឯ);
		((Control)(object)ឩ).Controls.Add((Control)(object)ឰ);
		((Control)(object)ឩ).Controls.Add((Control)(object)ឱ);
		((Control)(object)ឩ).Controls.Add((Control)(object)ឲ);
		((Control)(object)ឩ).Controls.Add((Control)(object)ឳ);
		((Control)(object)ឩ).Controls.Add((Control)(object)_17B4);
		((Control)(object)ឩ).Controls.Add((Control)(object)_17B5);
		((Control)(object)ឩ).Controls.Add((Control)(object)_17B6);
		((Control)(object)ឩ).Controls.Add((Control)(object)_17B7);
		((Control)(object)ឩ).Controls.Add((Control)(object)_17B8);
		((Control)(object)ឩ).Controls.Add((Control)(object)_17B9);
		((Control)(object)ឩ).Controls.Add((Control)(object)_17BA);
		((Control)(object)ឩ).Controls.Add((Control)(object)_17BB);
		((Control)(object)ឩ).Controls.Add((Control)(object)_17BC);
		((Control)(object)ឩ).Controls.Add((Control)(object)_17BD);
		((Control)(object)ឩ).Controls.Add((Control)(object)_17BE);
		((Control)(object)ឩ).Controls.Add((Control)(object)_17BF);
		((Control)(object)ឩ).Controls.Add((Control)(object)_17C0);
		((Control)(object)ឩ).Controls.Add((Control)(object)_17C1);
		((Control)(object)ឩ).Controls.Add((Control)(object)_17C2);
		((Control)(object)ឩ).Controls.Add((Control)(object)_17C3);
		((Control)(object)ឩ).Controls.Add((Control)(object)_17C4);
		((Control)(object)ឩ).Controls.Add((Control)(object)_17C5);
		((Control)(object)ឩ).Controls.Add((Control)(object)_17C6);
		((Control)(object)ឩ).Controls.Add((Control)(object)_17C7);
		((Control)(object)ឩ).Controls.Add((Control)(object)_17C8);
		((Control)(object)ឩ).Controls.Add((Control)(object)_17C9);
		((Control)(object)ឩ).Controls.Add((Control)(object)_17CA);
		((Control)(object)ឩ).Controls.Add((Control)(object)_17CB);
		((Control)(object)ឩ).Controls.Add((Control)(object)_17CC);
		((Control)(object)ឩ).Controls.Add((Control)(object)_17CD);
		((Control)(object)ឩ).Controls.Add((Control)(object)_17CE);
		((Control)(object)ឩ).Controls.Add((Control)(object)_17CF);
		((Control)(object)ឩ).Controls.Add((Control)(object)_17D0);
		((Control)(object)ឩ).Controls.Add((Control)(object)_17D1);
		((Control)(object)ឩ).Controls.Add((Control)(object)_17D2);
		((Control)(object)ឩ).Controls.Add((Control)(object)_17D3);
		((Control)(object)ឩ).Controls.Add((Control)(object)_17D4);
		((Control)(object)ឩ).Controls.Add((Control)(object)_17D5);
		((Control)(object)ឩ).Controls.Add((Control)(object)_17D6);
		((Control)(object)ឩ).Controls.Add((Control)(object)ៗ);
		((Control)(object)ឩ).Controls.Add((Control)(object)_17D8);
		((Control)(object)ឩ).Controls.Add((Control)(object)_17D9);
		((Control)(object)ឩ).Controls.Add((Control)(object)_17DA);
		((Control)(object)ឩ).Controls.Add((Control)(object)_17DB);
		((Control)(object)ឩ).Controls.Add((Control)(object)ៜ);
		((Control)(object)ឩ).Controls.Add((Control)(object)_17DD);
		((Control)(object)ឩ).Controls.Add((Control)(object)_17DE);
		((Control)(object)ឩ).Controls.Add((Control)(object)_17DF);
		((Control)(object)ឩ).Controls.Add((Control)(object)_០);
		((Control)(object)ឩ).Controls.Add((Control)(object)_១);
		((Control)(object)ឩ).Controls.Add((Control)(object)_២);
		((Control)(object)ឩ).Controls.Add((Control)(object)_៣);
		((Control)(object)ឩ).Controls.Add((Control)(object)_៤);
		((Control)(object)ឩ).Controls.Add((Control)(object)_៥);
		((Control)(object)ឩ).Controls.Add((Control)(object)_៦);
		((Control)(object)ឩ).Controls.Add((Control)(object)_៧);
		((Control)(object)ឩ).Controls.Add((Control)(object)_៨);
		((Control)(object)ឩ).Controls.Add((Control)(object)_៩);
		((Control)(object)ឩ).Controls.Add((Control)(object)_17EA);
		((Control)(object)ឩ).Dock = DockStyle.Fill;
		((Control)(object)ឩ).Location = new Point(0, 26);
		((Control)(object)ឩ).Name = IniFile.b("쪽ꆿꃁ蟃꧅ꛇ뻉뻋ꇍ볏苑뗓룕뷗뛙\uefdb", a_);
		((Control)(object)ឩ).Padding = new Padding(1);
		((Control)(object)ឩ).Size = new Size(544, 480);
		((PanelEx)ឩ).Style.BackColor1.Color = Color.FromArgb(142, 179, 231);
		((PanelEx)ឩ).Style.BackColor2.Color = Color.FromArgb(223, 237, 254);
		((PanelEx)ឩ).Style.Border = (eBorderType)1;
		((PanelEx)ឩ).Style.BorderColor.Color = Color.FromArgb(59, 97, 156);
		((PanelEx)ឩ).Style.BorderSide = (eBorderSide)11;
		((PanelEx)ឩ).Style.GradientAngle = 90;
		((Control)(object)ឩ).TabIndex = 3;
		ឩ.TabItem = _17EB;
		_1806.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		_1806.Border.CornerType = (eCornerType)1;
		((Control)(object)_1806).Location = new Point(350, 425);
		((Control)(object)_1806).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋\uf8cd\ue1cf\ue1d1", a_);
		((Control)(object)_1806).Size = new Size(60, 21);
		((Control)(object)_1806).TabIndex = 456;
		((Control)(object)_1807).BackColor = Color.Transparent;
		((BaseItemControl)_1807).BackgroundStyle.Class = "";
		((BaseItemControl)_1807).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_1807).Location = new Point(251, 425);
		((Control)(object)_1807).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇ﳉ\ufdcb\ufdcd", a_);
		((Control)(object)_1807).Size = new Size(86, 27);
		((Control)(object)_1807).TabIndex = 455;
		((Control)(object)_1807).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		_1808.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		_1808.Border.CornerType = (eCornerType)1;
		((Control)(object)_1808).Location = new Point(126, 427);
		((Control)(object)_1808).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋\ufbcd\ue1cf\ue1d1", a_);
		((Control)(object)_1808).Size = new Size(60, 21);
		((Control)(object)_1808).TabIndex = 454;
		((TextBoxBase)(object)_1808).Click += ᜀ;
		((Control)(object)_1809).BackColor = Color.Transparent;
		((BaseItemControl)_1809).BackgroundStyle.Class = "";
		((BaseItemControl)_1809).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_1809).Location = new Point(27, 427);
		((Control)(object)_1809).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\uffc9\ufdcb\ufdcd", a_);
		((Control)(object)_1809).Size = new Size(86, 27);
		((Control)(object)_1809).TabIndex = 453;
		((Control)(object)_1809).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		_1802.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		_1802.Border.CornerType = (eCornerType)1;
		((Control)(object)_1802).Location = new Point(350, 397);
		((Control)(object)_1802).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋\uf8cd\ue1cf\ue0d1", a_);
		((Control)(object)_1802).Size = new Size(60, 21);
		((Control)(object)_1802).TabIndex = 452;
		((Control)(object)_1803).BackColor = Color.Transparent;
		((BaseItemControl)_1803).BackgroundStyle.Class = "";
		((BaseItemControl)_1803).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_1803).Location = new Point(251, 397);
		((Control)(object)_1803).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇ﳉ\ufdcbﳍ", a_);
		((Control)(object)_1803).Size = new Size(86, 27);
		((Control)(object)_1803).TabIndex = 451;
		((Control)(object)_1803).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		_1804.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		_1804.Border.CornerType = (eCornerType)1;
		((Control)(object)_1804).Location = new Point(126, 399);
		((Control)(object)_1804).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋\ufbcd\ue1cf\ue0d1", a_);
		((Control)(object)_1804).Size = new Size(60, 21);
		((Control)(object)_1804).TabIndex = 450;
		((TextBoxBase)(object)_1804).Click += ᜁ;
		((Control)(object)_1805).BackColor = Color.Transparent;
		((BaseItemControl)_1805).BackgroundStyle.Class = "";
		((BaseItemControl)_1805).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_1805).Location = new Point(27, 399);
		((Control)(object)_1805).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\uffc9\ufdcbﳍ", a_);
		((Control)(object)_1805).Size = new Size(86, 27);
		((Control)(object)_1805).TabIndex = 449;
		((Control)(object)_1805).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		_17EE.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		_17EE.Border.CornerType = (eCornerType)1;
		((Control)(object)_17EE).Location = new Point(350, 365);
		((Control)(object)_17EE).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋\uf8cd\ue1cf\ue3d1", a_);
		((Control)(object)_17EE).Size = new Size(60, 21);
		((Control)(object)_17EE).TabIndex = 448;
		((Control)(object)_17EF).BackColor = Color.Transparent;
		((BaseItemControl)_17EF).BackgroundStyle.Class = "";
		((BaseItemControl)_17EF).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_17EF).Location = new Point(251, 365);
		((Control)(object)_17EF).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇ﳉ\ufdcbￍ", a_);
		((Control)(object)_17EF).Size = new Size(86, 27);
		((Control)(object)_17EF).TabIndex = 447;
		((Control)(object)_17EF).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		_17F0.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		_17F0.Border.CornerType = (eCornerType)1;
		((Control)(object)_17F0).Location = new Point(126, 367);
		((Control)(object)_17F0).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋\ufbcd\ue1cf\ue3d1", a_);
		((Control)(object)_17F0).Size = new Size(60, 21);
		((Control)(object)_17F0).TabIndex = 446;
		((TextBoxBase)(object)_17F0).Click += ᜂ;
		((Control)(object)_17F1).BackColor = Color.Transparent;
		((BaseItemControl)_17F1).BackgroundStyle.Class = "";
		((BaseItemControl)_17F1).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_17F1).Location = new Point(27, 367);
		((Control)(object)_17F1).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\uffc9\ufdcbￍ", a_);
		((Control)(object)_17F1).Size = new Size(86, 27);
		((Control)(object)_17F1).TabIndex = 445;
		((Control)(object)_17F1).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		((Control)(object)ឪ).AccessibleRole = AccessibleRole.PushButton;
		ឪ.ColorTable = (eButtonColor)3;
		((Control)(object)ឪ).Location = new Point(423, 430);
		((Control)(object)ឪ).Name = IniFile.b("\udcbd떿뛁냃꧅ꛇ鋉ￋ", a_);
		((Control)(object)ឪ).Size = new Size(93, 36);
		((PopupItemControl)ឪ).Style = (eDotNetBarStyle)7;
		((Control)(object)ឪ).TabIndex = 444;
		((Control)(object)ឪ).Text = IniFile.b("揲飤", a_);
		((Control)(object)ឪ).Click += _1757;
		ឫ.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		ឫ.Border.CornerType = (eCornerType)1;
		((Control)(object)ឫ).Location = new Point(350, 333);
		((Control)(object)ឫ).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋\uf8cd\ue1cf\ue2d1", a_);
		((Control)(object)ឫ).Size = new Size(60, 21);
		((Control)(object)ឫ).TabIndex = 443;
		((TextBoxBase)(object)ឫ).Click += ᜏ;
		((Control)(object)ឬ).BackColor = Color.Transparent;
		((BaseItemControl)ឬ).BackgroundStyle.Class = "";
		((BaseItemControl)ឬ).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)ឬ).Location = new Point(251, 333);
		((Control)(object)ឬ).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇ﳉ\ufdcbﻍ", a_);
		((Control)(object)ឬ).Size = new Size(86, 27);
		((Control)(object)ឬ).TabIndex = 442;
		((Control)(object)ឬ).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		ឭ.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		ឭ.Border.CornerType = (eCornerType)1;
		((Control)(object)ឭ).Location = new Point(126, 335);
		((Control)(object)ឭ).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋\ufbcd\ue1cf\ue2d1", a_);
		((Control)(object)ឭ).Size = new Size(60, 21);
		((Control)(object)ឭ).TabIndex = 441;
		((TextBoxBase)(object)ឭ).Click += _171A;
		((Control)(object)ឮ).BackColor = Color.Transparent;
		((BaseItemControl)ឮ).BackgroundStyle.Class = "";
		((BaseItemControl)ឮ).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)ឮ).Location = new Point(27, 335);
		((Control)(object)ឮ).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\uffc9\ufdcbﻍ", a_);
		((Control)(object)ឮ).Size = new Size(86, 27);
		((Control)(object)ឮ).TabIndex = 440;
		((Control)(object)ឮ).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		((Control)(object)ឯ).BackColor = Color.Transparent;
		((BaseItemControl)ឯ).BackgroundStyle.Class = "";
		((BaseItemControl)ឯ).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)ឯ).Location = new Point(430, 345);
		((Control)(object)ឯ).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\uffc9\ufdcb", a_);
		((Control)(object)ឯ).Size = new Size(37, 23);
		((Control)(object)ឯ).TabIndex = 439;
		((Control)(object)ឰ).BackColor = Color.Transparent;
		((BaseItemControl)ឰ).BackgroundStyle.Class = "";
		((BaseItemControl)ឰ).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)ឰ).Location = new Point(423, 301);
		((Control)(object)ឰ).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\uffc9ￋ", a_);
		((Control)(object)ឰ).Size = new Size(37, 23);
		((Control)(object)ឰ).TabIndex = 438;
		((Control)(object)ឱ).BackColor = Color.Transparent;
		((BaseItemControl)ឱ).BackgroundStyle.Class = "";
		((BaseItemControl)ឱ).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)ឱ).Location = new Point(423, 269);
		((Control)(object)ឱ).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\uffc9\uf8cb", a_);
		((Control)(object)ឱ).Size = new Size(37, 23);
		((Control)(object)ឱ).TabIndex = 437;
		((Control)(object)ឱ).Text = IniFile.b("펽궿", a_);
		((Control)(object)ឲ).BackColor = Color.Transparent;
		((BaseItemControl)ឲ).BackgroundStyle.Class = "";
		((BaseItemControl)ឲ).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)ឲ).Location = new Point(423, 237);
		((Control)(object)ឲ).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\uffc9溜", a_);
		((Control)(object)ឲ).Size = new Size(37, 23);
		((Control)(object)ឲ).TabIndex = 436;
		((Control)(object)ឲ).Text = IniFile.b("펽궿", a_);
		((Control)(object)ឳ).BackColor = Color.Transparent;
		((BaseItemControl)ឳ).BackgroundStyle.Class = "";
		((BaseItemControl)ឳ).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)ឳ).Location = new Point(423, 205);
		((Control)(object)ឳ).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\uffc9頋", a_);
		((Control)(object)ឳ).Size = new Size(37, 23);
		((Control)(object)ឳ).TabIndex = 435;
		((Control)(object)_17B4).BackColor = Color.Transparent;
		((BaseItemControl)_17B4).BackgroundStyle.Class = "";
		((BaseItemControl)_17B4).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_17B4).Location = new Point(423, 173);
		((Control)(object)_17B4).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\uffc9\ufbcb", a_);
		((Control)(object)_17B4).Size = new Size(37, 23);
		((Control)(object)_17B4).TabIndex = 434;
		((Control)(object)_17B4).Text = IniFile.b("펽궿\uedc1럃", a_);
		((Control)(object)_17B5).BackColor = Color.Transparent;
		((BaseItemControl)_17B5).BackgroundStyle.Class = "";
		((BaseItemControl)_17B5).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_17B5).Location = new Point(423, 141);
		((Control)(object)_17B5).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\uffc9\uf4cb", a_);
		((Control)(object)_17B5).Size = new Size(37, 23);
		((Control)(object)_17B5).TabIndex = 433;
		((Control)(object)_17B5).Text = IniFile.b("펽궿\uedc1럃", a_);
		((Control)(object)_17B6).BackColor = Color.Transparent;
		((BaseItemControl)_17B6).BackgroundStyle.Class = "";
		((BaseItemControl)_17B6).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_17B6).Location = new Point(423, 109);
		((Control)(object)_17B6).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\uffc9\uf5cb", a_);
		((Control)(object)_17B6).Size = new Size(37, 23);
		((Control)(object)_17B6).TabIndex = 432;
		((Control)(object)_17B6).Text = IniFile.b("펽궿\uedc1럃", a_);
		((Control)(object)_17B7).BackColor = Color.Transparent;
		((BaseItemControl)_17B7).BackgroundStyle.Class = "";
		((BaseItemControl)_17B7).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_17B7).Location = new Point(423, 75);
		((Control)(object)_17B7).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇ﳉﳋ", a_);
		((Control)(object)_17B7).Size = new Size(37, 23);
		((Control)(object)_17B7).TabIndex = 431;
		((Control)(object)_17B7).Text = IniFile.b("펽궿\uedc1럃", a_);
		((Control)(object)_17B8).BackColor = Color.Transparent;
		((BaseItemControl)_17B8).BackgroundStyle.Class = "";
		((BaseItemControl)_17B8).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_17B8).Location = new Point(420, 41);
		((Control)(object)_17B8).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇ﳉ\ufdcb", a_);
		((Control)(object)_17B8).Size = new Size(47, 23);
		((Control)(object)_17B8).TabIndex = 430;
		((Control)(object)_17B8).Text = IniFile.b("펽궿\uedc1럃\uecc5믇", a_);
		((Control)(object)_17B9).BackColor = Color.Transparent;
		((BaseItemControl)_17B9).BackgroundStyle.Class = "";
		((BaseItemControl)_17B9).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_17B9).Location = new Point(423, 13);
		((Control)(object)_17B9).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇ﳉﻋ", a_);
		((Control)(object)_17B9).Size = new Size(37, 23);
		((Control)(object)_17B9).TabIndex = 429;
		((Control)(object)_17B9).Text = IniFile.b("펽궿\uedc1럃", a_);
		((Control)(object)_17BA).BackColor = Color.Transparent;
		((BaseItemControl)_17BA).BackgroundStyle.Class = "";
		((BaseItemControl)_17BA).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_17BA).Location = new Point(199, 271);
		((Control)(object)_17BA).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇ﳉￋ", a_);
		((Control)(object)_17BA).Size = new Size(37, 23);
		((Control)(object)_17BA).TabIndex = 428;
		((Control)(object)_17BA).Text = IniFile.b("펽궿", a_);
		((Control)(object)_17BB).BackColor = Color.Transparent;
		((BaseItemControl)_17BB).BackgroundStyle.Class = "";
		((BaseItemControl)_17BB).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_17BB).Location = new Point(199, 237);
		((Control)(object)_17BB).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇ﳉ\uf8cb", a_);
		((Control)(object)_17BB).Size = new Size(37, 23);
		((Control)(object)_17BB).TabIndex = 427;
		((Control)(object)_17BB).Text = IniFile.b("펽궿", a_);
		((Control)(object)_17BC).BackColor = Color.Transparent;
		((BaseItemControl)_17BC).BackgroundStyle.Class = "";
		((BaseItemControl)_17BC).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_17BC).Location = new Point(199, 213);
		((Control)(object)_17BC).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇ﳉ溜", a_);
		((Control)(object)_17BC).Size = new Size(37, 23);
		((Control)(object)_17BC).TabIndex = 426;
		((Control)(object)_17BD).BackColor = Color.Transparent;
		((BaseItemControl)_17BD).BackgroundStyle.Class = "";
		((BaseItemControl)_17BD).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_17BD).Location = new Point(199, 173);
		((Control)(object)_17BD).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇ﳉ頋", a_);
		((Control)(object)_17BD).Size = new Size(37, 23);
		((Control)(object)_17BD).TabIndex = 425;
		((Control)(object)_17BD).Text = IniFile.b("펽궿\uedc1럃", a_);
		((Control)(object)_17BE).BackColor = Color.Transparent;
		((BaseItemControl)_17BE).BackgroundStyle.Class = "";
		((BaseItemControl)_17BE).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_17BE).Location = new Point(199, 141);
		((Control)(object)_17BE).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇ﳉ\ufbcb", a_);
		((Control)(object)_17BE).Size = new Size(37, 23);
		((Control)(object)_17BE).TabIndex = 424;
		((Control)(object)_17BE).Text = IniFile.b("펽궿\uedc1럃", a_);
		((Control)(object)_17BF).BackColor = Color.Transparent;
		((BaseItemControl)_17BF).BackgroundStyle.Class = "";
		((BaseItemControl)_17BF).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_17BF).Location = new Point(199, 108);
		((Control)(object)_17BF).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇ﳉ\uf4cb", a_);
		((Control)(object)_17BF).Size = new Size(37, 23);
		((Control)(object)_17BF).TabIndex = 423;
		((Control)(object)_17BF).Text = IniFile.b("펽궿\uedc1럃", a_);
		((Control)(object)_17C0).BackColor = Color.Transparent;
		((BaseItemControl)_17C0).BackgroundStyle.Class = "";
		((BaseItemControl)_17C0).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_17C0).Location = new Point(199, 75);
		((Control)(object)_17C0).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇ﳉ\uf5cb", a_);
		((Control)(object)_17C0).Size = new Size(37, 23);
		((Control)(object)_17C0).TabIndex = 422;
		((Control)(object)_17C0).Text = IniFile.b("펽궿\uedc1럃", a_);
		((Control)(object)_17C1).BackColor = Color.Transparent;
		((BaseItemControl)_17C1).BackgroundStyle.Class = "";
		((BaseItemControl)_17C1).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_17C1).Location = new Point(199, 48);
		((Control)(object)_17C1).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufdc9ﳋ", a_);
		((Control)(object)_17C1).Size = new Size(47, 23);
		((Control)(object)_17C1).TabIndex = 421;
		((Control)(object)_17C1).Text = IniFile.b("펽궿\uedc1럃\uecc5믇", a_);
		((Control)(object)_17C2).BackColor = Color.Transparent;
		((BaseItemControl)_17C2).BackgroundStyle.Class = "";
		((BaseItemControl)_17C2).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_17C2).Location = new Point(199, 15);
		((Control)(object)_17C2).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufdc9\ufdcb", a_);
		((Control)(object)_17C2).Size = new Size(37, 23);
		((Control)(object)_17C2).TabIndex = 420;
		((Control)(object)_17C2).Text = IniFile.b("펽궿\uedc1럃", a_);
		_17C3.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		_17C3.Border.CornerType = (eCornerType)1;
		((Control)(object)_17C3).Location = new Point(350, 301);
		((Control)(object)_17C3).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋\uf8cd\ue0cf\uebd1", a_);
		((Control)(object)_17C3).Size = new Size(60, 21);
		((Control)(object)_17C3).TabIndex = 419;
		((TextBoxBase)(object)_17C3).Click += ᜐ;
		((Control)(object)_17C4).BackColor = Color.Transparent;
		((BaseItemControl)_17C4).BackgroundStyle.Class = "";
		((BaseItemControl)_17C4).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_17C4).Location = new Point(251, 301);
		((Control)(object)_17C4).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇ﳉﳋ\uf7cd", a_);
		((Control)(object)_17C4).Size = new Size(86, 27);
		((Control)(object)_17C4).TabIndex = 418;
		((Control)(object)_17C4).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		_17C5.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		_17C5.Border.CornerType = (eCornerType)1;
		((Control)(object)_17C5).Location = new Point(126, 303);
		((Control)(object)_17C5).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋\ufbcd\ue0cf\uebd1", a_);
		((Control)(object)_17C5).Size = new Size(60, 21);
		((Control)(object)_17C5).TabIndex = 417;
		((TextBoxBase)(object)_17C5).Click += _171B;
		((Control)(object)_17C6).BackColor = Color.Transparent;
		((BaseItemControl)_17C6).BackgroundStyle.Class = "";
		((BaseItemControl)_17C6).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_17C6).Location = new Point(27, 303);
		((Control)(object)_17C6).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\uffc9ﳋ\uf7cd", a_);
		((Control)(object)_17C6).Size = new Size(86, 27);
		((Control)(object)_17C6).TabIndex = 416;
		((Control)(object)_17C6).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		_17C7.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		_17C7.Border.CornerType = (eCornerType)1;
		((Control)(object)_17C7).Location = new Point(350, 269);
		((Control)(object)_17C7).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋\uf8cd\ue0cf\uead1", a_);
		((Control)(object)_17C7).Size = new Size(60, 21);
		((Control)(object)_17C7).TabIndex = 415;
		((TextBoxBase)(object)_17C7).Click += ᜑ;
		((Control)(object)_17C8).BackColor = Color.Transparent;
		((BaseItemControl)_17C8).BackgroundStyle.Class = "";
		((BaseItemControl)_17C8).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_17C8).Location = new Point(251, 269);
		((Control)(object)_17C8).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇ﳉﳋ\uf6cd", a_);
		((Control)(object)_17C8).Size = new Size(86, 27);
		((Control)(object)_17C8).TabIndex = 414;
		((Control)(object)_17C8).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		_17C9.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		_17C9.Border.CornerType = (eCornerType)1;
		((Control)(object)_17C9).Location = new Point(126, 271);
		((Control)(object)_17C9).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋\ufbcd\ue0cf\uead1", a_);
		((Control)(object)_17C9).Size = new Size(60, 21);
		((Control)(object)_17C9).TabIndex = 413;
		((TextBoxBase)(object)_17C9).Click += _171C;
		((Control)(object)_17CA).BackColor = Color.Transparent;
		((BaseItemControl)_17CA).BackgroundStyle.Class = "";
		((BaseItemControl)_17CA).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_17CA).Location = new Point(27, 271);
		((Control)(object)_17CA).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\uffc9ﳋ\uf6cd", a_);
		((Control)(object)_17CA).Size = new Size(86, 27);
		((Control)(object)_17CA).TabIndex = 412;
		((Control)(object)_17CA).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		_17CB.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		_17CB.Border.CornerType = (eCornerType)1;
		((Control)(object)_17CB).Location = new Point(350, 237);
		((Control)(object)_17CB).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋\uf8cd\ue0cf\ue5d1", a_);
		((Control)(object)_17CB).Size = new Size(60, 21);
		((Control)(object)_17CB).TabIndex = 411;
		((TextBoxBase)(object)_17CB).Click += _1712;
		((Control)(object)_17CC).BackColor = Color.Transparent;
		((BaseItemControl)_17CC).BackgroundStyle.Class = "";
		((BaseItemControl)_17CC).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_17CC).Location = new Point(251, 237);
		((Control)(object)_17CC).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇ﳉﳋ留", a_);
		((Control)(object)_17CC).Size = new Size(86, 27);
		((Control)(object)_17CC).TabIndex = 410;
		((Control)(object)_17CC).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		_17CD.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		_17CD.Border.CornerType = (eCornerType)1;
		((Control)(object)_17CD).Location = new Point(350, 205);
		((Control)(object)_17CD).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋\uf8cd\ue0cf\ue4d1", a_);
		((Control)(object)_17CD).Size = new Size(60, 21);
		((Control)(object)_17CD).TabIndex = 409;
		((TextBoxBase)(object)_17CD).Click += _1713;
		((Control)(object)_17CE).BackColor = Color.Transparent;
		((BaseItemControl)_17CE).BackgroundStyle.Class = "";
		((BaseItemControl)_17CE).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_17CE).Location = new Point(251, 205);
		((Control)(object)_17CE).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇ﳉﳋ\uf8cd", a_);
		((Control)(object)_17CE).Size = new Size(86, 27);
		((Control)(object)_17CE).TabIndex = 408;
		((Control)(object)_17CE).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		_17CF.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		_17CF.Border.CornerType = (eCornerType)1;
		((Control)(object)_17CF).Location = new Point(350, 173);
		((Control)(object)_17CF).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋\uf8cd\ue0cf\ue7d1", a_);
		((Control)(object)_17CF).Size = new Size(60, 21);
		((Control)(object)_17CF).TabIndex = 407;
		((TextBoxBase)(object)_17CF).Click += _1714;
		((Control)(object)_17D0).BackColor = Color.Transparent;
		((BaseItemControl)_17D0).BackgroundStyle.Class = "";
		((BaseItemControl)_17D0).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_17D0).Location = new Point(251, 173);
		((Control)(object)_17D0).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇ﳉﳋ\ufbcd", a_);
		((Control)(object)_17D0).Size = new Size(86, 27);
		((Control)(object)_17D0).TabIndex = 406;
		((Control)(object)_17D0).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		_17D1.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		_17D1.Border.CornerType = (eCornerType)1;
		((Control)(object)_17D1).Location = new Point(350, 141);
		((Control)(object)_17D1).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋\uf8cd\ue0cf\ue6d1", a_);
		((Control)(object)_17D1).Size = new Size(60, 21);
		((Control)(object)_17D1).TabIndex = 405;
		((TextBoxBase)(object)_17D1).Click += _1715;
		((Control)(object)_17D2).BackColor = Color.Transparent;
		((BaseItemControl)_17D2).BackgroundStyle.Class = "";
		((BaseItemControl)_17D2).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_17D2).Location = new Point(251, 141);
		((Control)(object)_17D2).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇ﳉﳋ鬒", a_);
		((Control)(object)_17D2).Size = new Size(86, 27);
		((Control)(object)_17D2).TabIndex = 404;
		((Control)(object)_17D2).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		_17D3.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		_17D3.Border.CornerType = (eCornerType)1;
		((Control)(object)_17D3).Location = new Point(350, 109);
		((Control)(object)_17D3).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋\uf8cd\ue0cf\ue1d1", a_);
		((Control)(object)_17D3).Size = new Size(60, 21);
		((Control)(object)_17D3).TabIndex = 403;
		((TextBoxBase)(object)_17D3).Click += _1716;
		((Control)(object)_17D4).BackColor = Color.Transparent;
		((BaseItemControl)_17D4).BackgroundStyle.Class = "";
		((BaseItemControl)_17D4).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_17D4).Location = new Point(251, 109);
		((Control)(object)_17D4).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇ﳉﳋ\ufdcd", a_);
		((Control)(object)_17D4).Size = new Size(86, 27);
		((Control)(object)_17D4).TabIndex = 402;
		((Control)(object)_17D4).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		_17D5.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		_17D5.Border.CornerType = (eCornerType)1;
		((Control)(object)_17D5).Location = new Point(350, 77);
		((Control)(object)_17D5).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋\uf8cd\ue0cf\ue0d1", a_);
		((Control)(object)_17D5).Size = new Size(60, 21);
		((Control)(object)_17D5).TabIndex = 401;
		((TextBoxBase)(object)_17D5).Click += _1717;
		((Control)(object)_17D6).BackColor = Color.Transparent;
		((BaseItemControl)_17D6).BackgroundStyle.Class = "";
		((BaseItemControl)_17D6).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_17D6).Location = new Point(251, 77);
		((Control)(object)_17D6).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇ﳉﳋﳍ", a_);
		((Control)(object)_17D6).Size = new Size(86, 27);
		((Control)(object)_17D6).TabIndex = 400;
		((Control)(object)_17D6).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		ៗ.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		ៗ.Border.CornerType = (eCornerType)1;
		((Control)(object)ៗ).Location = new Point(350, 45);
		((Control)(object)ៗ).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋\uf8cd\ue0cf\ue3d1", a_);
		((Control)(object)ៗ).Size = new Size(60, 21);
		((Control)(object)ៗ).TabIndex = 399;
		((TextBoxBase)(object)ៗ).Click += _1718;
		((Control)(object)_17D8).BackColor = Color.Transparent;
		((BaseItemControl)_17D8).BackgroundStyle.Class = "";
		((BaseItemControl)_17D8).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_17D8).Location = new Point(251, 45);
		((Control)(object)_17D8).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇ﳉﳋￍ", a_);
		((Control)(object)_17D8).Size = new Size(86, 27);
		((Control)(object)_17D8).TabIndex = 398;
		((Control)(object)_17D8).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		_17D9.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		_17D9.Border.CornerType = (eCornerType)1;
		((Control)(object)_17D9).Location = new Point(350, 13);
		((Control)(object)_17D9).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋\uf8cd\ue0cf\ue2d1", a_);
		((Control)(object)_17D9).Size = new Size(60, 21);
		((Control)(object)_17D9).TabIndex = 397;
		((TextBoxBase)(object)_17D9).Click += _1719;
		((Control)(object)_17DA).BackColor = Color.Transparent;
		((BaseItemControl)_17DA).BackgroundStyle.Class = "";
		((BaseItemControl)_17DA).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_17DA).Location = new Point(251, 13);
		((Control)(object)_17DA).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇ﳉﳋﻍ", a_);
		((Control)(object)_17DA).Size = new Size(86, 27);
		((Control)(object)_17DA).TabIndex = 396;
		((Control)(object)_17DA).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		_17DB.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		_17DB.Border.CornerType = (eCornerType)1;
		((Control)(object)_17DB).Location = new Point(126, 239);
		((Control)(object)_17DB).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋\ufbcd\ue0cf\ue5d1", a_);
		((Control)(object)_17DB).Size = new Size(60, 21);
		((Control)(object)_17DB).TabIndex = 395;
		((TextBoxBase)(object)_17DB).Click += _171D;
		((Control)(object)ៜ).BackColor = Color.Transparent;
		((BaseItemControl)ៜ).BackgroundStyle.Class = "";
		((BaseItemControl)ៜ).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)ៜ).Location = new Point(27, 239);
		((Control)(object)ៜ).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\uffc9ﳋ留", a_);
		((Control)(object)ៜ).Size = new Size(86, 27);
		((Control)(object)ៜ).TabIndex = 394;
		((Control)(object)ៜ).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		_17DD.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		_17DD.Border.CornerType = (eCornerType)1;
		((Control)(object)_17DD).Location = new Point(126, 207);
		((Control)(object)_17DD).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋\ufbcd\ue0cf\ue4d1", a_);
		((Control)(object)_17DD).Size = new Size(60, 21);
		((Control)(object)_17DD).TabIndex = 393;
		((TextBoxBase)(object)_17DD).Click += _171E;
		((Control)(object)_17DE).BackColor = Color.Transparent;
		((BaseItemControl)_17DE).BackgroundStyle.Class = "";
		((BaseItemControl)_17DE).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_17DE).Location = new Point(27, 207);
		((Control)(object)_17DE).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\uffc9ﳋ\uf8cd", a_);
		((Control)(object)_17DE).Size = new Size(86, 27);
		((Control)(object)_17DE).TabIndex = 392;
		((Control)(object)_17DE).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		_17DF.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		_17DF.Border.CornerType = (eCornerType)1;
		((Control)(object)_17DF).Location = new Point(126, 175);
		((Control)(object)_17DF).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋\ufbcd\ue0cf\ue7d1", a_);
		((Control)(object)_17DF).Size = new Size(60, 21);
		((Control)(object)_17DF).TabIndex = 391;
		((TextBoxBase)(object)_17DF).Click += ᜟ;
		((Control)(object)_០).BackColor = Color.Transparent;
		((BaseItemControl)_០).BackgroundStyle.Class = "";
		((BaseItemControl)_០).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_០).Location = new Point(27, 175);
		((Control)(object)_០).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\uffc9ﳋ\ufbcd", a_);
		((Control)(object)_០).Size = new Size(86, 27);
		((Control)(object)_០).TabIndex = 390;
		((Control)(object)_០).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		_១.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		_១.Border.CornerType = (eCornerType)1;
		((Control)(object)_១).Location = new Point(126, 143);
		((Control)(object)_១).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋\ufbcd\ue0cf\ue6d1", a_);
		((Control)(object)_១).Size = new Size(60, 21);
		((Control)(object)_១).TabIndex = 389;
		((TextBoxBase)(object)_១).Click += ᜠ;
		((Control)(object)_២).BackColor = Color.Transparent;
		((BaseItemControl)_២).BackgroundStyle.Class = "";
		((BaseItemControl)_២).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_២).Location = new Point(27, 143);
		((Control)(object)_២).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\uffc9ﳋ鬒", a_);
		((Control)(object)_២).Size = new Size(86, 27);
		((Control)(object)_២).TabIndex = 388;
		((Control)(object)_២).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		_៣.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		_៣.Border.CornerType = (eCornerType)1;
		((Control)(object)_៣).Location = new Point(126, 111);
		((Control)(object)_៣).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋\ufbcd\ue0cf\ue1d1", a_);
		((Control)(object)_៣).Size = new Size(60, 21);
		((Control)(object)_៣).TabIndex = 387;
		((TextBoxBase)(object)_៣).Click += ᜡ;
		((Control)(object)_៤).BackColor = Color.Transparent;
		((BaseItemControl)_៤).BackgroundStyle.Class = "";
		((BaseItemControl)_៤).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_៤).Location = new Point(27, 111);
		((Control)(object)_៤).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\uffc9ﳋ\ufdcd", a_);
		((Control)(object)_៤).Size = new Size(86, 27);
		((Control)(object)_៤).TabIndex = 386;
		((Control)(object)_៤).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		_៥.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		_៥.Border.CornerType = (eCornerType)1;
		((Control)(object)_៥).Location = new Point(126, 79);
		((Control)(object)_៥).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋\ufbcd\ue0cf\ue0d1", a_);
		((Control)(object)_៥).Size = new Size(60, 21);
		((Control)(object)_៥).TabIndex = 385;
		((TextBoxBase)(object)_៥).Click += ᜢ;
		((Control)(object)_៦).BackColor = Color.Transparent;
		((BaseItemControl)_៦).BackgroundStyle.Class = "";
		((BaseItemControl)_៦).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_៦).Location = new Point(27, 79);
		((Control)(object)_៦).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\uffc9ﳋﳍ", a_);
		((Control)(object)_៦).Size = new Size(86, 27);
		((Control)(object)_៦).TabIndex = 384;
		((Control)(object)_៦).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		_៧.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		_៧.Border.CornerType = (eCornerType)1;
		((Control)(object)_៧).Location = new Point(126, 47);
		((Control)(object)_៧).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋\ufbcd\ue0cf\ue3d1", a_);
		((Control)(object)_៧).Size = new Size(60, 21);
		((Control)(object)_៧).TabIndex = 383;
		((TextBoxBase)(object)_៧).Click += ᜣ;
		((Control)(object)_៨).BackColor = Color.Transparent;
		((BaseItemControl)_៨).BackgroundStyle.Class = "";
		((BaseItemControl)_៨).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_៨).Location = new Point(27, 47);
		((Control)(object)_៨).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\uffc9ﳋￍ", a_);
		((Control)(object)_៨).Size = new Size(86, 27);
		((Control)(object)_៨).TabIndex = 382;
		((Control)(object)_៨).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		_៩.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		_៩.Border.CornerType = (eCornerType)1;
		((Control)(object)_៩).Location = new Point(126, 15);
		((Control)(object)_៩).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋\ufbcd\ue0cf\ue2d1", a_);
		((Control)(object)_៩).Size = new Size(60, 21);
		((Control)(object)_៩).TabIndex = 381;
		((TextBoxBase)(object)_៩).Click += ᜤ;
		((Control)(object)_17EA).BackColor = Color.Transparent;
		((BaseItemControl)_17EA).BackgroundStyle.Class = "";
		((BaseItemControl)_17EA).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_17EA).Location = new Point(27, 15);
		((Control)(object)_17EA).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\uffc9ﳋﻍ", a_);
		((Control)(object)_17EA).Size = new Size(86, 27);
		((Control)(object)_17EA).TabIndex = 380;
		((Control)(object)_17EA).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		_17EB.AttachedControl = (Control)(object)ឩ;
		_17EB.Name = IniFile.b("쪽ꆿꃁ跃닅귇Ꟊￋ", a_);
		_17EB.Text = IniFile.b("蓚烗\u0092뒦\uf5c5", a_);
		((Control)(object)ᝦ).Controls.Add((Control)(object)_180A);
		((Control)(object)ᝦ).Controls.Add((Control)(object)_180B);
		((Control)(object)ᝦ).Controls.Add((Control)(object)_180C);
		((Control)(object)ᝦ).Controls.Add((Control)(object)_180D);
		((Control)(object)ᝦ).Controls.Add((Control)(object)_17FE);
		((Control)(object)ᝦ).Controls.Add((Control)(object)_17FF);
		((Control)(object)ᝦ).Controls.Add((Control)(object)_1800);
		((Control)(object)ᝦ).Controls.Add((Control)(object)_1801);
		((Control)(object)ᝦ).Controls.Add((Control)(object)_17F2);
		((Control)(object)ᝦ).Controls.Add((Control)(object)_17F3);
		((Control)(object)ᝦ).Controls.Add((Control)(object)_17F4);
		((Control)(object)ᝦ).Controls.Add((Control)(object)_17F5);
		((Control)(object)ᝦ).Controls.Add((Control)(object)ឨ);
		((Control)(object)ᝦ).Controls.Add((Control)(object)ᝨ);
		((Control)(object)ᝦ).Controls.Add((Control)(object)ᝩ);
		((Control)(object)ᝦ).Controls.Add((Control)(object)ᝪ);
		((Control)(object)ᝦ).Controls.Add((Control)(object)ᝫ);
		((Control)(object)ᝦ).Controls.Add((Control)(object)ᝬ);
		((Control)(object)ᝦ).Controls.Add((Control)(object)_176D);
		((Control)(object)ᝦ).Controls.Add((Control)(object)ᝮ);
		((Control)(object)ᝦ).Controls.Add((Control)(object)ᝯ);
		((Control)(object)ᝦ).Controls.Add((Control)(object)ᝰ);
		((Control)(object)ᝦ).Controls.Add((Control)(object)_1771);
		((Control)(object)ᝦ).Controls.Add((Control)(object)_1772);
		((Control)(object)ᝦ).Controls.Add((Control)(object)_1773);
		((Control)(object)ᝦ).Controls.Add((Control)(object)_1774);
		((Control)(object)ᝦ).Controls.Add((Control)(object)_1775);
		((Control)(object)ᝦ).Controls.Add((Control)(object)_1776);
		((Control)(object)ᝦ).Controls.Add((Control)(object)_1777);
		((Control)(object)ᝦ).Controls.Add((Control)(object)_1778);
		((Control)(object)ᝦ).Controls.Add((Control)(object)_1779);
		((Control)(object)ᝦ).Controls.Add((Control)(object)_177A);
		((Control)(object)ᝦ).Controls.Add((Control)(object)_177B);
		((Control)(object)ᝦ).Controls.Add((Control)(object)_177C);
		((Control)(object)ᝦ).Controls.Add((Control)(object)_177D);
		((Control)(object)ᝦ).Controls.Add((Control)(object)_177E);
		((Control)(object)ᝦ).Controls.Add((Control)(object)_177F);
		((Control)(object)ᝦ).Controls.Add((Control)(object)ក);
		((Control)(object)ᝦ).Controls.Add((Control)(object)ខ);
		((Control)(object)ᝦ).Controls.Add((Control)(object)គ);
		((Control)(object)ᝦ).Controls.Add((Control)(object)ឃ);
		((Control)(object)ᝦ).Controls.Add((Control)(object)ង);
		((Control)(object)ᝦ).Controls.Add((Control)(object)ច);
		((Control)(object)ᝦ).Controls.Add((Control)(object)ឆ);
		((Control)(object)ᝦ).Controls.Add((Control)(object)ជ);
		((Control)(object)ᝦ).Controls.Add((Control)(object)ឈ);
		((Control)(object)ᝦ).Controls.Add((Control)(object)ញ);
		((Control)(object)ᝦ).Controls.Add((Control)(object)ដ);
		((Control)(object)ᝦ).Controls.Add((Control)(object)ឋ);
		((Control)(object)ᝦ).Controls.Add((Control)(object)ឌ);
		((Control)(object)ᝦ).Controls.Add((Control)(object)ឍ);
		((Control)(object)ᝦ).Controls.Add((Control)(object)ណ);
		((Control)(object)ᝦ).Controls.Add((Control)(object)ត);
		((Control)(object)ᝦ).Controls.Add((Control)(object)ថ);
		((Control)(object)ᝦ).Controls.Add((Control)(object)ទ);
		((Control)(object)ᝦ).Controls.Add((Control)(object)ធ);
		((Control)(object)ᝦ).Controls.Add((Control)(object)ន);
		((Control)(object)ᝦ).Controls.Add((Control)(object)ប);
		((Control)(object)ᝦ).Controls.Add((Control)(object)ផ);
		((Control)(object)ᝦ).Controls.Add((Control)(object)ព);
		((Control)(object)ᝦ).Controls.Add((Control)(object)ភ);
		((Control)(object)ᝦ).Controls.Add((Control)(object)ម);
		((Control)(object)ᝦ).Controls.Add((Control)(object)យ);
		((Control)(object)ᝦ).Controls.Add((Control)(object)រ);
		((Control)(object)ᝦ).Controls.Add((Control)(object)ល);
		((Control)(object)ᝦ).Controls.Add((Control)(object)វ);
		((Control)(object)ᝦ).Controls.Add((Control)(object)ឝ);
		((Control)(object)ᝦ).Controls.Add((Control)(object)ឞ);
		((Control)(object)ᝦ).Controls.Add((Control)(object)ស);
		((Control)(object)ᝦ).Controls.Add((Control)(object)ហ);
		((Control)(object)ᝦ).Controls.Add((Control)(object)ឡ);
		((Control)(object)ᝦ).Controls.Add((Control)(object)អ);
		((Control)(object)ᝦ).Controls.Add((Control)(object)ឣ);
		((Control)(object)ᝦ).Controls.Add((Control)(object)ឤ);
		((Control)(object)ᝦ).Controls.Add((Control)(object)ឥ);
		((Control)(object)ᝦ).Controls.Add((Control)(object)ឦ);
		((Control)(object)ᝦ).Controls.Add((Control)(object)ឧ);
		((Control)(object)ᝦ).Dock = DockStyle.Fill;
		((Control)(object)ᝦ).Location = new Point(0, 26);
		((Control)(object)ᝦ).Name = IniFile.b("쪽ꆿꃁ蟃꧅ꛇ뻉뻋ꇍ볏苑뗓룕뷗뛙\ueedb", a_);
		((Control)(object)ᝦ).Padding = new Padding(1);
		((Control)(object)ᝦ).Size = new Size(544, 480);
		((PanelEx)ᝦ).Style.BackColor1.Color = Color.FromArgb(142, 179, 231);
		((PanelEx)ᝦ).Style.BackColor2.Color = Color.FromArgb(223, 237, 254);
		((PanelEx)ᝦ).Style.Border = (eBorderType)1;
		((PanelEx)ᝦ).Style.BorderColor.Color = Color.FromArgb(59, 97, 156);
		((PanelEx)ᝦ).Style.BorderSide = (eBorderSide)11;
		((PanelEx)ᝦ).Style.GradientAngle = 90;
		((Control)(object)ᝦ).TabIndex = 2;
		ᝦ.TabItem = ᝧ;
		_180A.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		_180A.Border.CornerType = (eCornerType)1;
		((Control)(object)_180A).Location = new Point(345, 428);
		((Control)(object)_180A).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋鬒\ue1cf\ue1d1", a_);
		((Control)(object)_180A).Size = new Size(60, 21);
		((Control)(object)_180A).TabIndex = 391;
		((TextBoxBase)(object)_180A).Click += ᜃ;
		((Control)(object)_180B).BackColor = Color.Transparent;
		((BaseItemControl)_180B).BackgroundStyle.Class = "";
		((BaseItemControl)_180B).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_180B).Location = new Point(246, 428);
		((Control)(object)_180B).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇ﻉ\ufdcb\ufdcd", a_);
		((Control)(object)_180B).Size = new Size(86, 27);
		((Control)(object)_180B).TabIndex = 390;
		((Control)(object)_180B).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		_180C.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		_180C.Border.CornerType = (eCornerType)1;
		((Control)(object)_180C).Location = new Point(121, 430);
		((Control)(object)_180C).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋\ufdcd\ue1cf\ue1d1", a_);
		((Control)(object)_180C).Size = new Size(60, 21);
		((Control)(object)_180C).TabIndex = 389;
		((TextBoxBase)(object)_180C).Click += ᜆ;
		((Control)(object)_180D).BackColor = Color.Transparent;
		((BaseItemControl)_180D).BackgroundStyle.Class = "";
		((BaseItemControl)_180D).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_180D).Location = new Point(22, 430);
		((Control)(object)_180D).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇柳\ufdcb\ufdcd", a_);
		((Control)(object)_180D).Size = new Size(86, 27);
		((Control)(object)_180D).TabIndex = 388;
		((Control)(object)_180D).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		_17FE.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		_17FE.Border.CornerType = (eCornerType)1;
		((Control)(object)_17FE).Location = new Point(345, 399);
		((Control)(object)_17FE).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋鬒\ue1cf\ue0d1", a_);
		((Control)(object)_17FE).Size = new Size(60, 21);
		((Control)(object)_17FE).TabIndex = 387;
		((TextBoxBase)(object)_17FE).Click += ᜄ;
		((Control)(object)_17FF).BackColor = Color.Transparent;
		((BaseItemControl)_17FF).BackgroundStyle.Class = "";
		((BaseItemControl)_17FF).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_17FF).Location = new Point(246, 399);
		((Control)(object)_17FF).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇ﻉ\ufdcbﳍ", a_);
		((Control)(object)_17FF).Size = new Size(86, 27);
		((Control)(object)_17FF).TabIndex = 386;
		((Control)(object)_17FF).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		_1800.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		_1800.Border.CornerType = (eCornerType)1;
		((Control)(object)_1800).Location = new Point(121, 401);
		((Control)(object)_1800).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋\ufdcd\ue1cf\ue0d1", a_);
		((Control)(object)_1800).Size = new Size(60, 21);
		((Control)(object)_1800).TabIndex = 385;
		((TextBoxBase)(object)_1800).Click += ᜇ;
		((Control)(object)_1801).BackColor = Color.Transparent;
		((BaseItemControl)_1801).BackgroundStyle.Class = "";
		((BaseItemControl)_1801).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_1801).Location = new Point(22, 401);
		((Control)(object)_1801).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇柳\ufdcbﳍ", a_);
		((Control)(object)_1801).Size = new Size(86, 27);
		((Control)(object)_1801).TabIndex = 384;
		((Control)(object)_1801).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		_17F2.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		_17F2.Border.CornerType = (eCornerType)1;
		((Control)(object)_17F2).Location = new Point(345, 367);
		((Control)(object)_17F2).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋鬒\ue1cf\ue3d1", a_);
		((Control)(object)_17F2).Size = new Size(60, 21);
		((Control)(object)_17F2).TabIndex = 383;
		((TextBoxBase)(object)_17F2).Click += ᜅ;
		((Control)(object)_17F3).BackColor = Color.Transparent;
		((BaseItemControl)_17F3).BackgroundStyle.Class = "";
		((BaseItemControl)_17F3).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_17F3).Location = new Point(246, 367);
		((Control)(object)_17F3).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇ﻉ\ufdcbￍ", a_);
		((Control)(object)_17F3).Size = new Size(86, 27);
		((Control)(object)_17F3).TabIndex = 382;
		((Control)(object)_17F3).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		_17F4.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		_17F4.Border.CornerType = (eCornerType)1;
		((Control)(object)_17F4).Location = new Point(121, 369);
		((Control)(object)_17F4).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋\ufdcd\ue1cf\ue3d1", a_);
		((Control)(object)_17F4).Size = new Size(60, 21);
		((Control)(object)_17F4).TabIndex = 381;
		((TextBoxBase)(object)_17F4).Click += ᜈ;
		((Control)(object)_17F5).BackColor = Color.Transparent;
		((BaseItemControl)_17F5).BackgroundStyle.Class = "";
		((BaseItemControl)_17F5).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_17F5).Location = new Point(22, 369);
		((Control)(object)_17F5).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇柳\ufdcbￍ", a_);
		((Control)(object)_17F5).Size = new Size(86, 27);
		((Control)(object)_17F5).TabIndex = 380;
		((Control)(object)_17F5).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		((Control)(object)ឨ).AccessibleRole = AccessibleRole.PushButton;
		ឨ.ColorTable = (eButtonColor)3;
		((Control)(object)ឨ).Location = new Point(447, 345);
		((Control)(object)ឨ).Name = IniFile.b("\udcbd떿뛁냃꧅ꛇ鋉ﻋ", a_);
		((Control)(object)ឨ).Size = new Size(93, 36);
		((PopupItemControl)ឨ).Style = (eDotNetBarStyle)7;
		((Control)(object)ឨ).TabIndex = 379;
		((Control)(object)ឨ).Text = IniFile.b("揲飤", a_);
		((Control)(object)ឨ).Click += _1758;
		ᝨ.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		ᝨ.Border.CornerType = (eCornerType)1;
		((Control)(object)ᝨ).Location = new Point(345, 335);
		((Control)(object)ᝨ).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋鬒\ue1cf\ue2d1", a_);
		((Control)(object)ᝨ).Size = new Size(60, 21);
		((Control)(object)ᝨ).TabIndex = 378;
		((TextBoxBase)(object)ᝨ).Click += ᜥ;
		((Control)(object)ᝩ).BackColor = Color.Transparent;
		((BaseItemControl)ᝩ).BackgroundStyle.Class = "";
		((BaseItemControl)ᝩ).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)ᝩ).Location = new Point(246, 335);
		((Control)(object)ᝩ).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇ﻉ\ufdcbﻍ", a_);
		((Control)(object)ᝩ).Size = new Size(86, 27);
		((Control)(object)ᝩ).TabIndex = 377;
		((Control)(object)ᝩ).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		ᝪ.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		ᝪ.Border.CornerType = (eCornerType)1;
		((Control)(object)ᝪ).Location = new Point(121, 337);
		((Control)(object)ᝪ).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋\ufdcd\ue1cf\ue2d1", a_);
		((Control)(object)ᝪ).Size = new Size(60, 21);
		((Control)(object)ᝪ).TabIndex = 376;
		((TextBoxBase)(object)ᝪ).Click += ᜰ;
		((Control)(object)ᝫ).BackColor = Color.Transparent;
		((BaseItemControl)ᝫ).BackgroundStyle.Class = "";
		((BaseItemControl)ᝫ).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)ᝫ).Location = new Point(22, 337);
		((Control)(object)ᝫ).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇柳\ufdcbﻍ", a_);
		((Control)(object)ᝫ).Size = new Size(86, 27);
		((Control)(object)ᝫ).TabIndex = 375;
		((Control)(object)ᝫ).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		((Control)(object)ᝬ).BackColor = Color.Transparent;
		((BaseItemControl)ᝬ).BackgroundStyle.Class = "";
		((BaseItemControl)ᝬ).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)ᝬ).Location = new Point(425, 347);
		((Control)(object)ᝬ).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇ﻉￋ", a_);
		((Control)(object)ᝬ).Size = new Size(37, 23);
		((Control)(object)ᝬ).TabIndex = 374;
		((Control)(object)_176D).BackColor = Color.Transparent;
		((BaseItemControl)_176D).BackgroundStyle.Class = "";
		((BaseItemControl)_176D).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_176D).Location = new Point(418, 303);
		((Control)(object)_176D).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇柳\ufdcb", a_);
		((Control)(object)_176D).Size = new Size(37, 23);
		((Control)(object)_176D).TabIndex = 373;
		((Control)(object)ᝮ).BackColor = Color.Transparent;
		((BaseItemControl)ᝮ).BackgroundStyle.Class = "";
		((BaseItemControl)ᝮ).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)ᝮ).Location = new Point(418, 271);
		((Control)(object)ᝮ).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇柳ﻋ", a_);
		((Control)(object)ᝮ).Size = new Size(37, 23);
		((Control)(object)ᝮ).TabIndex = 372;
		((Control)(object)ᝮ).Text = IniFile.b("펽궿", a_);
		((Control)(object)ᝯ).BackColor = Color.Transparent;
		((BaseItemControl)ᝯ).BackgroundStyle.Class = "";
		((BaseItemControl)ᝯ).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)ᝯ).Location = new Point(418, 237);
		((Control)(object)ᝯ).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇柳ￋ", a_);
		((Control)(object)ᝯ).Size = new Size(37, 23);
		((Control)(object)ᝯ).TabIndex = 371;
		((Control)(object)ᝯ).Text = IniFile.b("펽궿", a_);
		((Control)(object)ᝰ).BackColor = Color.Transparent;
		((BaseItemControl)ᝰ).BackgroundStyle.Class = "";
		((BaseItemControl)ᝰ).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)ᝰ).Location = new Point(418, 207);
		((Control)(object)ᝰ).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇柳\uf8cb", a_);
		((Control)(object)ᝰ).Size = new Size(37, 23);
		((Control)(object)ᝰ).TabIndex = 370;
		((Control)(object)_1771).BackColor = Color.Transparent;
		((BaseItemControl)_1771).BackgroundStyle.Class = "";
		((BaseItemControl)_1771).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_1771).Location = new Point(418, 175);
		((Control)(object)_1771).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇柳溜", a_);
		((Control)(object)_1771).Size = new Size(37, 23);
		((Control)(object)_1771).TabIndex = 369;
		((Control)(object)_1771).Text = IniFile.b("펽궿\uedc1럃", a_);
		((Control)(object)_1772).BackColor = Color.Transparent;
		((BaseItemControl)_1772).BackgroundStyle.Class = "";
		((BaseItemControl)_1772).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_1772).Location = new Point(418, 143);
		((Control)(object)_1772).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇柳頋", a_);
		((Control)(object)_1772).Size = new Size(37, 23);
		((Control)(object)_1772).TabIndex = 368;
		((Control)(object)_1772).Text = IniFile.b("펽궿\uedc1럃", a_);
		((Control)(object)_1773).BackColor = Color.Transparent;
		((BaseItemControl)_1773).BackgroundStyle.Class = "";
		((BaseItemControl)_1773).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_1773).Location = new Point(418, 108);
		((Control)(object)_1773).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇柳\ufbcb", a_);
		((Control)(object)_1773).Size = new Size(37, 23);
		((Control)(object)_1773).TabIndex = 367;
		((Control)(object)_1773).Text = IniFile.b("펽궿\uedc1럃", a_);
		((Control)(object)_1774).BackColor = Color.Transparent;
		((BaseItemControl)_1774).BackgroundStyle.Class = "";
		((BaseItemControl)_1774).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_1774).Location = new Point(418, 79);
		((Control)(object)_1774).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇柳\uf4cb", a_);
		((Control)(object)_1774).Size = new Size(37, 23);
		((Control)(object)_1774).TabIndex = 366;
		((Control)(object)_1774).Text = IniFile.b("펽궿\uedc1럃", a_);
		((Control)(object)_1775).BackColor = Color.Transparent;
		((BaseItemControl)_1775).BackgroundStyle.Class = "";
		((BaseItemControl)_1775).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_1775).Location = new Point(418, 47);
		((Control)(object)_1775).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇柳\uf5cb", a_);
		((Control)(object)_1775).Size = new Size(47, 23);
		((Control)(object)_1775).TabIndex = 365;
		((Control)(object)_1775).Text = IniFile.b("펽궿\uedc1럃\uecc5믇", a_);
		((Control)(object)_1776).BackColor = Color.Transparent;
		((BaseItemControl)_1776).BackgroundStyle.Class = "";
		((BaseItemControl)_1776).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_1776).Location = new Point(418, 15);
		((Control)(object)_1776).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇ﻉﳋ", a_);
		((Control)(object)_1776).Size = new Size(37, 23);
		((Control)(object)_1776).TabIndex = 364;
		((Control)(object)_1776).Text = IniFile.b("펽궿\uedc1럃", a_);
		((Control)(object)_1777).BackColor = Color.Transparent;
		((BaseItemControl)_1777).BackgroundStyle.Class = "";
		((BaseItemControl)_1777).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_1777).Location = new Point(194, 281);
		((Control)(object)_1777).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\uf8c9\ufdcb", a_);
		((Control)(object)_1777).Size = new Size(37, 23);
		((Control)(object)_1777).TabIndex = 363;
		((Control)(object)_1777).Text = IniFile.b("펽궿", a_);
		((Control)(object)_1778).BackColor = Color.Transparent;
		((BaseItemControl)_1778).BackgroundStyle.Class = "";
		((BaseItemControl)_1778).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_1778).Location = new Point(194, 248);
		((Control)(object)_1778).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\uf8c9ﻋ", a_);
		((Control)(object)_1778).Size = new Size(37, 23);
		((Control)(object)_1778).TabIndex = 362;
		((Control)(object)_1778).Text = IniFile.b("펽궿", a_);
		((Control)(object)_1779).BackColor = Color.Transparent;
		((BaseItemControl)_1779).BackgroundStyle.Class = "";
		((BaseItemControl)_1779).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_1779).Location = new Point(194, 215);
		((Control)(object)_1779).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\uf8c9\uf8cb", a_);
		((Control)(object)_1779).Size = new Size(37, 23);
		((Control)(object)_1779).TabIndex = 361;
		((Control)(object)_177A).BackColor = Color.Transparent;
		((BaseItemControl)_177A).BackgroundStyle.Class = "";
		((BaseItemControl)_177A).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_177A).Location = new Point(194, 182);
		((Control)(object)_177A).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\uf8c9溜", a_);
		((Control)(object)_177A).Size = new Size(37, 23);
		((Control)(object)_177A).TabIndex = 360;
		((Control)(object)_177A).Text = IniFile.b("펽궿\uedc1럃", a_);
		((Control)(object)_177B).BackColor = Color.Transparent;
		((BaseItemControl)_177B).BackgroundStyle.Class = "";
		((BaseItemControl)_177B).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_177B).Location = new Point(194, 149);
		((Control)(object)_177B).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\uf8c9頋", a_);
		((Control)(object)_177B).Size = new Size(37, 23);
		((Control)(object)_177B).TabIndex = 359;
		((Control)(object)_177B).Text = IniFile.b("펽궿\uedc1럃", a_);
		((Control)(object)_177C).BackColor = Color.Transparent;
		((BaseItemControl)_177C).BackgroundStyle.Class = "";
		((BaseItemControl)_177C).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_177C).Location = new Point(194, 116);
		((Control)(object)_177C).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\uf8c9\ufbcb", a_);
		((Control)(object)_177C).Size = new Size(37, 23);
		((Control)(object)_177C).TabIndex = 358;
		((Control)(object)_177C).Text = IniFile.b("펽궿\uedc1럃", a_);
		((Control)(object)_177D).BackColor = Color.Transparent;
		((BaseItemControl)_177D).BackgroundStyle.Class = "";
		((BaseItemControl)_177D).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_177D).Location = new Point(194, 83);
		((Control)(object)_177D).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\uf8c9\uf4cb", a_);
		((Control)(object)_177D).Size = new Size(37, 23);
		((Control)(object)_177D).TabIndex = 357;
		((Control)(object)_177D).Text = IniFile.b("펽궿\uedc1럃", a_);
		((Control)(object)_177E).BackColor = Color.Transparent;
		((BaseItemControl)_177E).BackgroundStyle.Class = "";
		((BaseItemControl)_177E).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_177E).Location = new Point(194, 50);
		((Control)(object)_177E).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\uf8c9\uf5cb", a_);
		((Control)(object)_177E).Size = new Size(47, 23);
		((Control)(object)_177E).TabIndex = 356;
		((Control)(object)_177E).Text = IniFile.b("펽궿\uedc1럃\uecc5믇", a_);
		((Control)(object)_177F).BackColor = Color.Transparent;
		((BaseItemControl)_177F).BackgroundStyle.Class = "";
		((BaseItemControl)_177F).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_177F).Location = new Point(194, 17);
		((Control)(object)_177F).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇柳ﳋ", a_);
		((Control)(object)_177F).Size = new Size(37, 23);
		((Control)(object)_177F).TabIndex = 355;
		((Control)(object)_177F).Text = IniFile.b("펽궿\uedc1럃", a_);
		ក.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		ក.Border.CornerType = (eCornerType)1;
		((Control)(object)ក).Location = new Point(345, 303);
		((Control)(object)ក).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋鬒\ue0cf\uebd1", a_);
		((Control)(object)ក).Size = new Size(60, 21);
		((Control)(object)ក).TabIndex = 354;
		((TextBoxBase)(object)ក).Click += ᜦ;
		((Control)(object)ខ).BackColor = Color.Transparent;
		((BaseItemControl)ខ).BackgroundStyle.Class = "";
		((BaseItemControl)ខ).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)ខ).Location = new Point(246, 303);
		((Control)(object)ខ).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇ﻉﳋ\uf7cd", a_);
		((Control)(object)ខ).Size = new Size(86, 27);
		((Control)(object)ខ).TabIndex = 353;
		((Control)(object)ខ).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		គ.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		គ.Border.CornerType = (eCornerType)1;
		((Control)(object)គ).Location = new Point(121, 305);
		((Control)(object)គ).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋\ufdcd\ue0cf\uebd1", a_);
		((Control)(object)គ).Size = new Size(60, 21);
		((Control)(object)គ).TabIndex = 352;
		((TextBoxBase)(object)គ).Click += ᜱ;
		((Control)(object)ឃ).BackColor = Color.Transparent;
		((BaseItemControl)ឃ).BackgroundStyle.Class = "";
		((BaseItemControl)ឃ).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)ឃ).Location = new Point(22, 305);
		((Control)(object)ឃ).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇柳ﳋ\uf7cd", a_);
		((Control)(object)ឃ).Size = new Size(86, 27);
		((Control)(object)ឃ).TabIndex = 351;
		((Control)(object)ឃ).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		ង.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		ង.Border.CornerType = (eCornerType)1;
		((Control)(object)ង).Location = new Point(345, 271);
		((Control)(object)ង).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋鬒\ue0cf\uead1", a_);
		((Control)(object)ង).Size = new Size(60, 21);
		((Control)(object)ង).TabIndex = 350;
		((TextBoxBase)(object)ង).Click += ᜧ;
		((Control)(object)ច).BackColor = Color.Transparent;
		((BaseItemControl)ច).BackgroundStyle.Class = "";
		((BaseItemControl)ច).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)ច).Location = new Point(246, 271);
		((Control)(object)ច).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇ﻉﳋ\uf6cd", a_);
		((Control)(object)ច).Size = new Size(86, 27);
		((Control)(object)ច).TabIndex = 349;
		((Control)(object)ច).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		ឆ.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		ឆ.Border.CornerType = (eCornerType)1;
		((Control)(object)ឆ).Location = new Point(121, 273);
		((Control)(object)ឆ).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋\ufdcd\ue0cf\uead1", a_);
		((Control)(object)ឆ).Size = new Size(60, 21);
		((Control)(object)ឆ).TabIndex = 348;
		((TextBoxBase)(object)ឆ).Click += _1732;
		((Control)(object)ជ).BackColor = Color.Transparent;
		((BaseItemControl)ជ).BackgroundStyle.Class = "";
		((BaseItemControl)ជ).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)ជ).Location = new Point(22, 273);
		((Control)(object)ជ).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇柳ﳋ\uf6cd", a_);
		((Control)(object)ជ).Size = new Size(86, 27);
		((Control)(object)ជ).TabIndex = 347;
		((Control)(object)ជ).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		ឈ.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		ឈ.Border.CornerType = (eCornerType)1;
		((Control)(object)ឈ).Location = new Point(345, 239);
		((Control)(object)ឈ).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋鬒\ue0cf\ue5d1", a_);
		((Control)(object)ឈ).Size = new Size(60, 21);
		((Control)(object)ឈ).TabIndex = 346;
		((TextBoxBase)(object)ឈ).Click += ᜨ;
		((Control)(object)ញ).BackColor = Color.Transparent;
		((BaseItemControl)ញ).BackgroundStyle.Class = "";
		((BaseItemControl)ញ).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)ញ).Location = new Point(246, 239);
		((Control)(object)ញ).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇ﻉﳋ留", a_);
		((Control)(object)ញ).Size = new Size(86, 27);
		((Control)(object)ញ).TabIndex = 345;
		((Control)(object)ញ).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		ដ.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		ដ.Border.CornerType = (eCornerType)1;
		((Control)(object)ដ).Location = new Point(345, 207);
		((Control)(object)ដ).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋鬒\ue0cf\ue4d1", a_);
		((Control)(object)ដ).Size = new Size(60, 21);
		((Control)(object)ដ).TabIndex = 344;
		((TextBoxBase)(object)ដ).Click += ᜩ;
		((Control)(object)ឋ).BackColor = Color.Transparent;
		((BaseItemControl)ឋ).BackgroundStyle.Class = "";
		((BaseItemControl)ឋ).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)ឋ).Location = new Point(246, 207);
		((Control)(object)ឋ).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇ﻉﳋ\uf8cd", a_);
		((Control)(object)ឋ).Size = new Size(86, 27);
		((Control)(object)ឋ).TabIndex = 343;
		((Control)(object)ឋ).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		ឌ.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		ឌ.Border.CornerType = (eCornerType)1;
		((Control)(object)ឌ).Location = new Point(345, 175);
		((Control)(object)ឌ).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋鬒\ue0cf\ue7d1", a_);
		((Control)(object)ឌ).Size = new Size(60, 21);
		((Control)(object)ឌ).TabIndex = 342;
		((TextBoxBase)(object)ឌ).Click += ᜪ;
		((Control)(object)ឍ).BackColor = Color.Transparent;
		((BaseItemControl)ឍ).BackgroundStyle.Class = "";
		((BaseItemControl)ឍ).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)ឍ).Location = new Point(246, 175);
		((Control)(object)ឍ).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇ﻉﳋ\ufbcd", a_);
		((Control)(object)ឍ).Size = new Size(86, 27);
		((Control)(object)ឍ).TabIndex = 341;
		((Control)(object)ឍ).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		ណ.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		ណ.Border.CornerType = (eCornerType)1;
		((Control)(object)ណ).Location = new Point(345, 143);
		((Control)(object)ណ).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋鬒\ue0cf\ue6d1", a_);
		((Control)(object)ណ).Size = new Size(60, 21);
		((Control)(object)ណ).TabIndex = 340;
		((TextBoxBase)(object)ណ).Click += ᜫ;
		((Control)(object)ត).BackColor = Color.Transparent;
		((BaseItemControl)ត).BackgroundStyle.Class = "";
		((BaseItemControl)ត).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)ត).Location = new Point(246, 143);
		((Control)(object)ត).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇ﻉﳋ鬒", a_);
		((Control)(object)ត).Size = new Size(86, 27);
		((Control)(object)ត).TabIndex = 339;
		((Control)(object)ត).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		ថ.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		ថ.Border.CornerType = (eCornerType)1;
		((Control)(object)ថ).Location = new Point(345, 111);
		((Control)(object)ថ).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋鬒\ue0cf\ue1d1", a_);
		((Control)(object)ថ).Size = new Size(60, 21);
		((Control)(object)ថ).TabIndex = 338;
		((TextBoxBase)(object)ថ).Click += ᜬ;
		((Control)(object)ទ).BackColor = Color.Transparent;
		((BaseItemControl)ទ).BackgroundStyle.Class = "";
		((BaseItemControl)ទ).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)ទ).Location = new Point(246, 111);
		((Control)(object)ទ).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇ﻉﳋ\ufdcd", a_);
		((Control)(object)ទ).Size = new Size(86, 27);
		((Control)(object)ទ).TabIndex = 337;
		((Control)(object)ទ).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		ធ.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		ធ.Border.CornerType = (eCornerType)1;
		((Control)(object)ធ).Location = new Point(345, 79);
		((Control)(object)ធ).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋鬒\ue0cf\ue0d1", a_);
		((Control)(object)ធ).Size = new Size(60, 21);
		((Control)(object)ធ).TabIndex = 336;
		((TextBoxBase)(object)ធ).Click += ᜭ;
		((Control)(object)ន).BackColor = Color.Transparent;
		((BaseItemControl)ន).BackgroundStyle.Class = "";
		((BaseItemControl)ន).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)ន).Location = new Point(246, 79);
		((Control)(object)ន).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇ﻉﳋﳍ", a_);
		((Control)(object)ន).Size = new Size(86, 27);
		((Control)(object)ន).TabIndex = 335;
		((Control)(object)ន).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		ប.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		ប.Border.CornerType = (eCornerType)1;
		((Control)(object)ប).Location = new Point(345, 47);
		((Control)(object)ប).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋鬒\ue0cf\ue3d1", a_);
		((Control)(object)ប).Size = new Size(60, 21);
		((Control)(object)ប).TabIndex = 334;
		((TextBoxBase)(object)ប).Click += ᜮ;
		((Control)(object)ផ).BackColor = Color.Transparent;
		((BaseItemControl)ផ).BackgroundStyle.Class = "";
		((BaseItemControl)ផ).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)ផ).Location = new Point(246, 47);
		((Control)(object)ផ).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇ﻉﳋￍ", a_);
		((Control)(object)ផ).Size = new Size(86, 27);
		((Control)(object)ផ).TabIndex = 333;
		((Control)(object)ផ).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		ព.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		ព.Border.CornerType = (eCornerType)1;
		((Control)(object)ព).Location = new Point(345, 15);
		((Control)(object)ព).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋鬒\ue0cf\ue2d1", a_);
		((Control)(object)ព).Size = new Size(60, 21);
		((Control)(object)ព).TabIndex = 332;
		((TextBoxBase)(object)ព).Click += ᜯ;
		((Control)(object)ភ).BackColor = Color.Transparent;
		((BaseItemControl)ភ).BackgroundStyle.Class = "";
		((BaseItemControl)ភ).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)ភ).Location = new Point(246, 15);
		((Control)(object)ភ).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇ﻉﳋﻍ", a_);
		((Control)(object)ភ).Size = new Size(86, 27);
		((Control)(object)ភ).TabIndex = 331;
		((Control)(object)ភ).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		ម.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		ម.Border.CornerType = (eCornerType)1;
		((Control)(object)ម).Location = new Point(121, 241);
		((Control)(object)ម).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋\ufdcd\ue0cf\ue5d1", a_);
		((Control)(object)ម).Size = new Size(60, 21);
		((Control)(object)ម).TabIndex = 330;
		((TextBoxBase)(object)ម).Click += _1733;
		((Control)(object)យ).BackColor = Color.Transparent;
		((BaseItemControl)យ).BackgroundStyle.Class = "";
		((BaseItemControl)យ).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)យ).Location = new Point(22, 241);
		((Control)(object)យ).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇柳ﳋ留", a_);
		((Control)(object)យ).Size = new Size(86, 27);
		((Control)(object)យ).TabIndex = 329;
		((Control)(object)យ).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		រ.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		រ.Border.CornerType = (eCornerType)1;
		((Control)(object)រ).Location = new Point(121, 209);
		((Control)(object)រ).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋\ufdcd\ue0cf\ue4d1", a_);
		((Control)(object)រ).Size = new Size(60, 21);
		((Control)(object)រ).TabIndex = 328;
		((TextBoxBase)(object)រ).Click += _1734;
		((Control)(object)ល).BackColor = Color.Transparent;
		((BaseItemControl)ល).BackgroundStyle.Class = "";
		((BaseItemControl)ល).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)ល).Location = new Point(22, 209);
		((Control)(object)ល).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇柳ﳋ\uf8cd", a_);
		((Control)(object)ល).Size = new Size(86, 27);
		((Control)(object)ល).TabIndex = 327;
		((Control)(object)ល).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		វ.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		វ.Border.CornerType = (eCornerType)1;
		((Control)(object)វ).Location = new Point(121, 177);
		((Control)(object)វ).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋\ufdcd\ue0cf\ue7d1", a_);
		((Control)(object)វ).Size = new Size(60, 21);
		((Control)(object)វ).TabIndex = 326;
		((TextBoxBase)(object)វ).Click += _1735;
		((Control)(object)ឝ).BackColor = Color.Transparent;
		((BaseItemControl)ឝ).BackgroundStyle.Class = "";
		((BaseItemControl)ឝ).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)ឝ).Location = new Point(22, 177);
		((Control)(object)ឝ).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇柳ﳋ\ufbcd", a_);
		((Control)(object)ឝ).Size = new Size(86, 27);
		((Control)(object)ឝ).TabIndex = 325;
		((Control)(object)ឝ).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		ឞ.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		ឞ.Border.CornerType = (eCornerType)1;
		((Control)(object)ឞ).Location = new Point(121, 145);
		((Control)(object)ឞ).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋\ufdcd\ue0cf\ue6d1", a_);
		((Control)(object)ឞ).Size = new Size(60, 21);
		((Control)(object)ឞ).TabIndex = 324;
		((TextBoxBase)(object)ឞ).Click += _1736;
		((Control)(object)ស).BackColor = Color.Transparent;
		((BaseItemControl)ស).BackgroundStyle.Class = "";
		((BaseItemControl)ស).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)ស).Location = new Point(22, 145);
		((Control)(object)ស).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇柳ﳋ鬒", a_);
		((Control)(object)ស).Size = new Size(86, 27);
		((Control)(object)ស).TabIndex = 323;
		((Control)(object)ស).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		ហ.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		ហ.Border.CornerType = (eCornerType)1;
		((Control)(object)ហ).Location = new Point(121, 113);
		((Control)(object)ហ).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋\ufdcd\ue0cf\ue1d1", a_);
		((Control)(object)ហ).Size = new Size(60, 21);
		((Control)(object)ហ).TabIndex = 322;
		((TextBoxBase)(object)ហ).Click += _1737;
		((Control)(object)ឡ).BackColor = Color.Transparent;
		((BaseItemControl)ឡ).BackgroundStyle.Class = "";
		((BaseItemControl)ឡ).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)ឡ).Location = new Point(22, 113);
		((Control)(object)ឡ).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇柳ﳋ\ufdcd", a_);
		((Control)(object)ឡ).Size = new Size(86, 27);
		((Control)(object)ឡ).TabIndex = 321;
		((Control)(object)ឡ).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		អ.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		អ.Border.CornerType = (eCornerType)1;
		((Control)(object)អ).Location = new Point(121, 81);
		((Control)(object)អ).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋\ufdcd\ue0cf\ue0d1", a_);
		((Control)(object)អ).Size = new Size(60, 21);
		((Control)(object)អ).TabIndex = 320;
		((TextBoxBase)(object)អ).Click += _1738;
		((Control)(object)ឣ).BackColor = Color.Transparent;
		((BaseItemControl)ឣ).BackgroundStyle.Class = "";
		((BaseItemControl)ឣ).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)ឣ).Location = new Point(22, 81);
		((Control)(object)ឣ).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇柳ﳋﳍ", a_);
		((Control)(object)ឣ).Size = new Size(86, 27);
		((Control)(object)ឣ).TabIndex = 319;
		((Control)(object)ឣ).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		ឤ.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		ឤ.Border.CornerType = (eCornerType)1;
		((Control)(object)ឤ).Location = new Point(121, 49);
		((Control)(object)ឤ).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋\ufdcd\ue0cf\ue3d1", a_);
		((Control)(object)ឤ).Size = new Size(60, 21);
		((Control)(object)ឤ).TabIndex = 318;
		((TextBoxBase)(object)ឤ).Click += _1739;
		((Control)(object)ឥ).BackColor = Color.Transparent;
		((BaseItemControl)ឥ).BackgroundStyle.Class = "";
		((BaseItemControl)ឥ).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)ឥ).Location = new Point(22, 49);
		((Control)(object)ឥ).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇柳ﳋￍ", a_);
		((Control)(object)ឥ).Size = new Size(86, 27);
		((Control)(object)ឥ).TabIndex = 317;
		((Control)(object)ឥ).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		ឦ.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		ឦ.Border.CornerType = (eCornerType)1;
		((Control)(object)ឦ).Location = new Point(121, 17);
		((Control)(object)ឦ).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋\ufdcd\ue0cf\ue2d1", a_);
		((Control)(object)ឦ).Size = new Size(60, 21);
		((Control)(object)ឦ).TabIndex = 316;
		((TextBoxBase)(object)ឦ).Click += _173A;
		((Control)(object)ឧ).BackColor = Color.Transparent;
		((BaseItemControl)ឧ).BackgroundStyle.Class = "";
		((BaseItemControl)ឧ).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)ឧ).Location = new Point(22, 17);
		((Control)(object)ឧ).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇柳ﳋﻍ", a_);
		((Control)(object)ឧ).Size = new Size(86, 27);
		((Control)(object)ឧ).TabIndex = 315;
		((Control)(object)ឧ).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		ᝧ.AttachedControl = (Control)(object)ᝦ;
		ᝧ.Name = IniFile.b("쪽ꆿꃁ跃닅귇Ꟊﻋ", a_);
		ᝧ.Text = IniFile.b("蓚烗\u0092뒦\uf4c5", a_);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)_180E);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)_180F);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)_᠐);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)_᠑);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)_17FA);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)_17FB);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)_17FC);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)_17FD);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)_17F6);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)_17F7);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)_17F8);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)_17F9);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)_17EC);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)_17ED);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)this.m__1718);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)this.m__1719);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)this.m__171A);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)this.m__171B);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)this.m__171C);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)this.m__171D);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)this.m__171E);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)this.m_ᜟ);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)this.m_ᜠ);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)this.m_ᜡ);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)this.m_ᜢ);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)this.m_ᜣ);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)this.m_ᜤ);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)this.m_ᜥ);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)this.m_ᜦ);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)this.m_ᜧ);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)this.m_ᜨ);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)this.m_ᜩ);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)this.m_ᜪ);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)this.m_ᜫ);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)this.m_ᜬ);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)this.m_ᜭ);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)this.m_ᜮ);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)this.m_ᜯ);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)this.m_ᜰ);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)this.m_ᜱ);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)this.m__1732);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)this.m__1733);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)this.m__1734);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)this.m__1735);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)this.m__1736);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)this.m__1737);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)this.m__1738);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)this.m__1739);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)this.m__173A);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)this.m__173B);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)this.m__173C);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)this.m__173D);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)this.m__173E);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)this.m__173F);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)this.m_ᝀ);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)this.m_ᝁ);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)this.m_ᝂ);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)this.m_ᝃ);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)this.m_ᝄ);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)this.m_ᝅ);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)this.m_ᝆ);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)this.m_ᝇ);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)this.m_ᝈ);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)this.m_ᝉ);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)this.m_ᝊ);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)this.m_ᝋ);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)this.m_ᝌ);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)this.m_ᝍ);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)this.m_ᝎ);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)this.m_ᝏ);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)this.m_ᝐ);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)this.m_ᝑ);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)this.m__1752);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)this.m__1753);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)this.m__1754);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)this.m__1755);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)this.m__1756);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)this.m__1757);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)this.m__1758);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)this.m__1759);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)_175A);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)_175B);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)_175C);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)_175D);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)_175E);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)_175F);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)ᝠ);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)ᝡ);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)ᝢ);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)ᝣ);
		((Control)(object)this.m__1717).Controls.Add((Control)(object)ᝤ);
		((Control)(object)this.m__1717).Dock = DockStyle.Fill;
		((Control)(object)this.m__1717).Location = new Point(0, 26);
		((Control)(object)this.m__1717).Name = IniFile.b("쪽ꆿꃁ蟃꧅ꛇ뻉뻋ꇍ볏苑뗓룕뷗뛙\ueddb", a_);
		((Control)(object)this.m__1717).Padding = new Padding(1);
		((Control)(object)this.m__1717).Size = new Size(544, 480);
		((PanelEx)this.m__1717).Style.BackColor1.Color = Color.FromArgb(142, 179, 231);
		((PanelEx)this.m__1717).Style.BackColor2.Color = Color.FromArgb(223, 237, 254);
		((PanelEx)this.m__1717).Style.Border = (eBorderType)1;
		((PanelEx)this.m__1717).Style.BorderColor.Color = Color.FromArgb(59, 97, 156);
		((PanelEx)this.m__1717).Style.BorderSide = (eBorderSide)11;
		((PanelEx)this.m__1717).Style.GradientAngle = 90;
		((Control)(object)this.m__1717).TabIndex = 1;
		this.m__1717.TabItem = ᝥ;
		_180E.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		_180E.Border.CornerType = (eCornerType)1;
		((Control)(object)_180E).Location = new Point(336, 447);
		((Control)(object)_180E).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋ﳍ\ue1cf\ue1d1", a_);
		((Control)(object)_180E).Size = new Size(60, 21);
		((Control)(object)_180E).TabIndex = 331;
		((TextBoxBase)(object)_180E).Click += ᜋ;
		((Control)(object)_180F).BackColor = Color.Transparent;
		((BaseItemControl)_180F).BackgroundStyle.Class = "";
		((BaseItemControl)_180F).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_180F).Location = new Point(237, 447);
		((Control)(object)_180F).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\uf8c9\ufdcb\ufdcd", a_);
		((Control)(object)_180F).Size = new Size(86, 27);
		((Control)(object)_180F).TabIndex = 330;
		((Control)(object)_180F).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		_᠐.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		_᠐.Border.CornerType = (eCornerType)1;
		((Control)(object)_᠐).Location = new Point(111, 450);
		((Control)(object)_᠐).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋ￍ\ue1cf\ue1d1", a_);
		((Control)(object)_᠐).Size = new Size(60, 21);
		((Control)(object)_᠐).TabIndex = 329;
		((TextBoxBase)(object)_᠐).Click += ᜌ;
		((Control)(object)_᠑).BackColor = Color.Transparent;
		((BaseItemControl)_᠑).BackgroundStyle.Class = "";
		((BaseItemControl)_᠑).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_᠑).Location = new Point(12, 447);
		((Control)(object)_᠑).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9\ufdcb\ufdcd", a_);
		((Control)(object)_᠑).Size = new Size(86, 27);
		((Control)(object)_᠑).TabIndex = 328;
		((Control)(object)_᠑).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		_17FA.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		_17FA.Border.CornerType = (eCornerType)1;
		((Control)(object)_17FA).Location = new Point(336, 420);
		((Control)(object)_17FA).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋ﳍ\ue1cf\ue0d1", a_);
		((Control)(object)_17FA).Size = new Size(60, 21);
		((Control)(object)_17FA).TabIndex = 327;
		((TextBoxBase)(object)_17FA).Click += ᜊ;
		((Control)(object)_17FB).BackColor = Color.Transparent;
		((BaseItemControl)_17FB).BackgroundStyle.Class = "";
		((BaseItemControl)_17FB).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_17FB).Location = new Point(237, 420);
		((Control)(object)_17FB).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\uf8c9\ufdcbﳍ", a_);
		((Control)(object)_17FB).Size = new Size(86, 27);
		((Control)(object)_17FB).TabIndex = 326;
		((Control)(object)_17FB).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		_17FC.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		_17FC.Border.CornerType = (eCornerType)1;
		((Control)(object)_17FC).Location = new Point(111, 423);
		((Control)(object)_17FC).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋ￍ\ue1cf\ue0d1", a_);
		((Control)(object)_17FC).Size = new Size(60, 21);
		((Control)(object)_17FC).TabIndex = 325;
		((TextBoxBase)(object)_17FC).Click += ᜍ;
		((Control)(object)_17FD).BackColor = Color.Transparent;
		((BaseItemControl)_17FD).BackgroundStyle.Class = "";
		((BaseItemControl)_17FD).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_17FD).Location = new Point(12, 423);
		((Control)(object)_17FD).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9\ufdcbﳍ", a_);
		((Control)(object)_17FD).Size = new Size(86, 27);
		((Control)(object)_17FD).TabIndex = 324;
		((Control)(object)_17FD).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		_17F6.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		_17F6.Border.CornerType = (eCornerType)1;
		((Control)(object)_17F6).Location = new Point(336, 390);
		((Control)(object)_17F6).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋ﳍ\ue1cf\ue3d1", a_);
		((Control)(object)_17F6).Size = new Size(60, 21);
		((Control)(object)_17F6).TabIndex = 323;
		((TextBoxBase)(object)_17F6).Click += ᜉ;
		((Control)(object)_17F7).BackColor = Color.Transparent;
		((BaseItemControl)_17F7).BackgroundStyle.Class = "";
		((BaseItemControl)_17F7).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_17F7).Location = new Point(237, 390);
		((Control)(object)_17F7).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\uf8c9\ufdcbￍ", a_);
		((Control)(object)_17F7).Size = new Size(86, 27);
		((Control)(object)_17F7).TabIndex = 322;
		((Control)(object)_17F7).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		_17F8.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		_17F8.Border.CornerType = (eCornerType)1;
		((Control)(object)_17F8).Location = new Point(111, 393);
		((Control)(object)_17F8).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋ￍ\ue1cf\ue3d1", a_);
		((Control)(object)_17F8).Size = new Size(60, 21);
		((Control)(object)_17F8).TabIndex = 321;
		((TextBoxBase)(object)_17F8).Click += ᜎ;
		((Control)(object)_17F9).BackColor = Color.Transparent;
		((BaseItemControl)_17F9).BackgroundStyle.Class = "";
		((BaseItemControl)_17F9).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_17F9).Location = new Point(12, 393);
		((Control)(object)_17F9).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9\ufdcbￍ", a_);
		((Control)(object)_17F9).Size = new Size(86, 27);
		((Control)(object)_17F9).TabIndex = 320;
		((Control)(object)_17F9).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		((Control)(object)_17EC).AccessibleRole = AccessibleRole.PushButton;
		_17EC.ColorTable = (eButtonColor)3;
		((Control)(object)_17EC).Location = new Point(433, 287);
		((Control)(object)_17EC).Name = IniFile.b("\udcbd떿뛁냃꧅ꛇ鋉溜", a_);
		((Control)(object)_17EC).Size = new Size(97, 33);
		((PopupItemControl)_17EC).Style = (eDotNetBarStyle)7;
		((Control)(object)_17EC).TabIndex = 319;
		((Control)(object)_17EC).Text = IniFile.b("뼨嫤", a_);
		((Control)(object)_17EC).Visible = false;
		((Control)(object)_17EC).Click += _1755;
		((Control)(object)_17ED).AccessibleRole = AccessibleRole.PushButton;
		_17ED.ColorTable = (eButtonColor)3;
		((Control)(object)_17ED).Location = new Point(433, 338);
		((Control)(object)_17ED).Name = IniFile.b("\udcbd떿뛁냃꧅ꛇ鋉\uf8cb", a_);
		((Control)(object)_17ED).Size = new Size(97, 33);
		((PopupItemControl)_17ED).Style = (eDotNetBarStyle)7;
		((Control)(object)_17ED).TabIndex = 318;
		((Control)(object)_17ED).Text = IniFile.b("䫛栗", a_);
		((Control)(object)_17ED).Visible = false;
		((Control)(object)_17ED).Click += _1756;
		this.m__1718.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		this.m__1718.Border.CornerType = (eCornerType)1;
		((Control)(object)this.m__1718).Location = new Point(336, 360);
		((Control)(object)this.m__1718).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋\uf7cd\ue0cf\ue1d1", a_);
		((Control)(object)this.m__1718).Size = new Size(60, 21);
		((Control)(object)this.m__1718).TabIndex = 317;
		((TextBoxBase)(object)this.m__1718).Click += _173B;
		((Control)(object)this.m__1719).BackColor = Color.Transparent;
		((BaseItemControl)this.m__1719).BackgroundStyle.Class = "";
		((BaseItemControl)this.m__1719).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)this.m__1719).Location = new Point(237, 360);
		((Control)(object)this.m__1719).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\uf3c9ﳋ\ufdcd", a_);
		((Control)(object)this.m__1719).Size = new Size(86, 27);
		((Control)(object)this.m__1719).TabIndex = 316;
		((Control)(object)this.m__1719).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		((Control)(object)this.m__171A).BackColor = Color.Transparent;
		((BaseItemControl)this.m__171A).BackgroundStyle.Class = "";
		((BaseItemControl)this.m__171A).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)this.m__171A).Location = new Point(409, 330);
		((Control)(object)this.m__171A).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇ﻉ\ufbcb", a_);
		((Control)(object)this.m__171A).Size = new Size(37, 23);
		((Control)(object)this.m__171A).TabIndex = 315;
		this.m__171B.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		this.m__171B.Border.CornerType = (eCornerType)1;
		((Control)(object)this.m__171B).Location = new Point(336, 300);
		((Control)(object)this.m__171B).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋ﳍ\ue1cf\ue2d1", a_);
		((Control)(object)this.m__171B).Size = new Size(60, 21);
		((Control)(object)this.m__171B).TabIndex = 310;
		((TextBoxBase)(object)this.m__171B).Click += _173D;
		((Control)(object)this.m__171C).BackColor = Color.Transparent;
		((BaseItemControl)this.m__171C).BackgroundStyle.Class = "";
		((BaseItemControl)this.m__171C).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)this.m__171C).Location = new Point(237, 300);
		((Control)(object)this.m__171C).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\uf8c9\ufdcbﻍ", a_);
		((Control)(object)this.m__171C).Size = new Size(86, 27);
		((Control)(object)this.m__171C).TabIndex = 309;
		((Control)(object)this.m__171C).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		((Control)(object)this.m__171D).BackColor = Color.Transparent;
		((BaseItemControl)this.m__171D).BackgroundStyle.Class = "";
		((BaseItemControl)this.m__171D).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)this.m__171D).Location = new Point(184, 333);
		((Control)(object)this.m__171D).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\uffc9ﻋ", a_);
		((Control)(object)this.m__171D).Size = new Size(37, 23);
		((Control)(object)this.m__171D).TabIndex = 308;
		this.m__171E.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		this.m__171E.Border.CornerType = (eCornerType)1;
		((Control)(object)this.m__171E).Location = new Point(111, 303);
		((Control)(object)this.m__171E).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋ￍ\ue1cf\ue2d1", a_);
		((Control)(object)this.m__171E).Size = new Size(60, 21);
		((Control)(object)this.m__171E).TabIndex = 307;
		((TextBoxBase)(object)this.m__171E).Click += ᝊ;
		((Control)(object)this.m_ᜟ).BackColor = Color.Transparent;
		((BaseItemControl)this.m_ᜟ).BackgroundStyle.Class = "";
		((BaseItemControl)this.m_ᜟ).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)this.m_ᜟ).Location = new Point(12, 303);
		((Control)(object)this.m_ᜟ).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9\ufdcbﻍ", a_);
		((Control)(object)this.m_ᜟ).Size = new Size(86, 27);
		((Control)(object)this.m_ᜟ).TabIndex = 306;
		((Control)(object)this.m_ᜟ).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		((Control)(object)this.m_ᜠ).BackColor = Color.Transparent;
		((BaseItemControl)this.m_ᜠ).BackgroundStyle.Class = "";
		((BaseItemControl)this.m_ᜠ).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)this.m_ᜠ).Location = new Point(409, 363);
		((Control)(object)this.m_ᜠ).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇ﻉ\uf8cb", a_);
		((Control)(object)this.m_ᜠ).Size = new Size(37, 23);
		((Control)(object)this.m_ᜠ).TabIndex = 304;
		this.m_ᜡ.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		this.m_ᜡ.Border.CornerType = (eCornerType)1;
		((Control)(object)this.m_ᜡ).Location = new Point(111, 363);
		((Control)(object)this.m_ᜡ).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋\uf7cd\ue0cf\ue0d1", a_);
		((Control)(object)this.m_ᜡ).Size = new Size(60, 21);
		((Control)(object)this.m_ᜡ).TabIndex = 303;
		((TextBoxBase)(object)this.m_ᜡ).Click += ᝈ;
		((Control)(object)this.m_ᜢ).BackColor = Color.Transparent;
		((BaseItemControl)this.m_ᜢ).BackgroundStyle.Class = "";
		((BaseItemControl)this.m_ᜢ).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)this.m_ᜢ).Location = new Point(12, 363);
		((Control)(object)this.m_ᜢ).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\uf3c9ﳋﳍ", a_);
		((Control)(object)this.m_ᜢ).Size = new Size(86, 27);
		((Control)(object)this.m_ᜢ).TabIndex = 302;
		((Control)(object)this.m_ᜢ).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		this.m_ᜣ.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		this.m_ᜣ.Border.CornerType = (eCornerType)1;
		((Control)(object)this.m_ᜣ).Location = new Point(336, 330);
		((Control)(object)this.m_ᜣ).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋\uf7cd\ue0cf\ue3d1", a_);
		((Control)(object)this.m_ᜣ).Size = new Size(60, 21);
		((Control)(object)this.m_ᜣ).TabIndex = 301;
		((TextBoxBase)(object)this.m_ᜣ).Click += _173C;
		((Control)(object)this.m_ᜤ).BackColor = Color.Transparent;
		((BaseItemControl)this.m_ᜤ).BackgroundStyle.Class = "";
		((BaseItemControl)this.m_ᜤ).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)this.m_ᜤ).Location = new Point(237, 330);
		((Control)(object)this.m_ᜤ).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\uf3c9ﳋￍ", a_);
		((Control)(object)this.m_ᜤ).Size = new Size(86, 27);
		((Control)(object)this.m_ᜤ).TabIndex = 300;
		((Control)(object)this.m_ᜤ).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		((Control)(object)this.m_ᜥ).BackColor = Color.Transparent;
		((BaseItemControl)this.m_ᜥ).BackgroundStyle.Class = "";
		((BaseItemControl)this.m_ᜥ).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)this.m_ᜥ).Location = new Point(184, 366);
		((Control)(object)this.m_ᜥ).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇ﻉ\uf4cb", a_);
		((Control)(object)this.m_ᜥ).Size = new Size(37, 23);
		((Control)(object)this.m_ᜥ).TabIndex = 299;
		this.m_ᜦ.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		this.m_ᜦ.Border.CornerType = (eCornerType)1;
		((Control)(object)this.m_ᜦ).Location = new Point(111, 333);
		((Control)(object)this.m_ᜦ).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋\uf7cd\ue0cf\ue2d1", a_);
		((Control)(object)this.m_ᜦ).Size = new Size(60, 21);
		((Control)(object)this.m_ᜦ).TabIndex = 298;
		((TextBoxBase)(object)this.m_ᜦ).Click += ᝉ;
		((Control)(object)this.m_ᜧ).BackColor = Color.Transparent;
		((BaseItemControl)this.m_ᜧ).BackgroundStyle.Class = "";
		((BaseItemControl)this.m_ᜧ).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)this.m_ᜧ).Location = new Point(12, 333);
		((Control)(object)this.m_ᜧ).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\uf3c9ﳋﻍ", a_);
		((Control)(object)this.m_ᜧ).Size = new Size(86, 27);
		((Control)(object)this.m_ᜧ).TabIndex = 297;
		((Control)(object)this.m_ᜧ).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		((Control)(object)this.m_ᜨ).BackColor = Color.Transparent;
		((BaseItemControl)this.m_ᜨ).BackgroundStyle.Class = "";
		((BaseItemControl)this.m_ᜨ).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)this.m_ᜨ).Location = new Point(409, 297);
		((Control)(object)this.m_ᜨ).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇柳", a_);
		((Control)(object)this.m_ᜨ).Size = new Size(37, 23);
		((Control)(object)this.m_ᜨ).TabIndex = 277;
		((Control)(object)this.m_ᜩ).BackColor = Color.Transparent;
		((BaseItemControl)this.m_ᜩ).BackgroundStyle.Class = "";
		((BaseItemControl)this.m_ᜩ).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)this.m_ᜩ).Location = new Point(409, 242);
		((Control)(object)this.m_ᜩ).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\uffc9", a_);
		((Control)(object)this.m_ᜩ).Size = new Size(37, 23);
		((Control)(object)this.m_ᜩ).TabIndex = 276;
		((Control)(object)this.m_ᜩ).Text = IniFile.b("펽궿", a_);
		((Control)(object)this.m_ᜪ).BackColor = Color.Transparent;
		((BaseItemControl)this.m_ᜪ).BackgroundStyle.Class = "";
		((BaseItemControl)this.m_ᜪ).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)this.m_ᜪ).Location = new Point(409, 211);
		((Control)(object)this.m_ᜪ).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufdc9", a_);
		((Control)(object)this.m_ᜪ).Size = new Size(37, 23);
		((Control)(object)this.m_ᜪ).TabIndex = 275;
		((Control)(object)this.m_ᜪ).Text = IniFile.b("펽궿", a_);
		((Control)(object)this.m_ᜫ).BackColor = Color.Transparent;
		((BaseItemControl)this.m_ᜫ).BackgroundStyle.Class = "";
		((BaseItemControl)this.m_ᜫ).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)this.m_ᜫ).Location = new Point(409, 198);
		((Control)(object)this.m_ᜫ).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\uf3c9", a_);
		((Control)(object)this.m_ᜫ).Size = new Size(37, 23);
		((Control)(object)this.m_ᜫ).TabIndex = 274;
		((Control)(object)this.m_ᜬ).BackColor = Color.Transparent;
		((BaseItemControl)this.m_ᜬ).BackgroundStyle.Class = "";
		((BaseItemControl)this.m_ᜬ).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)this.m_ᜬ).Location = new Point(408, 151);
		((Control)(object)this.m_ᜬ).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9\ufdcb", a_);
		((Control)(object)this.m_ᜬ).Size = new Size(37, 23);
		((Control)(object)this.m_ᜬ).TabIndex = 273;
		((Control)(object)this.m_ᜬ).Text = IniFile.b("펽궿\uedc1럃", a_);
		((Control)(object)this.m_ᜭ).BackColor = Color.Transparent;
		((BaseItemControl)this.m_ᜭ).BackgroundStyle.Class = "";
		((BaseItemControl)this.m_ᜭ).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)this.m_ᜭ).Location = new Point(408, 120);
		((Control)(object)this.m_ᜭ).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9ￋ", a_);
		((Control)(object)this.m_ᜭ).Size = new Size(37, 23);
		((Control)(object)this.m_ᜭ).TabIndex = 272;
		((Control)(object)this.m_ᜭ).Text = IniFile.b("펽궿\uedc1럃", a_);
		((Control)(object)this.m_ᜮ).BackColor = Color.Transparent;
		((BaseItemControl)this.m_ᜮ).BackgroundStyle.Class = "";
		((BaseItemControl)this.m_ᜮ).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)this.m_ᜮ).Location = new Point(409, 89);
		((Control)(object)this.m_ᜮ).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9頋", a_);
		((Control)(object)this.m_ᜮ).Size = new Size(37, 23);
		((Control)(object)this.m_ᜮ).TabIndex = 271;
		((Control)(object)this.m_ᜮ).Text = IniFile.b("펽궿\uedc1럃", a_);
		((Control)(object)this.m_ᜯ).BackColor = Color.Transparent;
		((BaseItemControl)this.m_ᜯ).BackgroundStyle.Class = "";
		((BaseItemControl)this.m_ᜯ).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)this.m_ᜯ).Location = new Point(409, 57);
		((Control)(object)this.m_ᜯ).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9\ufbcb", a_);
		((Control)(object)this.m_ᜯ).Size = new Size(37, 23);
		((Control)(object)this.m_ᜯ).TabIndex = 270;
		((Control)(object)this.m_ᜯ).Text = IniFile.b("펽궿\uedc1럃", a_);
		((Control)(object)this.m_ᜰ).BackColor = Color.Transparent;
		((BaseItemControl)this.m_ᜰ).BackgroundStyle.Class = "";
		((BaseItemControl)this.m_ᜰ).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)this.m_ᜰ).Location = new Point(408, 27);
		((Control)(object)this.m_ᜰ).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9\uf4cb", a_);
		((Control)(object)this.m_ᜰ).Size = new Size(47, 23);
		((Control)(object)this.m_ᜰ).TabIndex = 269;
		((Control)(object)this.m_ᜰ).Text = IniFile.b("펽궿\uedc1럃\uecc5믇", a_);
		((Control)(object)this.m_ᜱ).BackColor = Color.Transparent;
		((BaseItemControl)this.m_ᜱ).BackgroundStyle.Class = "";
		((BaseItemControl)this.m_ᜱ).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)this.m_ᜱ).Location = new Point(409, 0);
		((Control)(object)this.m_ᜱ).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9\uf5cb", a_);
		((Control)(object)this.m_ᜱ).Size = new Size(37, 23);
		((Control)(object)this.m_ᜱ).TabIndex = 268;
		((Control)(object)this.m_ᜱ).Text = IniFile.b("펽궿\uedc1럃", a_);
		this.m__1732.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		this.m__1732.Border.CornerType = (eCornerType)1;
		((Control)(object)this.m__1732).Location = new Point(336, 270);
		((Control)(object)this.m__1732).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋ﳍ\ue0cf\uebd1", a_);
		((Control)(object)this.m__1732).Size = new Size(60, 21);
		((Control)(object)this.m__1732).TabIndex = 263;
		((TextBoxBase)(object)this.m__1732).Click += _173E;
		((Control)(object)this.m__1733).BackColor = Color.Transparent;
		((BaseItemControl)this.m__1733).BackgroundStyle.Class = "";
		((BaseItemControl)this.m__1733).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)this.m__1733).Location = new Point(237, 270);
		((Control)(object)this.m__1733).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\uf8c9ﳋ\uf7cd", a_);
		((Control)(object)this.m__1733).Size = new Size(86, 27);
		((Control)(object)this.m__1733).TabIndex = 262;
		((Control)(object)this.m__1733).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		((Control)(object)this.m__1734).BackColor = Color.Transparent;
		((BaseItemControl)this.m__1734).BackgroundStyle.Class = "";
		((BaseItemControl)this.m__1734).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)this.m__1734).Location = new Point(184, 300);
		((Control)(object)this.m__1734).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\uf8c9ￋ", a_);
		((Control)(object)this.m__1734).Size = new Size(37, 23);
		((Control)(object)this.m__1734).TabIndex = 261;
		this.m__1735.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		this.m__1735.Border.CornerType = (eCornerType)1;
		((Control)(object)this.m__1735).Location = new Point(111, 273);
		((Control)(object)this.m__1735).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋ￍ\ue0cf\uebd1", a_);
		((Control)(object)this.m__1735).Size = new Size(60, 21);
		((Control)(object)this.m__1735).TabIndex = 260;
		((TextBoxBase)(object)this.m__1735).Click += ᝋ;
		((Control)(object)this.m__1736).BackColor = Color.Transparent;
		((BaseItemControl)this.m__1736).BackgroundStyle.Class = "";
		((BaseItemControl)this.m__1736).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)this.m__1736).Location = new Point(12, 273);
		((Control)(object)this.m__1736).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9ﳋ\uf7cd", a_);
		((Control)(object)this.m__1736).Size = new Size(86, 27);
		((Control)(object)this.m__1736).TabIndex = 259;
		((Control)(object)this.m__1736).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		this.m__1737.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		this.m__1737.Border.CornerType = (eCornerType)1;
		((Control)(object)this.m__1737).Location = new Point(336, 240);
		((Control)(object)this.m__1737).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋ﳍ\ue0cf\uead1", a_);
		((Control)(object)this.m__1737).Size = new Size(60, 21);
		((Control)(object)this.m__1737).TabIndex = 254;
		((TextBoxBase)(object)this.m__1737).Click += _173F;
		((Control)(object)this.m__1738).BackColor = Color.Transparent;
		((BaseItemControl)this.m__1738).BackgroundStyle.Class = "";
		((BaseItemControl)this.m__1738).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)this.m__1738).Location = new Point(237, 240);
		((Control)(object)this.m__1738).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\uf8c9ﳋ\uf6cd", a_);
		((Control)(object)this.m__1738).Size = new Size(86, 27);
		((Control)(object)this.m__1738).TabIndex = 253;
		((Control)(object)this.m__1738).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		((Control)(object)this.m__1739).BackColor = Color.Transparent;
		((BaseItemControl)this.m__1739).BackgroundStyle.Class = "";
		((BaseItemControl)this.m__1739).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)this.m__1739).Location = new Point(184, 245);
		((Control)(object)this.m__1739).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9溜", a_);
		((Control)(object)this.m__1739).Size = new Size(37, 23);
		((Control)(object)this.m__1739).TabIndex = 252;
		((Control)(object)this.m__1739).Text = IniFile.b("펽궿", a_);
		this.m__173A.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		this.m__173A.Border.CornerType = (eCornerType)1;
		((Control)(object)this.m__173A).Location = new Point(111, 243);
		((Control)(object)this.m__173A).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋ￍ\ue0cf\uead1", a_);
		((Control)(object)this.m__173A).Size = new Size(60, 21);
		((Control)(object)this.m__173A).TabIndex = 251;
		((TextBoxBase)(object)this.m__173A).Click += ᝌ;
		((Control)(object)this.m__173B).BackColor = Color.Transparent;
		((BaseItemControl)this.m__173B).BackgroundStyle.Class = "";
		((BaseItemControl)this.m__173B).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)this.m__173B).Location = new Point(12, 243);
		((Control)(object)this.m__173B).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9ﳋ\uf6cd", a_);
		((Control)(object)this.m__173B).Size = new Size(86, 27);
		((Control)(object)this.m__173B).TabIndex = 250;
		((Control)(object)this.m__173B).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		((Control)(object)this.m__173C).AccessibleRole = AccessibleRole.PushButton;
		this.m__173C.ColorTable = (eButtonColor)3;
		((Control)(object)this.m__173C).Location = new Point(433, 392);
		((Control)(object)this.m__173C).Name = IniFile.b("\udcbd떿뛁냃꧅ꛇ鋉\ufdcb", a_);
		((Control)(object)this.m__173C).Size = new Size(97, 33);
		((PopupItemControl)this.m__173C).Style = (eDotNetBarStyle)7;
		((Control)(object)this.m__173C).TabIndex = 249;
		((Control)(object)this.m__173C).Text = IniFile.b("揲飤", a_);
		((Control)(object)this.m__173C).Click += _1759;
		this.m__173D.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		this.m__173D.Border.CornerType = (eCornerType)1;
		((Control)(object)this.m__173D).Location = new Point(336, 210);
		((Control)(object)this.m__173D).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋ﳍ\ue0cf\ue5d1", a_);
		((Control)(object)this.m__173D).Size = new Size(60, 21);
		((Control)(object)this.m__173D).TabIndex = 216;
		((TextBoxBase)(object)this.m__173D).Click += ᝀ;
		((Control)(object)this.m__173E).BackColor = Color.Transparent;
		((BaseItemControl)this.m__173E).BackgroundStyle.Class = "";
		((BaseItemControl)this.m__173E).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)this.m__173E).Location = new Point(237, 210);
		((Control)(object)this.m__173E).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\uf8c9ﳋ留", a_);
		((Control)(object)this.m__173E).Size = new Size(86, 27);
		((Control)(object)this.m__173E).TabIndex = 215;
		((Control)(object)this.m__173E).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		this.m__173F.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		this.m__173F.Border.CornerType = (eCornerType)1;
		((Control)(object)this.m__173F).Location = new Point(336, 180);
		((Control)(object)this.m__173F).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋ﳍ\ue0cf\ue4d1", a_);
		((Control)(object)this.m__173F).Size = new Size(60, 21);
		((Control)(object)this.m__173F).TabIndex = 214;
		((TextBoxBase)(object)this.m__173F).Click += ᝁ;
		((Control)(object)this.m_ᝀ).BackColor = Color.Transparent;
		((BaseItemControl)this.m_ᝀ).BackgroundStyle.Class = "";
		((BaseItemControl)this.m_ᝀ).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)this.m_ᝀ).Location = new Point(237, 180);
		((Control)(object)this.m_ᝀ).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\uf8c9ﳋ\uf8cd", a_);
		((Control)(object)this.m_ᝀ).Size = new Size(86, 27);
		((Control)(object)this.m_ᝀ).TabIndex = 213;
		((Control)(object)this.m_ᝀ).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		this.m_ᝁ.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		this.m_ᝁ.Border.CornerType = (eCornerType)1;
		((Control)(object)this.m_ᝁ).Location = new Point(336, 150);
		((Control)(object)this.m_ᝁ).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋ﳍ\ue0cf\ue7d1", a_);
		((Control)(object)this.m_ᝁ).Size = new Size(60, 21);
		((Control)(object)this.m_ᝁ).TabIndex = 212;
		((TextBoxBase)(object)this.m_ᝁ).Click += ᝂ;
		((Control)(object)this.m_ᝂ).BackColor = Color.Transparent;
		((BaseItemControl)this.m_ᝂ).BackgroundStyle.Class = "";
		((BaseItemControl)this.m_ᝂ).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)this.m_ᝂ).Location = new Point(237, 150);
		((Control)(object)this.m_ᝂ).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\uf8c9ﳋ\ufbcd", a_);
		((Control)(object)this.m_ᝂ).Size = new Size(86, 27);
		((Control)(object)this.m_ᝂ).TabIndex = 211;
		((Control)(object)this.m_ᝂ).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		this.m_ᝃ.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		this.m_ᝃ.Border.CornerType = (eCornerType)1;
		((Control)(object)this.m_ᝃ).Location = new Point(336, 120);
		((Control)(object)this.m_ᝃ).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋ﳍ\ue0cf\ue6d1", a_);
		((Control)(object)this.m_ᝃ).Size = new Size(60, 21);
		((Control)(object)this.m_ᝃ).TabIndex = 210;
		((TextBoxBase)(object)this.m_ᝃ).Click += ᝃ;
		((Control)(object)this.m_ᝄ).BackColor = Color.Transparent;
		((BaseItemControl)this.m_ᝄ).BackgroundStyle.Class = "";
		((BaseItemControl)this.m_ᝄ).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)this.m_ᝄ).Location = new Point(237, 120);
		((Control)(object)this.m_ᝄ).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\uf8c9ﳋ鬒", a_);
		((Control)(object)this.m_ᝄ).Size = new Size(86, 27);
		((Control)(object)this.m_ᝄ).TabIndex = 209;
		((Control)(object)this.m_ᝄ).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		this.m_ᝅ.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		this.m_ᝅ.Border.CornerType = (eCornerType)1;
		((Control)(object)this.m_ᝅ).Location = new Point(336, 90);
		((Control)(object)this.m_ᝅ).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋ﳍ\ue0cf\ue1d1", a_);
		((Control)(object)this.m_ᝅ).Size = new Size(60, 21);
		((Control)(object)this.m_ᝅ).TabIndex = 208;
		((TextBoxBase)(object)this.m_ᝅ).Click += ᝄ;
		((Control)(object)this.m_ᝆ).BackColor = Color.Transparent;
		((BaseItemControl)this.m_ᝆ).BackgroundStyle.Class = "";
		((BaseItemControl)this.m_ᝆ).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)this.m_ᝆ).Location = new Point(237, 90);
		((Control)(object)this.m_ᝆ).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\uf8c9ﳋ\ufdcd", a_);
		((Control)(object)this.m_ᝆ).Size = new Size(86, 27);
		((Control)(object)this.m_ᝆ).TabIndex = 207;
		((Control)(object)this.m_ᝆ).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		this.m_ᝇ.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		this.m_ᝇ.Border.CornerType = (eCornerType)1;
		((Control)(object)this.m_ᝇ).Location = new Point(336, 60);
		((Control)(object)this.m_ᝇ).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋ﳍ\ue0cf\ue0d1", a_);
		((Control)(object)this.m_ᝇ).Size = new Size(60, 21);
		((Control)(object)this.m_ᝇ).TabIndex = 206;
		((TextBoxBase)(object)this.m_ᝇ).Click += ᝅ;
		((Control)(object)this.m_ᝈ).BackColor = Color.Transparent;
		((BaseItemControl)this.m_ᝈ).BackgroundStyle.Class = "";
		((BaseItemControl)this.m_ᝈ).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)this.m_ᝈ).Location = new Point(237, 60);
		((Control)(object)this.m_ᝈ).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\uf8c9ﳋﳍ", a_);
		((Control)(object)this.m_ᝈ).Size = new Size(86, 27);
		((Control)(object)this.m_ᝈ).TabIndex = 205;
		((Control)(object)this.m_ᝈ).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		this.m_ᝉ.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		this.m_ᝉ.Border.CornerType = (eCornerType)1;
		((Control)(object)this.m_ᝉ).Location = new Point(336, 30);
		((Control)(object)this.m_ᝉ).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋ﳍ\ue0cf\ue3d1", a_);
		((Control)(object)this.m_ᝉ).Size = new Size(60, 21);
		((Control)(object)this.m_ᝉ).TabIndex = 204;
		((TextBoxBase)(object)this.m_ᝉ).Click += ᝆ;
		((Control)(object)this.m_ᝊ).BackColor = Color.Transparent;
		((BaseItemControl)this.m_ᝊ).BackgroundStyle.Class = "";
		((BaseItemControl)this.m_ᝊ).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)this.m_ᝊ).Location = new Point(237, 30);
		((Control)(object)this.m_ᝊ).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\uf8c9ﳋￍ", a_);
		((Control)(object)this.m_ᝊ).Size = new Size(86, 27);
		((Control)(object)this.m_ᝊ).TabIndex = 203;
		((Control)(object)this.m_ᝊ).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		this.m_ᝋ.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		this.m_ᝋ.Border.CornerType = (eCornerType)1;
		((Control)(object)this.m_ᝋ).Location = new Point(336, 0);
		((Control)(object)this.m_ᝋ).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋ﳍ\ue0cf\ue2d1", a_);
		((Control)(object)this.m_ᝋ).Size = new Size(60, 21);
		((Control)(object)this.m_ᝋ).TabIndex = 202;
		((TextBoxBase)(object)this.m_ᝋ).Click += ᝇ;
		((Control)(object)this.m_ᝌ).BackColor = Color.Transparent;
		((BaseItemControl)this.m_ᝌ).BackgroundStyle.Class = "";
		((BaseItemControl)this.m_ᝌ).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)this.m_ᝌ).Location = new Point(237, 0);
		((Control)(object)this.m_ᝌ).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\uf8c9ﳋﻍ", a_);
		((Control)(object)this.m_ᝌ).Size = new Size(86, 27);
		((Control)(object)this.m_ᝌ).TabIndex = 201;
		((Control)(object)this.m_ᝌ).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		((Control)(object)this.m_ᝍ).BackColor = Color.Transparent;
		((BaseItemControl)this.m_ᝍ).BackgroundStyle.Class = "";
		((BaseItemControl)this.m_ᝍ).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)this.m_ᝍ).Location = new Point(184, 212);
		((Control)(object)this.m_ᝍ).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\uf2c9", a_);
		((Control)(object)this.m_ᝍ).Size = new Size(37, 23);
		((Control)(object)this.m_ᝍ).TabIndex = 200;
		((Control)(object)this.m_ᝍ).Text = IniFile.b("펽궿", a_);
		this.m_ᝎ.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		this.m_ᝎ.Border.CornerType = (eCornerType)1;
		((Control)(object)this.m_ᝎ).Location = new Point(111, 213);
		((Control)(object)this.m_ᝎ).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋ￍ\ue0cf\ue5d1", a_);
		((Control)(object)this.m_ᝎ).Size = new Size(60, 21);
		((Control)(object)this.m_ᝎ).TabIndex = 199;
		((TextBoxBase)(object)this.m_ᝎ).Click += ᝍ;
		((Control)(object)this.m_ᝏ).BackColor = Color.Transparent;
		((BaseItemControl)this.m_ᝏ).BackgroundStyle.Class = "";
		((BaseItemControl)this.m_ᝏ).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)this.m_ᝏ).Location = new Point(12, 213);
		((Control)(object)this.m_ᝏ).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9ﳋ留", a_);
		((Control)(object)this.m_ᝏ).Size = new Size(86, 27);
		((Control)(object)this.m_ᝏ).TabIndex = 198;
		((Control)(object)this.m_ᝏ).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		((Control)(object)this.m_ᝐ).BackColor = Color.Transparent;
		((BaseItemControl)this.m_ᝐ).BackgroundStyle.Class = "";
		((BaseItemControl)this.m_ᝐ).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)this.m_ᝐ).Location = new Point(184, 201);
		((Control)(object)this.m_ᝐ).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9ﳋ", a_);
		((Control)(object)this.m_ᝐ).Size = new Size(37, 23);
		((Control)(object)this.m_ᝐ).TabIndex = 197;
		this.m_ᝑ.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		this.m_ᝑ.Border.CornerType = (eCornerType)1;
		((Control)(object)this.m_ᝑ).Location = new Point(111, 183);
		((Control)(object)this.m_ᝑ).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋ￍ\ue0cf\ue4d1", a_);
		((Control)(object)this.m_ᝑ).Size = new Size(60, 21);
		((Control)(object)this.m_ᝑ).TabIndex = 196;
		((TextBoxBase)(object)this.m_ᝑ).Click += ᝎ;
		((Control)(object)this.m__1752).BackColor = Color.Transparent;
		((BaseItemControl)this.m__1752).BackgroundStyle.Class = "";
		((BaseItemControl)this.m__1752).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)this.m__1752).Location = new Point(12, 183);
		((Control)(object)this.m__1752).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9ﳋ\uf8cd", a_);
		((Control)(object)this.m__1752).Size = new Size(86, 27);
		((Control)(object)this.m__1752).TabIndex = 195;
		((Control)(object)this.m__1752).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		((Control)(object)this.m__1753).BackColor = Color.Transparent;
		((BaseItemControl)this.m__1753).BackgroundStyle.Class = "";
		((BaseItemControl)this.m__1753).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)this.m__1753).Location = new Point(184, 156);
		((Control)(object)this.m__1753).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9ﻋ", a_);
		((Control)(object)this.m__1753).Size = new Size(37, 23);
		((Control)(object)this.m__1753).TabIndex = 194;
		((Control)(object)this.m__1753).Text = IniFile.b("펽궿\uedc1럃", a_);
		this.m__1754.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		this.m__1754.Border.CornerType = (eCornerType)1;
		((Control)(object)this.m__1754).Location = new Point(111, 153);
		((Control)(object)this.m__1754).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋ￍ\ue0cf\ue7d1", a_);
		((Control)(object)this.m__1754).Size = new Size(60, 21);
		((Control)(object)this.m__1754).TabIndex = 193;
		((TextBoxBase)(object)this.m__1754).Click += ᝏ;
		((Control)(object)this.m__1755).BackColor = Color.Transparent;
		((BaseItemControl)this.m__1755).BackgroundStyle.Class = "";
		((BaseItemControl)this.m__1755).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)this.m__1755).Location = new Point(12, 153);
		((Control)(object)this.m__1755).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9ﳋ\ufbcd", a_);
		((Control)(object)this.m__1755).Size = new Size(86, 27);
		((Control)(object)this.m__1755).TabIndex = 192;
		((Control)(object)this.m__1755).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		((Control)(object)this.m__1756).BackColor = Color.Transparent;
		((BaseItemControl)this.m__1756).BackgroundStyle.Class = "";
		((BaseItemControl)this.m__1756).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)this.m__1756).Location = new Point(184, 125);
		((Control)(object)this.m__1756).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9\uf8cb", a_);
		((Control)(object)this.m__1756).Size = new Size(37, 23);
		((Control)(object)this.m__1756).TabIndex = 191;
		((Control)(object)this.m__1756).Text = IniFile.b("펽궿\uedc1럃", a_);
		this.m__1757.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		this.m__1757.Border.CornerType = (eCornerType)1;
		((Control)(object)this.m__1757).Location = new Point(111, 123);
		((Control)(object)this.m__1757).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋ￍ\ue0cf\ue6d1", a_);
		((Control)(object)this.m__1757).Size = new Size(60, 21);
		((Control)(object)this.m__1757).TabIndex = 190;
		((TextBoxBase)(object)this.m__1757).Click += ᝐ;
		((Control)(object)this.m__1758).BackColor = Color.Transparent;
		((BaseItemControl)this.m__1758).BackgroundStyle.Class = "";
		((BaseItemControl)this.m__1758).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)this.m__1758).Location = new Point(12, 123);
		((Control)(object)this.m__1758).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9ﳋ鬒", a_);
		((Control)(object)this.m__1758).Size = new Size(86, 27);
		((Control)(object)this.m__1758).TabIndex = 189;
		((Control)(object)this.m__1758).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		((Control)(object)this.m__1759).BackColor = Color.Transparent;
		((BaseItemControl)this.m__1759).BackgroundStyle.Class = "";
		((BaseItemControl)this.m__1759).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)this.m__1759).Location = new Point(184, 94);
		((Control)(object)this.m__1759).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇ﻉ", a_);
		((Control)(object)this.m__1759).Size = new Size(37, 23);
		((Control)(object)this.m__1759).TabIndex = 188;
		((Control)(object)this.m__1759).Text = IniFile.b("펽궿\uedc1럃", a_);
		_175A.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		_175A.Border.CornerType = (eCornerType)1;
		((Control)(object)_175A).Location = new Point(111, 93);
		((Control)(object)_175A).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋ￍ\ue0cf\ue1d1", a_);
		((Control)(object)_175A).Size = new Size(60, 21);
		((Control)(object)_175A).TabIndex = 187;
		((TextBoxBase)(object)_175A).Click += ᝑ;
		((Control)(object)_175B).BackColor = Color.Transparent;
		((BaseItemControl)_175B).BackgroundStyle.Class = "";
		((BaseItemControl)_175B).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_175B).Location = new Point(12, 93);
		((Control)(object)_175B).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9ﳋ\ufdcd", a_);
		((Control)(object)_175B).Size = new Size(86, 27);
		((Control)(object)_175B).TabIndex = 186;
		((Control)(object)_175B).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		((Control)(object)_175C).BackColor = Color.Transparent;
		((BaseItemControl)_175C).BackgroundStyle.Class = "";
		((BaseItemControl)_175C).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_175C).Location = new Point(184, 62);
		((Control)(object)_175C).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇ﳉ", a_);
		((Control)(object)_175C).Size = new Size(37, 23);
		((Control)(object)_175C).TabIndex = 185;
		((Control)(object)_175C).Text = IniFile.b("펽궿\uedc1럃", a_);
		_175D.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		_175D.Border.CornerType = (eCornerType)1;
		((Control)(object)_175D).Location = new Point(111, 63);
		((Control)(object)_175D).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋ￍ\ue0cf\ue0d1", a_);
		((Control)(object)_175D).Size = new Size(60, 21);
		((Control)(object)_175D).TabIndex = 184;
		((TextBoxBase)(object)_175D).Click += _1752;
		((Control)(object)_175E).BackColor = Color.Transparent;
		((BaseItemControl)_175E).BackgroundStyle.Class = "";
		((BaseItemControl)_175E).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_175E).Location = new Point(12, 63);
		((Control)(object)_175E).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9ﳋﳍ", a_);
		((Control)(object)_175E).Size = new Size(86, 27);
		((Control)(object)_175E).TabIndex = 183;
		((Control)(object)_175E).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		((Control)(object)_175F).BackColor = Color.Transparent;
		((BaseItemControl)_175F).BackgroundStyle.Class = "";
		((BaseItemControl)_175F).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)_175F).Location = new Point(184, 33);
		((Control)(object)_175F).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		((Control)(object)_175F).Size = new Size(47, 23);
		((Control)(object)_175F).TabIndex = 182;
		((Control)(object)_175F).Text = IniFile.b("펽궿\uedc1럃\uecc5믇", a_);
		ᝠ.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		ᝠ.Border.CornerType = (eCornerType)1;
		((Control)(object)ᝠ).Location = new Point(111, 33);
		((Control)(object)ᝠ).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋ￍ\ue0cf\ue3d1", a_);
		((Control)(object)ᝠ).Size = new Size(60, 21);
		((Control)(object)ᝠ).TabIndex = 181;
		((TextBoxBase)(object)ᝠ).Click += _1753;
		((Control)(object)ᝡ).BackColor = Color.Transparent;
		((BaseItemControl)ᝡ).BackgroundStyle.Class = "";
		((BaseItemControl)ᝡ).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)ᝡ).Location = new Point(12, 33);
		((Control)(object)ᝡ).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9ﳋￍ", a_);
		((Control)(object)ᝡ).Size = new Size(86, 27);
		((Control)(object)ᝡ).TabIndex = 180;
		((Control)(object)ᝡ).Text = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9", a_);
		((Control)(object)ᝢ).BackColor = Color.Transparent;
		((BaseItemControl)ᝢ).BackgroundStyle.Class = "";
		((BaseItemControl)ᝢ).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)ᝢ).Location = new Point(184, 3);
		((Control)(object)ᝢ).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\uf8c9", a_);
		((Control)(object)ᝢ).Size = new Size(37, 23);
		((Control)(object)ᝢ).TabIndex = 179;
		((Control)(object)ᝢ).Text = IniFile.b("펽궿\uedc1럃", a_);
		ᝣ.Border.Class = IniFile.b("\ueabdꖿ뫁냃蓅Ꟈ닉軋ꇍꋏ뛑뇓ꓕ", a_);
		ᝣ.Border.CornerType = (eCornerType)1;
		((Control)(object)ᝣ).Location = new Point(111, 3);
		((Control)(object)ᝣ).Name = IniFile.b("쪽ꖿ뫁냃蓅Ꟈ닉铋ￍ\ue0cf\ue2d1", a_);
		((Control)(object)ᝣ).Size = new Size(60, 21);
		((Control)(object)ᝣ).TabIndex = 178;
		((TextBoxBase)(object)ᝣ).Click += _1754;
		((Control)(object)ᝤ).BackColor = Color.Transparent;
		((BaseItemControl)ᝤ).BackgroundStyle.Class = "";
		((BaseItemControl)ᝤ).BackgroundStyle.CornerType = (eCornerType)1;
		((Control)(object)ᝤ).Location = new Point(12, 3);
		((Control)(object)ᝤ).Name = IniFile.b("튽ꆿꃁꇃ\uaac5郇\ufbc9ﳋﻍ", a_);
		((Control)(object)ᝤ).Size = new Size(86, 27);
		((Control)(object)ᝤ).TabIndex = 177;
		((Control)(object)ᝤ).Text = IniFile.b("\ue6bd\uddedঘ\udb53悛", a_);
		ᝥ.AttachedControl = (Control)(object)this.m__1717;
		ᝥ.Name = IniFile.b("쪽ꆿꃁ跃닅귇Ꟊ\ufdcb", a_);
		ᝥ.Text = IniFile.b("蓚烗\u0092뒦\uf7c5", a_);
		AutoScaleDimensions = new SizeF(6f, 12f);
		AutoScaleMode = AutoScaleMode.Font;
		BackColor = Color.Transparent;
		Controls.Add((Control)(object)this.m__1716);
		Controls.Add((Control)(object)this.m__1714);
		Controls.Add((Control)(object)this.m__1715);
		Controls.Add((Control)(object)this.m__1713);
		Controls.Add((Control)(object)this.m__1712);
		Controls.Add((Control)(object)this.m_ᜑ);
		Name = IniFile.b("\uebbd뎿ꟁ뛃藅Ꟈ\ua4c9룋볍뿏뻑蓓럕\uaad7믙", a_);
		Size = new Size(544, 506);
		((ISupportInitialize)this.m__1716).EndInit();
		this.m__1716.ResumeLayout(false);
		((Control)(object)ឩ).ResumeLayout(false);
		((Control)(object)ᝦ).ResumeLayout(false);
		((Control)(object)this.m__1717).ResumeLayout(false);
		ResumeLayout(performLayout: false);
	}
}
