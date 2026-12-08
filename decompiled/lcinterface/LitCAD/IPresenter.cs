using System;
using System.Windows.Forms;
using LitMath;

namespace LitCAD;

public interface IPresenter
{
	IDocument document { get; }

	ICanvas canvas { get; }

	void OnPaintCanvas(PaintEventArgs e);

	void OnResize(EventArgs e);

	void OnMouseDown(MouseEventArgs e);

	void OnMouseUp(MouseEventArgs e);

	void OnMouseMove(MouseEventArgs e);

	void OnMouseDoubleClick(MouseEventArgs e);

	void OnMouseWheel(MouseEventArgs e);

	void OnKeyDown(KeyEventArgs e);

	void OnKeyUp(KeyEventArgs e);

	void OnCommand(ICommand cmd);

	double ModelToCanvas(double value);

	Vector2 ModelToCanvas(Vector2 pointInModel);

	double CanvasToModel(double value);

	Vector2 CanvasToModel(Vector2 pointInCanvas);
}
