using System.Globalization;
using System.IO;

namespace DXFLibrary;

public class Writer
{
	public static void Write(Document d, Stream s)
	{
		StreamWriter streamWriter = new StreamWriter(s);
		WriteHeader(d.header, streamWriter);
		WriteTables(d.tables, streamWriter);
		WriteBlocks(d.blocks, streamWriter);
		WriteEntities(d.entities, streamWriter);
		WriteData(new Data(0, "EOF"), streamWriter);
		streamWriter.Close();
	}

	private static void WriteHeader(Header h, StreamWriter sr)
	{
		if (h != null)
		{
			WriteElement(h, sr);
		}
	}

	private static void WriteEntities(Entities e, StreamWriter sr)
	{
		if (e != null)
		{
			WriteElement(e, sr);
		}
	}

	private static void WriteBlocks(Blocks b, StreamWriter sr)
	{
		if (b != null)
		{
			WriteElement(b, sr);
		}
	}

	private static void WriteTables(Tables t, StreamWriter sr)
	{
		if (t != null)
		{
			WriteElement(t, sr);
		}
	}

	private static void WriteElement(Element e, StreamWriter sr)
	{
		if (e == null)
		{
			return;
		}
		if (e.s != null)
		{
			sr.Write(e.s);
			return;
		}
		WriteData(e.startTag, sr);
		for (int i = 0; i < e.DataCount(); i++)
		{
			WriteData(e.GetData(i), sr);
		}
		for (int j = 0; j < e.ElementCount(); j++)
		{
			WriteElement(e.GetElement(j), sr);
		}
		WriteData(e.endTag, sr);
	}

	private static void WriteData(Data d, StreamWriter sr)
	{
		if (d.code != -10)
		{
			sr.Write(d.code);
			sr.Write("\n");
			if (d.data.GetType().ToString() == "System.Double")
			{
				sr.Write(((double)d.data).ToString(CultureInfo.InvariantCulture));
			}
			else
			{
				sr.Write(d.data);
			}
			sr.Write("\n");
		}
	}
}
