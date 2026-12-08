using LitMath;

namespace LitCAD.DatabaseServices;

public class ObjectSnapPoint
{
	private ObjectSnapMode _type = ObjectSnapMode.Undefined;

	private Vector2 _position = new Vector2(0.0, 0.0);

	public ObjectSnapMode type
	{
		get
		{
			return _type;
		}
		set
		{
			_type = value;
		}
	}

	public Vector2 position
	{
		get
		{
			return _position;
		}
		set
		{
			_position = value;
		}
	}

	public ObjectSnapPoint(ObjectSnapMode type, Vector2 pos)
	{
		_type = type;
		_position = pos;
	}
}
