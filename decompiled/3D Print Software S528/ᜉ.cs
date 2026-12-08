using System.Collections.Generic;
using LitCAD.DatabaseServices;

internal class ᜉ
{
	private Database m_ᜀ;

	internal ᜉ(Database A_0)
	{
		this.m_ᜀ = A_0;
	}

	internal bool ᜀ(ObjectId A_0)
	{
		switch (0)
		{
		}
		IEnumerator<DBTableRecord> enumerator2 = default;
		IEnumerator<Entity> enumerator = default;
		bool flag2 = default;
		bool result = default;
		while (true)
		{
			bool flag = A_0 == this.m_ᜀ.layerTable.layerZeroId;
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (true)
					{
					}
					if (flag)
					{
						num = 1;
						continue;
					}
					enumerator2 = this.m_ᜀ.blockTable.GetEnumerator();
					num = 0;
					continue;
				case 0:
					try
					{
						num = 2;
						while (true)
						{
							switch (num)
							{
							default:
								num = 5;
								continue;
							case 5:
							{
								if (!enumerator2.MoveNext())
								{
									num = 1;
									continue;
								}
								Block block = (Block)enumerator2.Current;
								enumerator = block.GetEnumerator();
								num = 3;
								continue;
							}
							case 3:
								try
								{
									num = 0;
									while (true)
									{
										switch (num)
										{
										case 2:
											break;
										default:
											num = 1;
											continue;
										case 1:
										{
											if (!enumerator.MoveNext())
											{
												num = 6;
												continue;
											}
											Entity current = enumerator.Current;
											flag2 = current.layerId == A_0;
											num = 5;
											continue;
										}
										case 3:
											result = false;
											num = 4;
											continue;
										case 4:
											goto end_IL_00c2;
										case 5:
											num = ((!flag2) ? 7 : 3);
											continue;
										case 6:
											num = 2;
											continue;
										}
										break;
									}
									goto IL_0094;
									end_IL_00c2:;
								}
								finally
								{
									num = 1;
									while (true)
									{
										switch (num)
										{
										default:
											if (enumerator != null)
											{
												num = 2;
												continue;
											}
											break;
										case 2:
											enumerator.Dispose();
											num = 0;
											continue;
										case 0:
											break;
										}
										break;
									}
								}
								goto IL_0274;
							case 1:
								num = 4;
								continue;
							case 4:
								break;
								IL_0094:
								num = 0;
								continue;
							}
							break;
						}
					}
					finally
					{
						num = 2;
						while (true)
						{
							switch (num)
							{
							default:
								if (enumerator2 != null)
								{
									num = 1;
									continue;
								}
								break;
							case 1:
								enumerator2.Dispose();
								num = 0;
								continue;
							case 0:
								break;
							}
							break;
						}
					}
					result = true;
					num = 3;
					continue;
				case 1:
					result = false;
					num = 4;
					continue;
				case 3:
				case 4:
					goto IL_0274;
					IL_0274:
					return result;
				}
				break;
			}
		}
	}
}
