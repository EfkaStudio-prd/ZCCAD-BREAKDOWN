using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using LitCAD.ApplicationServices;

namespace LitCAD;

public class IniFile
{
	public string iniPath;

	[DllImport("kernel32")]
	private static extern long WritePrivateProfileString(string A_0, string A_1, string A_2, string A_3);

	[DllImport("kernel32")]
	private static extern int GetPrivateProfileString(string A_0, string A_1, string A_2, StringBuilder A_3, int A_4, string A_5);

	public IniFile(string iniPath = "./default.ini")
	{
		this.iniPath = iniPath;
	}

	public void writeIni(string Section, string Key, string Value)
	{
		WritePrivateProfileString(Section, Key, Value, iniPath);
	}

	public void writeIni(string Key, string Value)
	{
		int a_ = 2;
		WritePrivateProfileString(Selections.b("c\u0365\u0e67୩ᥫɭѯ", a_), Key, Value, iniPath);
	}

	public string readIni(string Section, string Key)
	{
		if (true)
		{
		}
		StringBuilder stringBuilder = new StringBuilder(256);
		int privateProfileString = GetPrivateProfileString(Section, Key, "", stringBuilder, 256, iniPath);
		return stringBuilder.ToString();
	}

	public string readIni(string Key)
	{
		int a_ = 13;
		return readIni(Selections.b("୮ᑰᕲᑴɶᕸ\u0f7a", a_), Key);
	}

	public bool existINIFile()
	{
		return File.Exists(iniPath);
	}
}
