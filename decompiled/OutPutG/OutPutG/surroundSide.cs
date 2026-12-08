namespace OutPutG;

public class surroundSide
{
	public bool bUsedFlat;

	public bool bUsedSharp;

	public bool bOutside;

	public double dbHeight1;

	public double dbHeight2;

	public double dbWidth;

	public double dbWtop;

	public double dbWbottom;

	public int iSpeed;

	public double dbOffsetFlat;

	public double dbOffsetSharp;

	public double dbGlueWidth;

	public bool bUsedBoard;

	public double dbBoardPosX;

	public double dbBoardPosY;

	public double dbBoardHeight;

	public surroundSide()
	{
		bUsedFlat = false;
		bUsedSharp = false;
		bOutside = false;
		dbHeight1 = 0.9;
		dbHeight2 = 3.0;
		dbWidth = 3.0;
		dbWtop = 2.0;
		dbWbottom = 2.0;
		iSpeed = 2400;
		dbOffsetFlat = 0.6;
		dbOffsetSharp = 0.4;
		dbGlueWidth = 1.2;
		bUsedBoard = false;
		dbBoardPosX = 300.0;
		dbBoardPosY = 300.0;
		dbBoardHeight = 5.0;
	}
}
