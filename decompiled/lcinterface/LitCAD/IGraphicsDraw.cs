using System.Collections.Generic;
using LitMath;

namespace LitCAD;

public interface IGraphicsDraw
{
	void DrawLine(Vector2 startPoint, Vector2 endPoint);

	void DrawSPLine(List<Vector2> ControlP, List<double> tension, int startp, int dyindex, int isworkover);

	void DrawCombinateSPLine(List<CombinateData> ControlP, List<double> tension, int isworkover);

	void DrawXLine(Vector2 basePoint, Vector2 direction);

	void DrawRay(Vector2 basePoint, Vector2 direction);

	void DrawCircle(Vector2 center, double radius);

	void DrawArc(Vector2 center, double radius, double startAngle, double endAngle);

	void DrawRectangle(Vector2 position, double width, double height);

	Vector2 DrawText(Vector2 position, string text, double height, string font, TextAlignment textAlign);
}
