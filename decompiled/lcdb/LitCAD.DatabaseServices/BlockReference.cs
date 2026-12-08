using LitMath;

namespace LitCAD.DatabaseServices;

public class BlockReference : Entity
{
	public override string className => "BlockReference";

	public override Bounding bounding => default;

	public override object Clone()
	{
		return base.Clone() as BlockReference;
	}

	protected override DBObject CreateInstance()
	{
		return new BlockReference();
	}

	public override void Scale(double xscale, double yscale, Vector2 Center)
	{
	}

	public override void SetWorkOver(int nIndex)
	{
	}

	public override void SetDYP(int nIndex)
	{
	}

	public override void SetFirstP(Vector2 FistPoint)
	{
	}

	public override void Translate(Vector2 translation)
	{
	}

	public override void TransformBy(Matrix3 transform)
	{
	}
}
