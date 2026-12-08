using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;

namespace LitCAD.Windows;

public class GroupPoint
{
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private List<cncPoint> ᜀ;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private DirrectionGroupPoint ᜁ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private bool ᜂ;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private bool ᜃ;

	public List<cncPoint> Points
	{
		[CompilerGenerated]
		get
		{
			return ᜀ;
		}
		[CompilerGenerated]
		set
		{
			ᜀ = value;
		}
	}

	public DirrectionGroupPoint Dirrect
	{
		[CompilerGenerated]
		get
		{
			return ᜁ;
		}
		[CompilerGenerated]
		set
		{
			ᜁ = value;
		}
	}

	public bool Selected
	{
		[CompilerGenerated]
		get
		{
			return ᜂ;
		}
		[CompilerGenerated]
		set
		{
			ᜂ = value;
		}
	}

	public bool IndividualPoints
	{
		[CompilerGenerated]
		get
		{
			return ᜃ;
		}
		[CompilerGenerated]
		set
		{
			ᜃ = value;
		}
	}

	public GroupPoint Clone()
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			GroupPoint groupPoint = new GroupPoint();
			groupPoint.Selected = Selected;
			groupPoint.Dirrect = Dirrect;
			groupPoint.IndividualPoints = IndividualPoints;
			groupPoint.Points = new List<cncPoint>();
			using (List<cncPoint>.Enumerator enumerator = Points.GetEnumerator())
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						num = 4;
						continue;
					case 4:
					{
						if (!enumerator.MoveNext())
						{
							num = 3;
							continue;
						}
						cncPoint current = enumerator.Current;
						groupPoint.Points.Add(current.Clone());
						num = 2;
						continue;
					}
					case 3:
						num = 0;
						continue;
					case 0:
						break;
					}
					break;
				}
			}
			return groupPoint;
		}
		}
	}

	public GroupPoint()
	{
		Points = new List<cncPoint>();
		Selected = false;
		Dirrect = DirrectionGroupPoint.Left;
		IndividualPoints = false;
	}

	public GroupPoint(List<cncPoint> _points, bool _select = false, DirrectionGroupPoint _dir = DirrectionGroupPoint.Left, bool _individ = false)
	{
		Points = _points;
		Selected = _select;
		Dirrect = _dir;
		IndividualPoints = _individ;
	}

	public PointF[] GetArray()
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			PointF[] array = new PointF[Points.Count];
			int num = 0;
			using (List<cncPoint>.Enumerator enumerator = Points.GetEnumerator())
			{
				int num2 = 3;
				while (true)
				{
					switch (num2)
					{
					default:
						num2 = 1;
						continue;
					case 1:
					{
						if (!enumerator.MoveNext())
						{
							num2 = 4;
							continue;
						}
						cncPoint current = enumerator.Current;
						array[num++] = new PointF((float)current.X, (float)current.Y);
						num2 = 0;
						continue;
					}
					case 4:
						num2 = 2;
						continue;
					case 2:
						break;
					}
					break;
				}
			}
			return array;
		}
		}
	}
}
