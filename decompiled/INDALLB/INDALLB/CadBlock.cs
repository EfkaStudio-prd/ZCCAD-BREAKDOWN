using System;
using System.Collections.Generic;
using System.Drawing;
using LitMath;

namespace INDALLB;

public class CadBlock : ICloneable
{
	private double _angle = 0.0;

	private Vector3 _insertPossion = new Vector3(0.0, 0.0, 0.0);

	public List<CadEntity> Entitys { get; set; }

	public Vector3 InsetPossition
	{
		get
		{
			return InsetPossition;
		}
		set
		{
			Translate(value - _insertPossion);
			_insertPossion = value;
		}
	}

	public Vector3 Center { get; set; }

	public double Angle
	{
		get
		{
			return _angle;
		}
		set
		{
			RotateEntity(value - _angle);
			_angle = value;
		}
	}

	private void RotateEntity(double angle)
	{
		if (Entitys == null || Entitys.Count < 1)
		{
			return;
		}
		foreach (CadEntity entity in Entitys)
		{
			CadEntity cadEntity = entity;
			if (angle != 0.0)
			{
				cadEntity.Entity.Translate(-Center);
				Matrix3 transform = Matrix3.Rotate(angle);
				cadEntity.Entity.TransformBy(transform);
				cadEntity.Entity.Translate(Center);
			}
		}
	}

	private void Translate(Vector3 value)
	{
		if (Entitys == null || Entitys.Count < 1)
		{
			return;
		}
		foreach (CadEntity entity in Entitys)
		{
			CadEntity cadEntity = entity;
			cadEntity.Entity.Translate(value);
		}
	}

	public CadBlock()
	{
		Entitys = new List<CadEntity>();
		InsetPossition = new Vector3(0.0, 0.0, 0.0);
		Center = new Vector3(0.0, 0.0, 0.0);
	}

	public void Draw(Graphics g, Vector3 wordzero, float zoom)
	{
		if (Entitys == null || Entitys.Count < 1)
		{
			return;
		}
		foreach (CadEntity entity in Entitys)
		{
			CadEntity cadEntity = entity.Clone() as CadEntity;
			cadEntity.Draw(g, wordzero, zoom);
		}
	}

	public object Clone()
	{
		CadBlock cadBlock = new CadBlock();
		cadBlock.Center = new Vector3(Center.x, Center.y, Center.z);
		cadBlock.Angle = Angle;
		cadBlock.InsetPossition = new Vector3(InsetPossition.x, InsetPossition.y, InsetPossition.z);
		foreach (CadEntity entity in Entitys)
		{
			cadBlock.Entitys.Add(entity.Clone() as CadEntity);
		}
		return cadBlock;
	}
}
