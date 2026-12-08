namespace DXFLibrary;

public class Header : Section
{
	internal Header()
		: base("HEADER")
	{
	}

	public int VariableCount()
	{
		return elements.Count;
	}

	public Variable getVariable(int index)
	{
		return (Variable)elements[index];
	}

	public object valueOf(string varName)
	{
		foreach (Variable element in elements)
		{
			if (element.VarName == varName)
			{
				return element.Value;
			}
		}
		return null;
	}

	public void addVariable(Variable v)
	{
		elements.Add(v);
	}
}
