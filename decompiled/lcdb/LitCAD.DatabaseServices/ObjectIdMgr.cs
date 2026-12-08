namespace LitCAD.DatabaseServices;

internal class ObjectIdMgr
{
	private Database _database;

	private uint _currentId = 10000u;

	internal ObjectId NextId => new ObjectId(++_currentId);

	internal ObjectIdMgr(Database db)
	{
		_database = db;
	}

	internal void reset()
	{
		if (_database != null)
		{
			ObjectId currentMaxId = _database.currentMaxId;
			if (currentMaxId.id > 10000)
			{
				_currentId = currentMaxId.id;
			}
		}
	}
}
