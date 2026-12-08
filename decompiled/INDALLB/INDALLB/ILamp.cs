using System.Drawing;

namespace INDALLB;

public interface ILamp
{
	bool Value { get; set; }

	ushort Address { get; set; }

	Color ONcolor { get; set; }

	Color OFFcolor { get; set; }

	string ONlabel { get; set; }

	string OFFlabel { get; set; }

	void SetValue(bool value);

	void Btlabelreplace();
}
