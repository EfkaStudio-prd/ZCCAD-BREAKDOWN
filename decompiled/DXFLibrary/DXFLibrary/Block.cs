namespace DXFLibrary;

public class Block : Element
{
	public Block()
	{
		dataAcceptanceList.AddRange(new int[14]
		{
			0, 5, 102, 330, 100, 8, 70, 10, 20, 30,
			3, 1, 4, 2
		});
		startTag = new Data(0, "BLOCK");
	}

	public Block(string s)
		: base(s)
	{
	}

	public void SetEndBlk(EndBlk eb)
	{
		if (elements.Count > 0 && ((Element)elements[elements.Count - 1]).Name == "ENDBLK")
		{
			elements.RemoveAt(data.Count - 1);
		}
		elements.Add(eb);
	}

	public void AddEntity(Entity e)
	{
		if (data.Count == 0)
		{
			elements.Add(e);
		}
		else
		{
			elements.Insert(elements.Count - 1, e);
		}
	}

	public void SetLayer(string l)
	{
		int indexFor = GetIndexFor(8);
		if (indexFor > -1)
		{
			data.RemoveAt(indexFor);
			data.Insert(indexFor, new Data(8, l));
		}
		else
		{
			data.Add(new Data(8, l));
		}
	}

	public void SetPosition(double x, double y, double z)
	{
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		Data data2 = default;
		Data data3 = default;
		foreach (Data datum in base.data)
		{
			if (datum.code == 10)
			{
				data2 = datum;
				flag = true;
			}
			if (datum.code == 20)
			{
				data3 = datum;
				flag2 = true;
			}
			if (datum.code == 30)
			{
				flag3 = true;
			}
		}
		if (flag)
		{
			data2.data = x;
		}
		else
		{
			data2.code = 10;
			data2.data = x;
			data.Add(data2);
		}
		if (flag2)
		{
			data3.data = y;
		}
		else
		{
			data3.code = 20;
			data3.data = y;
			data.Add(data3);
		}
		if (!flag3)
		{
			data3.code = 30;
			data3.data = y;
			data.Add(data3);
		}
	}

	public void SetName(string name)
	{
		AddReplace(2, name);
	}

	public void SetHandle(string handle)
	{
		AddReplace(5, handle);
	}

	public void SetFlag(short flag)
	{
		AddReplace(70, flag);
	}
}
