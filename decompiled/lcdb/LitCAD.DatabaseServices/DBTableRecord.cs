using LitCAD.DatabaseServices.Filer;

namespace LitCAD.DatabaseServices;

public abstract class DBTableRecord : DBObject
{
	protected string _name = "";

	internal DBTable _dbtable = null;

	public override string className => "DBTableRecord";

	public string name
	{
		get
		{
			return _name;
		}
		set
		{
			_name = value;
		}
	}

	public override DBTable dbtable => _dbtable;

	public override object Clone()
	{
		DBTableRecord dBTableRecord = base.Clone() as DBTableRecord;
		dBTableRecord._name = _name;
		dBTableRecord._dbtable = null;
		return dBTableRecord;
	}

	protected override void _Erase()
	{
		if (_dbtable != null)
		{
			_dbtable.Remove(this);
		}
	}

	public override void XmlOut(XmlFiler filer)
	{
		base.XmlOut(filer);
		filer.Write("name", _name);
	}

	public override void XmlIn(XmlFiler filer)
	{
		base.XmlIn(filer);
		filer.Read("name", out _name);
	}
}
