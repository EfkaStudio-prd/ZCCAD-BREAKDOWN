using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace ParaMeter;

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
		int a_ = 11;
		WritePrivateProfileString(b("귈껊ꯌ껎ꓐ뿒ꇔ", a_), Key, Value, iniPath);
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
		int a_ = 5;
		return readIni(b("Ꟃꃄꇆ\ua8c8뻊ꇌ믎", a_), Key);
	}

	public bool existINIFile()
	{
		return File.Exists(iniPath);
	}

	internal static string b(string A_0, int A_1)
	{
		char[] array = A_0.ToCharArray();
		int num = 232796093 + A_1;
		int num2 = 0;
		if (num2 >= 1)
		{
			goto IL_0014;
		}
		goto IL_0047;
		IL_0014:
		int num3 = num2;
		char num4 = array[num3];
		byte b = (byte)((num4 & 0xFF) ^ num++);
		byte b2 = (byte)(((int)num4 >> 8) ^ num++);
		byte b3 = b2;
		b2 = b;
		b = b3;
		array[num3] = (char)((b2 << 8) | b);
		num2++;
		goto IL_0047;
		IL_0047:
		if (num2 >= array.Length)
		{
			return string.Intern(new string(array));
		}
		goto IL_0014;
	}
}
