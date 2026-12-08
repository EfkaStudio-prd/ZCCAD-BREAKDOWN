using System;

namespace DXFLibrary;

internal class UnexpectedElement : Exception
{
	internal UnexpectedElement()
		: base("A fost intalnit un element Dxf nerecunoscut de aplicatie. \n Va rugam contactati serviciul de relatii cu clientii.")
	{
	}
}
