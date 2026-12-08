using System.Collections.Generic;
using System.Drawing;

namespace OutPutG;

public class GroupPoint
{
	public List<cncPoint> Points { get; set; }

	public DirrectionGroupPoint Dirrect { get; set; }

	public bool Selected { get; set; }

	public bool IndividualPoints { get; set; }

	public int nDYIndex { get; set; }

	public int nTCFlag { get; set; }

	public GroupPoint Clone()
	{
		GroupPoint groupPoint = new GroupPoint();
		groupPoint.Selected = Selected;
		groupPoint.Dirrect = Dirrect;
		groupPoint.IndividualPoints = IndividualPoints;
		groupPoint.nTCFlag = nTCFlag;
		groupPoint.Points = new List<cncPoint>();
		foreach (cncPoint point in Points)
		{
			groupPoint.Points.Add(point.Clone());
		}
		return groupPoint;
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
		PointF[] array = new PointF[Points.Count];
		int num = 0;
		foreach (cncPoint point in Points)
		{
			ref PointF reference = ref array[num++];
			reference = new PointF((float)point.X, (float)point.Y);
		}
		return array;
	}
}
