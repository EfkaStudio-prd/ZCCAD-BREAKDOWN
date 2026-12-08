using System;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Threading;
using LitCAD.Colors;
using LitCAD.DatabaseServices;

namespace LitCAD.ApplicationServices;

public class Document : IDocument
{
	public delegate void CurrentLayerChanged(ObjectId last, ObjectId current);

	public delegate void CurrentColorChanged(LitCAD.Colors.Color last, LitCAD.Colors.Color current);

	private Database ᜀ;

	private string ᜁ;

	private Selections ᜂ;

	private ObjectId ᜃ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private CurrentLayerChanged ᜄ;

	private ᝈ ᜅ;

	private LitCAD.Colors.Color ᜆ;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private CurrentColorChanged ᜇ;

	public Database database => ᜀ;

	public string currentBlockName => ᜁ;

	public Selections selections => ᜂ;

	public ObjectId currentLayerId
	{
		get
		{
			return ᜃ;
		}
		set
		{
			int a_ = 5;
			switch (0)
			{
			}
			bool flag3 = default;
			ObjectId last = default;
			bool flag2 = default;
			while (true)
			{
				bool flag = ᜃ != value;
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 3:
						if (flag)
						{
							num = 7;
							continue;
						}
						return;
					case 7:
					{
						if (true)
						{
						}
						Layer layer = ᜀ.GetObject(value) as Layer;
						flag3 = layer != null;
						num = 8;
						continue;
					}
					case 1:
						ᜄ(last, ᜃ);
						num = 0;
						continue;
					case 8:
						if (!flag3)
						{
							throw new Exception(Selections.b("\u0e66ݨᵪ౬\u036eᡰ\u1772啴᭶ᡸɺ\u187cൾꆀ\uea82\ue184", a_));
						}
						num = 4;
						continue;
					case 2:
						num = 5;
						continue;
					case 5:
						return;
					case 4:
						last = ᜃ;
						ᜃ = value;
						flag2 = ᜄ != null;
						num = 6;
						continue;
					case 6:
						if (flag2)
						{
							num = 1;
							continue;
						}
						goto case 0;
					case 0:
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}

	internal ᝈ commonColors => ᜅ;

	public LitCAD.Colors.Color currentColor
	{
		get
		{
			return ᜆ;
		}
		set
		{
			while (true)
			{
				LitCAD.Colors.Color last = ᜆ;
				ᜆ = value;
				bool flag = ᜇ != null;
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 1:
						if (flag)
						{
							num = 0;
							continue;
						}
						return;
					case 0:
						ᜇ(last, ᜆ);
						num = 2;
						continue;
					case 2:
						if (1 == 0)
						{
						}
						return;
					}
					break;
				}
			}
		}
	}

