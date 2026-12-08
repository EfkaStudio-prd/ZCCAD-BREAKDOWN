using System.IO;

internal interface _341060337
{
	void Init(Stream _62460656);

	void ReleaseStream();

	void MovePos();

	byte GetIndexByte(int _62460657);

	uint GetMatchLen(int _62460658, uint _62460659, uint _62460660);

	uint GetNumAvailableBytes();
}
