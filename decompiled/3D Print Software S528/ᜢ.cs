using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.CompilerServices;
using LitCAD;
using LitCAD.DatabaseServices;
using LitMath;

internal class ᜢ
{
	private _1757 m_ᜀ = null;

	private ObjectSnapPoint m_ᜁ = null;

	private double ᜂ = 8.0;

	[SpecialName]
	internal ObjectSnapPoint ᜀ()
	{
		return this.m_ᜁ;
	}

	public ᜢ(_1757 A_0)
	{
		this.m_ᜀ = A_0;
	}

	public Vector2 ᜀ(double A_0, double A_1)
	{
		return ᜀ(new Vector2(A_0, A_1));
	}

	internal Vector2 ᜀ(Vector2 A_0)
	{
		Vector2 result = default;
		switch (0)
		{
		default:
			{
				if (true)
				{
				}
				Vector2 vector = this.m_ᜀ.CanvasToModel(A_0);
				IEnumerator<Entity> enumerator = this.m_ᜀ._171B().GetEnumerator();
				try
				{
					int num = 2;
					List<ObjectSnapPoint> snapPoints = default;
					bool flag2 = default;
					ObjectSnapPoint current = default;
					List<ObjectSnapPoint>.Enumerator enumerator2 = default;
					bool flag = default;
					while (true)
					{
						int num3;
						switch (num)
						{
						case 10:
							num = 5;
							continue;
						case 5:
							num3 = ((snapPoints.Count == 0) ? 1 : 0);
							goto IL_0251;
						case 9:
							try
							{
								num = 7;
								while (true)
								{
									switch (num)
									{
									case 2:
										break;
									case 1:
										num = ((!flag2) ? 5 : 0);
										continue;
									case 0:
										this.m_ᜁ = current;
										result = current.position;
										num = 3;
										continue;
									case 3:
										goto end_IL_00b8;
									default:
										num = 4;
										continue;
									case 4:
										if (enumerator2.MoveNext())
										{
											current = enumerator2.Current;
											double length = (current.position - vector).length;
											double num2 = this.m_ᜀ.ModelToCanvas(length);
											flag2 = num2 <= ᜂ;
											num = 1;
										}
										else
										{
											num = 6;
										}
										continue;
									case 6:
										num = 2;
										continue;
									}
									break;
								}
								goto IL_0092;
								end_IL_00b8:;
							}
							finally
							{
								((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
							}
							goto IL_02c4;
						default:
							num = 1;
							continue;
						case 1:
						{
							if (!enumerator.MoveNext())
							{
								num = 7;
								continue;
							}
							Entity current2 = enumerator.Current;
							snapPoints = current2.GetSnapPoints();
							num = 8;
							continue;
						}
						case 4:
							num = 6;
							continue;
						case 3:
							num3 = 1;
							goto IL_0251;
						case 8:
							num = ((snapPoints != null) ? 10 : 3);
							continue;
						case 11:
							if (!flag)
							{
								enumerator2 = snapPoints.GetEnumerator();
								num = 9;
							}
							else
							{
								num = 4;
							}
							continue;
						case 7:
							num = 0;
							continue;
						case 0:
							break;
							IL_0092:
							num = 12;
							continue;
							IL_0251:
							flag = (byte)num3 != 0;
							num = 11;
							continue;
						}
						break;
					}
				}
				finally
				{
					int num = 1;
					while (true)
					{
						switch (num)
						{
						default:
							if (enumerator != null)
							{
								num = 0;
								continue;
							}
							break;
						case 0:
							enumerator.Dispose();
							num = 2;
							continue;
						case 2:
							break;
						}
						break;
					}
				}
				this.m_ᜁ = null;
				result = vector;
				goto IL_02c4;
			}
			IL_02c4:
			return result;
		}
	}

	public void ᜁ()
	{
		this.m_ᜁ = null;
	}

	public void ᜀ(IGraphicsDraw A_0)
	{
		switch (0)
		{
		}
		_171B obj = default;
		Vector2 vector = default;
		ObjectSnapMode objectSnapMode = default;
		while (true)
		{
			bool flag = this.m_ᜁ != null;
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (flag)
					{
						num = 1;
						continue;
					}
					return;
				case 8:
					num = 7;
					continue;
				case 0:
				case 2:
				case 5:
				case 9:
					num = 6;
					continue;
				case 6:
					return;
				case 1:
				{
					obj = A_0 as _171B;
					Pen a_ = ᜰ.ᜀ().ᜀ(Color.White, 2.0);
					obj.ᜄ(a_);
					vector = this.m_ᜀ.ModelToCanvas(this.m_ᜁ.position);
					ObjectSnapMode type = this.m_ᜁ.type;
					objectSnapMode = type;
					num = 3;
					continue;
				}
				case 3:
					switch (objectSnapMode)
					{
					case ObjectSnapMode.Center:
						obj.DrawCircle(vector, ᜂ);
						if (true)
						{
						}
						num = 0;
						continue;
					case ObjectSnapMode.Mid:
					{
						Vector2 vector2 = new Vector2(0.0, (0.0 - ᜂ) * 1.2);
						Vector2 vector3 = vector + vector2;
						vector2 = Vector2.Rotate(vector2, 120.0);
						Vector2 vector4 = vector + vector2;
						vector2 = Vector2.Rotate(vector2, 120.0);
						Vector2 vector5 = vector + vector2;
						obj.DrawLine(vector3, vector4);
						obj.DrawLine(vector4, vector5);
						obj.DrawLine(vector5, vector3);
						num = 9;
						continue;
					}
					default:
						num = 8;
						continue;
					case (ObjectSnapMode)3:
						break;
					case ObjectSnapMode.End:
						obj.DrawRectangle(new Vector2(vector.x - ᜂ, vector.y - ᜂ), ᜂ * 2.0, ᜂ * 2.0);
						num = 2;
						continue;
					}
					goto case 7;
				case 7:
					obj.DrawRectangle(new Vector2(vector.x - ᜂ, vector.y - ᜂ), ᜂ * 2.0, ᜂ * 2.0);
					num = 5;
					continue;
				}
				break;
			}
		}
	}
}
