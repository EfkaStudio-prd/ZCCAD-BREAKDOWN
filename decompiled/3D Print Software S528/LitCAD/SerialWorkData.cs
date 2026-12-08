using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace LitCAD;

public class SerialWorkData
{
	public static void SerializecalibWorkData(string strFileName, MachinePara serializableObject)
	{
		FileStream fileStream = new FileStream(strFileName, FileMode.Create);
		try
		{
			if (true)
			{
			}
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			binaryFormatter.Serialize(fileStream, serializableObject);
			fileStream.Flush();
			fileStream.Close();
		}
		finally
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (fileStream != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					((IDisposable)fileStream).Dispose();
					num = 0;
					continue;
				case 0:
					break;
				}
				break;
			}
		}
	}

	public static object UnSerializeCalibWorkData(string strFileName)
	{
		switch (0)
		{
		default:
		{
			FileStream fileStream = new FileStream(strFileName, FileMode.Open);
			MachinePara result;
			try
			{
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				result = (MachinePara)binaryFormatter.Deserialize(fileStream);
				fileStream.Close();
			}
			finally
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					default:
						if (fileStream != null)
						{
							num = 0;
							continue;
						}
						break;
					case 0:
						((IDisposable)fileStream).Dispose();
						num = 1;
						continue;
					case 1:
						if (1 == 0)
						{
						}
						break;
					}
					break;
				}
			}
			return result;
		}
		}
	}
}
