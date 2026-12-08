using LitCAD.DatabaseServices;

internal abstract class ᝑ
{
	internal abstract bool ᜀ(Bounding A_0, Entity A_1);

	internal virtual bool ᜁ(Bounding A_0, Entity A_1)
	{
		return A_0.Contains(A_1.bounding);
	}
}
