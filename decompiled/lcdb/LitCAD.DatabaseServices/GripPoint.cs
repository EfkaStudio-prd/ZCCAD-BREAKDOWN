using LitMath;

namespace LitCAD.DatabaseServices;

public class GripPoint
{
	private GripPointType _type = GripPointType.Undefined;

	private Vector2 _position = new Vector2(0.0, 0.0);

	private object _xdata1 = null;

	private object _xdata2 = null;

	public GripPointType type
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

	public object xData1
	{
		get
		{
			return _xdata1;
		}
		set
		{
			_xdata1 = value;
		}
	}

	public object xData2
	{
		get
		{
			return _xdata2;
		}
		set
		{
			_xdata2 = value;
		}
	}

	public GripPoint(GripPointType type, Vector2 position)
	{
		_type = type;
		_position = position;
	}
}
