using System.Collections.Generic;

namespace ClipperLib;

public static class CLPolygonsExtensions
{
	public static List<List<IntPoint>> CreateFromString(string polygonsPackedString, double scale = 1.0)
	{
		List<List<IntPoint>> list = new List<List<IntPoint>>();
		string[] array = polygonsPackedString.Split('|');
		string[] array2 = array;
		foreach (string polygonString in array2)
		{
			List<IntPoint> list2 = CLPolygonExtensions.CreateFromString(polygonString, scale);
			if (list2.Count > 0)
			{
				list.Add(list2);
			}
		}
		return list;
	}

	public static IntRect GetBounds(this List<List<IntPoint>> polygons)
	{
		IntRect intRect = new IntRect(long.MaxValue, long.MaxValue, long.MinValue, long.MinValue);
		foreach (List<IntPoint> polygon in polygons)
		{
			IntRect bounds = polygon.GetBounds();
			intRect = intRect.ExpandToInclude(bounds);
		}
		return intRect;
	}

	public static List<List<IntPoint>> Offset(this List<List<IntPoint>> polygons, double distance)
	{
		ClipperOffset clipperOffset = new ClipperOffset();
		clipperOffset.AddPaths(polygons, JoinType.jtMiter, EndType.etClosedPolygon);
		List<List<IntPoint>> solution = new List<List<IntPoint>>();
		clipperOffset.Execute(ref solution, distance);
		return solution;
	}

	public static long PolygonLength(this List<List<IntPoint>> polygons, bool areClosed = true)
	{
		long num = 0L;
		for (int i = 0; i < polygons.Count; i++)
		{
			num += polygons[i].PolygonLength(areClosed);
		}
		return num;
	}

	public static string WriteToString(this List<List<IntPoint>> polygons)
	{
		string text = "";
		foreach (List<IntPoint> polygon in polygons)
		{
			text = text + polygon.WriteToString() + "|";
		}
		return text;
	}
}
