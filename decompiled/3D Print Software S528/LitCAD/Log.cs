using System;
using System.IO;
using System.Text;
using LitCAD.ApplicationServices;

namespace LitCAD;

public class Log
{
	private string ᜀ;

	private string ᜁ;

	public Log(string path, string name)
	{
		int a_ = 11;
		base._002Ector();
		ᜀ = path;
		ᜁ = Selections.b("䉬", a_) + name;
	}

	public void WriteLog(string log1, string log2)
	{
		int a_ = 10;
		try
		{
			if (true)
			{
			}
			DirectoryInfo directoryInfo = Directory.CreateDirectory(ᜀ);
			FileStream fileStream = new FileStream(ᜀ + ᜁ, FileMode.Append);
			StreamWriter streamWriter = new StreamWriter(fileStream, Encoding.Default);
			streamWriter.WriteLine(DateTime.Now.ToString() + Selections.b("敫", a_) + log1 + Selections.b("敫", a_) + log2);
			streamWriter.Close();
			fileStream.Close();
		}
		catch
		{
		}
	}
}
