using System;
using System.IO;
using System.Text;

namespace OutPutG;

public class Log
{
	private string LogPath;

	private string LogName;

	public Log(string path, string name)
	{
		LogPath = path;
		LogName = "/" + name;
	}

	public void WriteLog(string log1, string log2)
	{
		try
		{
			DirectoryInfo directoryInfo = Directory.CreateDirectory(LogPath);
			FileStream fileStream = new FileStream(LogPath + LogName, FileMode.Append);
			StreamWriter streamWriter = new StreamWriter(fileStream, Encoding.Default);
			streamWriter.WriteLine(DateTime.Now.ToString() + "\t" + log1 + "\t" + log2);
			streamWriter.Close();
			fileStream.Close();
		}
		catch
		{
		}
	}
}
