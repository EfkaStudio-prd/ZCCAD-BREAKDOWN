namespace LitMath;

public class ViewUtils
{
	public static Matrix4 ViewMatrix(Vector3 pos, Vector3 xAxis, Vector3 yAxis)
	{
		Vector3 normalized = xAxis.normalized;
		Vector3 normalized2 = yAxis.normalized;
		Vector3 normalized3 = Vector3.Cross(normalized, normalized2).normalized;
		Matrix4 matrix = new Matrix4(normalized.x, normalized.y, normalized.z, 0.0, normalized2.x, normalized2.y, normalized2.z, 0.0, normalized3.x, normalized3.y, normalized3.z, 0.0, 0.0, 0.0, 0.0, 1.0);
		Matrix4 matrix2 = new Matrix4(1.0, 0.0, 0.0, 0.0 - pos.x, 0.0, 1.0, 0.0, 0.0 - pos.y, 0.0, 0.0, 1.0, 0.0 - pos.z, 0.0, 0.0, 0.0, 1.0);
		return matrix * matrix2;
	}
}
