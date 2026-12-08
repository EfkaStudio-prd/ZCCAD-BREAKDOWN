using System.Collections.Generic;
using ClipperLib;
using NestingLibPort.Algorithm;

namespace NestingLibPort.Data;

public class Vector
{
	public double x;

	public double y;

	public int id;

	public double rotation;

	public List<List<IntPoint>> nfp;

	public Vector(double x, double y, int id, double rotation)
	{
		this.x = x;
		this.y = y;
		this.id = id;
		this.rotation = rotation;
		nfp = new List<List<IntPoint>>();
	}

	public Vector(double x, double y, int id, double rotation, List<List<IntPoint>> nfp)
	{
		this.x = x;
		this.y = y;
		this.id = id;
		this.rotation = rotation;
		this.nfp = nfp;
	}

	public Vector()
	{
		nfp = new List<List<IntPoint>>();
	}

	public override string ToString()
	{
		int a_ = 10;
		if (true)
		{
		}
		return Individual.b("食싡\ud9e3웥", a_) + x + Individual.b("샟컡쓣鿥죧ퟩ쳫", a_) + y;
	}
}
