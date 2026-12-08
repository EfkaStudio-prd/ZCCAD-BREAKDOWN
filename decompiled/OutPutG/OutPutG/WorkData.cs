using System.Collections.Generic;
using System.Drawing;

namespace OutPutG;

public class WorkData
{
	public calculatePathPara cal = new calculatePathPara();

	public printf3D_Para pri = new printf3D_Para();

	public currentPara cur = new currentPara();

	public currentMachineP cup = new currentMachineP();

	public int NextPage { get; set; }

	public Bitmap pageImageIN { get; set; }

	public Bitmap pageImageNOW { get; set; }

	public List<GroupPoint> pageVectorIN { get; set; }

	public List<GroupPoint> pageVectorNOW { get; set; }
}
