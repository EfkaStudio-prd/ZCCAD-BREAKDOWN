using LitMath;

namespace LitCAD;

public interface ICanvas
{
	double width { get; }

	double height { get; }

	void SetPresenter(IPresenter controller);

	void AddChild(object child);

	void RemoveChild(object child);

	void Repaint();

	void Repaint(double x, double y, double width, double height);

	Vector2 GetMousePosition();

	void SetMousePosition(Vector2 postion);
}
