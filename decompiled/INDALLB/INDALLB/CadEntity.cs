using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using LitCAD.DatabaseServices;
using LitMath;

namespace INDALLB;

[Serializable]
public class CadEntity : ICloneable
{
	public DashStyle DashStyle { get; set; }

	public Color Color { get; set; }

	public Entity Entity { get; set; }

	public CadEntity()
	{
		DashStyle = DashStyle.Custom;
		Color = Color.White;
	}

	public CadEntity(Entity entity)
	{
		DashStyle = DashStyle.Solid;
		Color = Color.White;
		Entity = entity;
	}

	public CadEntity(Entity entity, Color color)
	{
		DashStyle = DashStyle.Solid;
		Color = color;
		Entity = entity;
	}

	public void Draw(Graphics g, Vector3 wordzero, float zoom)
	{
		if (Entity == null)
		{
			return;
		}
		Pen pen = new Pen(Color, 1f);
		pen.DashStyle = DashStyle;
		try
		{
			if (Entity is Circle)
			{
				Circle circle = ConvertToWord(wordzero, zoom) as Circle;
				RectangleF rect = new RectangleF((float)circle.center.x - (float)circle.radius, (float)circle.center.y - (float)circle.radius, (float)circle.radius * 2f, (float)circle.radius * 2f);
				g.DrawArc(pen, rect, 0f, 360f);
				return;
			}
			if (Entity is Line)
			{
				Line line = ConvertToWord(wordzero, zoom) as Line;
				g.DrawLine(pen, (float)line.startPoint.x, (float)line.startPoint.y, (float)line.endPoint.x, (float)line.endPoint.y);
				return;
			}
			if (Entity is Polyline)
			{
				Polyline polyline = ConvertToWord(wordzero, zoom) as Polyline;
				for (int i = 0; i < polyline.NumberOfVertices - 1; i++)
				{
					PointF pt = new PointF((float)polyline.GetPointAt(i).x, (float)polyline.GetPointAt(i).y);
					PointF pt2 = new PointF((float)polyline.GetPointAt(i + 1).x, (float)polyline.GetPointAt(i + 1).y);
					g.DrawLine(pen, pt, pt2);
				}
				return;
			}
			if (Entity is Arc)
			{
				Arc arc = ConvertToWord(wordzero, zoom) as Arc;
				float x = (float)arc.center.x - (float)arc.radius;
				float y = (float)arc.center.y - (float)arc.radius;
				float num = (float)arc.radius * 2f;
				float height = num;
				RectangleF rect2 = new RectangleF(x, y, num, height);
				try
				{
					double num2 = NormalizeRadianAngle(arc.startAngle);
					double num3 = NormalizeRadianAngle(arc.endAngle);
					num2 = Utils.RadianToDegree(arc.startAngle);
					num3 = Utils.RadianToDegree(arc.endAngle);
					g.DrawArc(pen, rect2, (float)(0.0 - num2), (float)num3);
					return;
				}
				catch
				{
					return;
				}
			}
			if (Entity is Bezier)
			{
				Entity entity = ConvertToWord(wordzero, zoom);
				Bezier val = (Bezier)(object)((entity is Bezier) ? entity : null);
				List<PointF> list = new List<PointF>();
				foreach (Vector3 point in val.GetPoints())
				{
					list.Add(new PointF((float)point.x, (float)point.y));
				}
				g.DrawCurve(pen, list.ToArray());
			}
			else if (Entity is Dot)
			{
				Entity entity2 = ConvertToWord(wordzero, zoom);
				Dot val2 = (Dot)(object)((entity2 is Dot) ? entity2 : null);
				g.DrawRectangle(pen, (float)val2.basePoint.x, (float)val2.basePoint.y, 1f, 1f);
			}
		}
		catch
		{
		}
	}

	private double NormalizeRadianAngle(double rad)
	{
		double num = rad % (Math.PI * 2.0);
		if (num < 0.0)
		{
			num += Math.PI * 2.0;
		}
		return num;
	}

	public Entity ConvertToWord(Vector3 wordzero, float zoom)
	{
		try
		{
			Entity entity = Entity.Clone() as Entity;
			if (entity is Circle)
			{
				Circle circle = entity as Circle;
				circle.center *= zoom;
				circle.center = new Vector3(circle.center.x + wordzero.x, wordzero.y - circle.center.y, circle.center.z + wordzero.z);
				circle.radius *= zoom;
				entity = circle;
			}
			else if (entity is Line)
			{
				Line line = entity as Line;
				line.startPoint *= zoom;
				line.startPoint = new Vector3(line.startPoint.x + wordzero.x, wordzero.y - line.startPoint.y, line.startPoint.z + wordzero.z);
				line.endPoint *= zoom;
				line.endPoint = new Vector3(line.endPoint.x + wordzero.x, wordzero.y - line.endPoint.y, line.endPoint.z + wordzero.z);
				entity = line;
			}
			else if (entity is Polyline)
			{
				Polyline polyline = entity as Polyline;
				for (int i = 0; i < polyline.NumberOfVertices; i++)
				{
					polyline.SetPointAt(i, polyline.GetPointAt(i) * zoom);
					polyline.SetPointAt(i, new Vector3(polyline.GetPointAt(i).x + wordzero.x, wordzero.y - polyline.GetPointAt(i).y, polyline.GetPointAt(i).z + wordzero.z));
				}
				entity = polyline;
			}
			else if (entity is Arc)
			{
				Arc arc = entity as Arc;
				arc.center *= zoom;
				arc.center = new Vector3(arc.center.x + wordzero.x, wordzero.y - arc.center.y, arc.center.z + wordzero.z);
				arc.radius *= zoom;
				entity = arc;
			}
			else if (entity is Bezier)
			{
				Bezier val = (Bezier)(object)((entity is Bezier) ? entity : null);
				for (int j = 0; j < val.NumberOfVertices; j++)
				{
					val.SetPointAt(j, val.GetPointAt(j) * zoom);
					val.SetPointAt(j, new Vector3(val.GetPointAt(j).x + wordzero.x, wordzero.y - val.GetPointAt(j).y, val.GetPointAt(j).z + wordzero.z));
				}
				entity = (Entity)(object)val;
			}
			return entity;
		}
		catch (Exception ex)
		{
			throw ex;
		}
	}

	public object Clone()
	{
		CadEntity cadEntity = new CadEntity();
		cadEntity.Color = Color;
		cadEntity.Entity = Entity.Clone() as Entity;
		cadEntity.DashStyle = DashStyle;
		return cadEntity;
	}
}
