using LitCAD.DatabaseServices;
using LitMath;

namespace LitCAD.ApplicationServices;

public struct Selection
{
	private ObjectId ᜀ;

	private Vector2 ᜁ;

	public ObjectId objectId
	{
		get
		{
			return ᜀ;
		}
		set
		{
			ᜀ = value;
		}
	}

	public Vector2 position
	{
		get
		{
			return ᜁ;
		}
		set
		{
			ᜁ = value;
		}
	}

	public Selection(ObjectId objectId, Vector2 pickPosition)
	{
		ᜀ = objectId;
		ᜁ = pickPosition;
	}
}