	public System.Drawing.Color currentColorValue
	{
		get
		{
			switch (0)
			{
			}
			Layer layer = default;
			bool flag = default;
			System.Drawing.Color result = default;
			while (true)
			{
				ColorMethod colorMethod = ᜆ.colorMethod;
				ColorMethod colorMethod2 = colorMethod;
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 2:
						switch (colorMethod2)
						{
						default:
							num = 7;
							continue;
						case ColorMethod.None:
						case ColorMethod.ByColor:
						case ColorMethod.ByBlock:
							break;
						case ColorMethod.ByLayer:
							layer = ᜀ.GetObject(ᜃ) as Layer;
							flag = layer != null;
							num = 3;
							continue;
						}
						goto case 0;
					case 1:
						result = layer.colorValue;
						num = 6;
						continue;
					case 7:
						num = 0;
						continue;
					case 0:
						result = System.Drawing.Color.FromArgb(ᜆ.r, ᜆ.g, ᜆ.b);
						if (true)
						{
						}
						num = 4;
						continue;
					case 3:
						if (!flag)
						{
							result = System.Drawing.Color.FromArgb(ᜆ.r, ᜆ.g, ᜆ.b);
							num = 5;
						}
						else
						{
							num = 1;
						}
						continue;
					case 4:
					case 5:
					case 6:
						return result;
					}
					break;
				}
			}
		}
	}

	public event CurrentLayerChanged currentLayerChanged
	{
		[CompilerGenerated]
		add
		{
			CurrentLayerChanged currentLayerChanged2 = default;
			while (true)
			{
				if (true)
				{
				}
				CurrentLayerChanged currentLayerChanged = ᜄ;
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 0:
					{
						currentLayerChanged2 = currentLayerChanged;
						CurrentLayerChanged value2 = (CurrentLayerChanged)Delegate.Combine(currentLayerChanged2, value);
						currentLayerChanged = Interlocked.CompareExchange(ref ᜄ, value2, currentLayerChanged2);
						num = 2;
						continue;
					}
					case 2:
						if ((object)currentLayerChanged == currentLayerChanged2)
						{
							num = 1;
							continue;
						}
						goto case 0;
					case 1:
						return;
					}
					break;
				}
			}
		}
		[CompilerGenerated]
		remove
		{
			CurrentLayerChanged currentLayerChanged2 = default;
			while (true)
			{
				CurrentLayerChanged currentLayerChanged = ᜄ;
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 0:
					{
						currentLayerChanged2 = currentLayerChanged;
						CurrentLayerChanged value2 = (CurrentLayerChanged)Delegate.Remove(currentLayerChanged2, value);
						currentLayerChanged = Interlocked.CompareExchange(ref ᜄ, value2, currentLayerChanged2);
						num = 1;
						continue;
					}
					case 1:
						if ((object)currentLayerChanged == currentLayerChanged2)
						{
							if (true)
							{
							}
							num = 2;
							continue;
						}
						goto case 0;
					case 2:
						return;
					}
					break;
				}
			}
		}
	}

	public event CurrentColorChanged currentColorChanged
	{
		[CompilerGenerated]
		add
		{
			CurrentColorChanged currentColorChanged2 = default;
			while (true)
			{
				if (true)
				{
				}
				CurrentColorChanged currentColorChanged = ᜇ;
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 1:
					{
						currentColorChanged2 = currentColorChanged;
						CurrentColorChanged value2 = (CurrentColorChanged)Delegate.Combine(currentColorChanged2, value);
						currentColorChanged = Interlocked.CompareExchange(ref ᜇ, value2, currentColorChanged2);
						num = 0;
						continue;
					}
					case 0:
						if ((object)currentColorChanged == currentColorChanged2)
						{
							num = 2;
							continue;
						}
						goto case 1;
					case 2:
						return;
					}
					break;
				}
			}
		}
		[CompilerGenerated]
		remove
		{
			CurrentColorChanged currentColorChanged2 = default;
			while (true)
			{
				if (true)
				{
				}
				CurrentColorChanged currentColorChanged = ᜇ;
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 1:
					{
						currentColorChanged2 = currentColorChanged;
						CurrentColorChanged value2 = (CurrentColorChanged)Delegate.Remove(currentColorChanged2, value);
						currentColorChanged = Interlocked.CompareExchange(ref ᜇ, value2, currentColorChanged2);
						num = 0;
						continue;
					}
					case 0:
						if ((object)currentColorChanged == currentColorChanged2)
						{
							num = 2;
							continue;
						}
						goto case 1;
					case 2:
						return;
					}
					break;
				}
			}
		}
	}

	internal Document()
	{
		int a_ = 19;
		ᜀ = null;
		ᜁ = Selections.b("㡴ᡶᵸṺᅼⱾ\uf180\ue282\ue684\ue286", a_);
		ᜂ = null;
		ᜃ = ObjectId.Null;
		ᜅ = null;
		ᜆ = LitCAD.Colors.Color.ByLayer;
		base._002Ector();
		ᜀ = new Database();
		ᜂ = new Selections();
		ᜅ = new ᝈ();
		ᜃ = ᜀ.layerTable[Selections.b("䕴", a_)].id;
		ᜆ = LitCAD.Colors.Color.ByLayer;
	}
}
