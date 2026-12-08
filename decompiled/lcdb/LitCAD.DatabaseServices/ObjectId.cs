using System;

namespace LitCAD.DatabaseServices;

public struct ObjectId : IComparable<ObjectId>, IEquatable<ObjectId>
{
	private uint _id;

	public uint id => _id;

	public static ObjectId Null => new ObjectId(0u);

	public bool isNull => _id == 0;

	internal ObjectId(uint id = 0u)
	{
		_id = id;
	}

	public override string ToString()
	{
		return _id.ToString();
	}

	internal static bool TryParse(string s, out ObjectId result)
	{
		uint result2 = 0u;
		if (uint.TryParse(s, out result2))
		{
			result = new ObjectId(result2);
			return true;
		}
		result = Null;
		return false;
	}

	public override bool Equals(object obj)
	{
		if (!(obj is ObjectId))
		{
			return false;
		}
		return Equals((ObjectId)obj);
	}

	public bool Equals(ObjectId other)
	{
		return _id == other._id;
	}

	public override int GetHashCode()
	{
		return _id.GetHashCode();
	}

	public int CompareTo(ObjectId other)
	{
		return _id.CompareTo(other._id);
	}

	public static bool operator ==(ObjectId lhs, ObjectId rhs)
	{
		return lhs.Equals(rhs);
	}

	public static bool operator !=(ObjectId lhs, ObjectId rhs)
	{
		return !(lhs == rhs);
	}
}
