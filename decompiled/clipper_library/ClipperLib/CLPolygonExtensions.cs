using System;
using System.Collections.Generic;
using System.Linq;

namespace ClipperLib;

public static class CLPolygonExtensions
{
	public static List<IntPoint> CleanClosedPolygon(this List<IntPoint> polygon, double distance = 1.415)
	{
		if (polygon.Count == 0)
		{
			return new List<IntPoint>();
		}
		List<IntPoint> list = new List<IntPoint>(polygon);
		double distSqrd = distance * distance;
		HashSet<int> hashSet = new HashSet<int>();
		for (int i = 0; i < list.Count - 2; i++)
		{
			IntPoint pt = list[i];
			for (int j = i + 2; j < list.Count; j++)
			{
				IntPoint pt2 = list[j];
				bool flag = true;
				for (int k = i + 1; k < j; k++)
				{
					IntPoint pt3 = list[k];
					if (!Clipper.SlopesNearCollinear(pt, pt3, pt2, distSqrd))
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					for (int l = i + 1; l < j; l++)
					{
						hashSet.Add(l);
					}
					continue;
				}
				i = j - 2;
				break;
			}
		}
		List<int> list2 = hashSet.ToList();
		list2.Sort();
		for (int num = list2.Count - 1; num >= 0; num--)
		{
			list.RemoveAt(list2[num]);
		}
		return list;
	}

	public static List<IntPoint> CreateFromString(string polygonString, double scale = 1.0)
	{
		List<IntPoint> list = new List<IntPoint>();
		string[] array = polygonString.Split(',');
		int num = 2;
		if (polygonString.Contains("width"))
		{
			num = 4;
		}
		for (int i = 0; i < array.Length - 1; i += num)
		{
			string text = array[i];
			string text2 = array[i + 1];
			IntPoint item = new IntPoint(double.Parse(text.Substring(text.IndexOf(':') + 1)) * scale, double.Parse(text2.Substring(3)) * scale);
			list.Add(item);
		}
		return list;
	}

	public static double DegreesToRadians(double degrees)
	{
		return degrees * (Math.PI / 180.0);
	}

	public static int FindClosestIndex(this List<IntPoint> polygon, IntPoint position)
	{
		int result = -1;
		long num = long.MaxValue;
		for (int i = 0; i < polygon.Count; i++)
		{
			IntPoint intPoint = polygon[i];
			long num2 = (intPoint - position).Length();
			if (num2 < num)
			{
				num = num2;
				result = i;
			}
		}
		return result;
	}

	public static IntRect GetBounds(this List<IntPoint> inPolygon)
	{
		if (inPolygon.Count == 0)
		{
			return new IntRect(0L, 0L, 0L, 0L);
		}
		IntRect result = new IntRect
		{
			minX = inPolygon[0].X
		};
		result.maxX = result.minX;
		result.minY = inPolygon[0].Y;
		result.maxY = result.minY;
		for (int i = 1; i < inPolygon.Count; i++)
		{
			if (inPolygon[i].X < result.minX)
			{
				result.minX = inPolygon[i].X;
			}
			else if (inPolygon[i].X > result.maxX)
			{
				result.maxX = inPolygon[i].X;
			}
			if (inPolygon[i].Y > result.maxY)
			{
				result.maxY = inPolygon[i].Y;
			}
			else if (inPolygon[i].Y < result.minY)
			{
				result.minY = inPolygon[i].Y;
			}
		}
		return result;
	}

	public static IntPoint GetPositionAllongPath(this List<IntPoint> polygon, double ratioAlongPath, bool isClosed = true)
	{
		IntPoint result = default;
		long num = polygon.PolygonLength(isClosed);
		long num2 = (long)((double)num * ratioAlongPath + 0.5);
		long num3 = 0L;
		if (polygon.Count > 1)
		{
			result = polygon[0];
			IntPoint intPoint = polygon[0];
			int count = polygon.Count;
			for (int i = 1; i < (isClosed ? (count + 1) : count); i++)
			{
				IntPoint intPoint2 = polygon[i % count];
				long num4 = (intPoint2 - intPoint).Length();
				if (num3 + num4 > num2)
				{
					long num5 = num2 - num3;
					IntPoint intPoint3 = (intPoint2 - intPoint) * num5 / num4;
					return intPoint + intPoint3;
				}
				result = intPoint2;
				num3 += num4;
				intPoint = intPoint2;
			}
		}
		return result;
	}

	public static long PolygonLength(this List<IntPoint> polygon, bool isClosed = true)
	{
		long num = 0L;
		if (polygon.Count > 1)
		{
			IntPoint intPoint = polygon[0];
			if (isClosed)
			{
				intPoint = polygon[polygon.Count - 1];
			}
			for (int i = ((!isClosed) ? 1 : 0); i < polygon.Count; i++)
			{
				IntPoint intPoint2 = polygon[i];
				num += (intPoint - intPoint2).Length();
				intPoint = intPoint2;
			}
		}
		return num;
	}

	public static double PolygonLengthSquared(this List<IntPoint> polygon, bool isClosed = true)
	{
		double num = 0.0;
		if (polygon.Count > 1)
		{
			IntPoint intPoint = polygon[0];
			if (isClosed)
			{
				intPoint = polygon[polygon.Count - 1];
			}
			for (int i = ((!isClosed) ? 1 : 0); i < polygon.Count; i++)
			{
				IntPoint intPoint2 = polygon[i];
				num += (double)(intPoint - intPoint2).LengthSquared();
				intPoint = intPoint2;
			}
		}
		return num;
	}

	public static List<IntPoint> ReversePolygon(this List<IntPoint> polygonToReverse)
	{
		List<IntPoint> list = new List<IntPoint>(polygonToReverse);
		list.Reverse();
		int count = list.Count;
		long width = list[0].Width;
		long speed = list[0].Speed;
		for (int i = 0; i < count - 1; i++)
		{
			list[i] = new IntPoint(list[i])
			{
				Width = list[i + 1].Width,
				Speed = list[i + 1].Speed
			};
		}
		list[count - 1] = new IntPoint(list[count - 1])
		{
			Width = width,
			Speed = speed
		};
		return list;
	}

	public static string WriteToString(this List<IntPoint> polygon)
	{
		string text = "";
		foreach (IntPoint item in polygon)
		{
			text = text + item.ToString() + ",";
		}
		return text;
	}
}
