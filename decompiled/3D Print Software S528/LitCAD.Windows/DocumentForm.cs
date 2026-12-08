using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using DXFLib;
using LitCAD.ApplicationServices;
using LitCAD.Colors;
using LitCAD.DatabaseServices;
using LitMath;
using netDxf;
using netDxf.Entities;

namespace LitCAD.Windows;

public class DocumentForm : Form
{
	private ToolStripMgr m_ᜀ = new ToolStripMgr();

	private MachinePara m_ᜁ = new MachinePara();

	private b m_ᜂ = null;

	private Document m_ᜃ = null;

	private _1757 m_ᜄ = null;

	private ToolStripButton m_ᜅ = null;

	private ToolStripButton m_ᜆ = null;

	private ToolStripComboBox m_ᜇ;

	private ToolStripComboBox m_ᜈ;

	private int m_ᜉ = -1;

	private IContainer m_ᜊ = null;

	public ToolStripMgr toolstripMgr => this.m_ᜀ;

	public MachinePara _MachinePara
	{
		get
		{
			return this.m_ᜁ;
		}
		set
		{
			this.m_ᜁ = value;
		}
	}

	internal Document document => this.m_ᜃ;

	internal _1757 presenter => this.m_ᜄ;

	private Database database => this.m_ᜃ.database;

	internal string fileFullPath
	{
		get
		{
			string fileName = default;
			bool flag = default;
			while (true)
			{
				int num = 4;
				while (true)
				{
					int num2;
					switch (num)
					{
					case 4:
						num = ((this.m_ᜃ.database != null) ? 3 : 0);
						continue;
					case 2:
						fileName = this.m_ᜃ.database.fileName;
						num = 1;
						continue;
					case 0:
						num2 = 0;
						goto IL_00a1;
					case 3:
						num = 5;
						continue;
					case 5:
						num2 = ((this.m_ᜃ.database.fileName != null) ? 1 : 0);
						goto IL_00a1;
					case 7:
						if (!flag)
						{
							fileName = Text;
							num = 6;
						}
						else
						{
							num = 2;
						}
						continue;
					case 1:
					case 6:
						{
							return fileName;
						}
						IL_00a1:
						flag = (byte)num2 != 0;
						if (true)
						{
						}
						num = 7;
						continue;
					}
					break;
				}
			}
		}
	}

	public DocumentForm(MachinePara machineP)
	{
		ᜀ();
		_MachinePara = machineP;
		this.m_ᜂ = new b();
		this.m_ᜃ = new Document();
		this.m_ᜄ = new _1757(this.m_ᜂ, this.m_ᜃ);
		this.m_ᜂ.Dock = DockStyle.Fill;
		Controls.Add(this.m_ᜂ);
		ᜌ();
		this.m_ᜄ._171E();
		this.m_ᜃ.database.layerTable.itemAdded += ᜁ;
		this.m_ᜃ.database.layerTable.itemRemoved += ᜀ;
		this.m_ᜃ.currentLayerChanged += ᜀ;
		this.m_ᜃ.currentColorChanged += ᜀ;
	}

	public void SetActMachine(int ntype)
	{
		while (true)
		{
			if (true)
			{
			}
			this.m_ᜄ._1717(this.m_ᜁ);
			bool flag = ntype == 0;
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (flag)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					this.m_ᜄ.ᜡ();
					num = 1;
					continue;
				case 1:
					return;
				}
				break;
			}
		}
	}

	public void SaveDXF(string FileNAME)
	{
		int a_ = 10;
		switch (0)
		{
		}
		LitCAD.DatabaseServices.Polyline polyline2 = default;
		Entity current = default;
		netDxf.Entities.Polyline polyline3 = default;
		int numberOfVertices = default;
		int num5 = default;
		bool flag11 = default;
		int num2 = default;
		List<CombinateData> list = default;
		int num3 = default;
		netDxf.Entities.Polyline polyline = default;
		bool flag16 = default;
		int numberOfVertices3 = default;
		bool flag13 = default;
		bool flag7 = default;
		bool flag14 = default;
		bool flag4 = default;
		bool flag8 = default;
		List<SplineVertex> list2 = default;
		DxfDocument dxfDocument = default;
		IEnumerator<Entity> enumerator = default;
		bool flag10 = default;
		bool flag12 = default;
		bool flag9 = default;
		bool flag5 = default;
		bool flag17 = default;
		bool flag15 = default;
		int num6 = default;
		int numberOfVertices2 = default;
		PolySline polySline = default;
		List<SplineVertex> list3 = default;
		int num4 = default;
		bool flag6 = default;
		bool flag3 = default;
		bool flag2 = default;
		while (true)
		{
			Block block = this.m_ᜃ.database.blockTable[Selections.b("Ⅻŭᑯ\u1771ᡳ╵ࡷ᭹ύ᭽", a_)] as Block;
			bool flag = block != null;
			if (true)
			{
			}
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (flag)
					{
						num = 0;
						continue;
					}
					return;
				case 1:
					try
					{
						num = 23;
						while (true)
						{
							switch (num)
							{
							case 48:
								polyline2 = (LitCAD.DatabaseServices.Polyline)current;
								polyline3 = new netDxf.Entities.Polyline();
								numberOfVertices = polyline2.NumberOfVertices;
								num5 = 0;
								num = 57;
								continue;
							case 30:
							case 44:
								flag11 = num2 < list[num3]._vertices.Count;
								num = 39;
								continue;
							case 39:
							{
								if (!flag11)
								{
									num = 41;
									continue;
								}
								PolylineVertex item4 = new PolylineVertex(list[num3]._vertices[num2].x, list[num3]._vertices[num2].y, 0.0);
								polyline.Vertexes.Add(item4);
								num2++;
								num = 44;
								continue;
							}
							case 13:
							case 21:
								flag16 = num3 < numberOfVertices3;
								num = 4;
								continue;
							case 4:
								if (!flag16)
								{
									num = 16;
									continue;
								}
								flag13 = list[num3].PointTyte == 0;
								num = 11;
								continue;
							case 36:
								if (flag7)
								{
									num = 20;
									continue;
								}
								flag14 = list[num3].PointTyte == 4;
								num = 46;
								continue;
							case 55:
								if (flag4)
								{
									num = 5;
									continue;
								}
								flag8 = current is CombinateType;
								num = 27;
								continue;
							case 54:
							{
								List<double> knot = list[num3].knot;
								Spline entity = new Spline(list2, knot, 3);
								dxfDocument.AddEntity(entity);
								num = 45;
								continue;
							}
							default:
								num = 12;
								continue;
							case 12:
								if (!enumerator.MoveNext())
								{
									num = 10;
									continue;
								}
								current = enumerator.Current;
								flag10 = current is LitCAD.DatabaseServices.Line;
								num = 14;
								continue;
							case 11:
								if (flag13)
								{
									num = 28;
									continue;
								}
								flag12 = list[num3].PointTyte == 1;
								num = 52;
								continue;
							case 14:
								if (flag10)
								{
									num = 19;
									continue;
								}
								flag9 = current is LitCAD.DatabaseServices.Arc;
								num = 32;
								continue;
							case 8:
							case 57:
								flag5 = num5 < numberOfVertices;
								num = 40;
								continue;
							case 40:
							{
								if (!flag5)
								{
									num = 0;
									continue;
								}
								PolylineVertex item2 = new PolylineVertex(polyline2.GetPointAt(num5).x, polyline2.GetPointAt(num5).y, 0.0);
								polyline3.Vertexes.Add(item2);
								num5++;
								num = 8;
								continue;
							}
							case 2:
							case 6:
							case 25:
							case 34:
							case 45:
							case 49:
								num3++;
								num = 21;
								continue;
							case 51:
								if (flag17)
								{
									num = 47;
									continue;
								}
								goto case 2;
							case 35:
							{
								CombinateType combinateType = (CombinateType)current;
								list = new List<CombinateData>();
								list = combinateType.GetPolylineAV();
								numberOfVertices3 = combinateType.NumberOfVertices;
								num3 = 0;
								num = 13;
								continue;
							}
							case 28:
							{
								netDxf.Vector2 startPoint2 = new netDxf.Vector2(list[num3]._vertices[0].x, list[num3]._vertices[0].y);
								netDxf.Vector2 endPoint2 = new netDxf.Vector2(list[num3]._vertices[1].x, list[num3]._vertices[1].y);
								netDxf.Entities.Line entity4 = new netDxf.Entities.Line(startPoint2, endPoint2);
								dxfDocument.AddEntity(entity4);
								num = 6;
								continue;
							}
							case 46:
								if (!flag14)
								{
									flag17 = list[num3].PointTyte == 5;
									num = 51;
								}
								else
								{
									num = 56;
								}
								continue;
							case 17:
							case 43:
								flag15 = num6 < numberOfVertices2;
								num = 37;
								continue;
							case 37:
								if (flag15)
								{
									SplineVertex item3 = new SplineVertex(polySline.GetPointAt(num6).x, polySline.GetPointAt(num6).y, 0.0);
									list3.Add(item3);
									num6++;
									num = 17;
								}
								else
								{
									num = 26;
								}
								continue;
							case 0:
								dxfDocument.AddEntity(polyline3);
								num = 33;
								continue;
							case 26:
							{
								List<double> sPlineKnotVector = polySline.GetSPlineKnotVector();
								Spline entity3 = new Spline(list3, sPlineKnotVector, 3);
								dxfDocument.AddEntity(entity3);
								num = 31;
								continue;
							}
							case 5:
								polySline = (PolySline)current;
								numberOfVertices2 = polySline.NumberOfVertices;
								list3 = new List<SplineVertex>();
								num6 = 0;
								num = 43;
								continue;
							case 27:
								if (flag8)
								{
									num = 35;
									continue;
								}
								goto case 22;
							case 20:
								num = 25;
								continue;
							case 19:
							{
								LitCAD.DatabaseServices.Line line = (LitCAD.DatabaseServices.Line)current;
								netDxf.Vector2 startPoint = new netDxf.Vector2(line.startPoint.x, line.startPoint.y);
								netDxf.Vector2 endPoint = new netDxf.Vector2(line.endPoint.x, line.endPoint.y);
								netDxf.Entities.Line entity2 = new netDxf.Entities.Line(startPoint, endPoint);
								dxfDocument.AddEntity(entity2);
								num = 38;
								continue;
							}
							case 9:
								num = 2;
								continue;
							case 29:
								num = 34;
								continue;
							case 47:
								list2 = new List<SplineVertex>();
								num4 = 0;
								num = 18;
								continue;
							case 52:
								if (flag12)
								{
									num = 29;
									continue;
								}
								flag6 = list[num3].PointTyte == 2;
								num = 42;
								continue;
							case 16:
								num = 22;
								continue;
							case 15:
								num = 53;
								continue;
							case 32:
								if (flag9)
								{
									num = 15;
									continue;
								}
								flag3 = current is LitCAD.DatabaseServices.Polyline;
								num = 7;
								continue;
							case 22:
							case 31:
							case 33:
							case 38:
							case 53:
								num = 50;
								continue;
							case 42:
								if (!flag6)
								{
									flag7 = list[num3].PointTyte == 3;
									num = 36;
								}
								else
								{
									num = 9;
								}
								continue;
							case 7:
								if (!flag3)
								{
									flag4 = current is PolySline;
									num = 55;
								}
								else
								{
									num = 48;
								}
								continue;
							case 1:
							case 18:
								flag2 = num4 < list[num3]._vertices.Count;
								num = 3;
								continue;
							case 3:
								if (flag2)
								{
									SplineVertex item = new SplineVertex(list[num3]._vertices[num4].x, list[num3]._vertices[num4].y, 0.0);
									list2.Add(item);
									num4++;
									num = 1;
								}
								else
								{
									num = 54;
								}
								continue;
							case 56:
								polyline = new netDxf.Entities.Polyline();
								num2 = 0;
								num = 30;
								continue;
							case 41:
								dxfDocument.AddEntity(polyline);
								num = 49;
								continue;
							case 10:
								num = 24;
								continue;
							case 24:
								break;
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
								if (enumerator != null)
								{
									num = 0;
									continue;
								}
								break;
							case 0:
								enumerator.Dispose();
								num = 1;
								continue;
							case 1:
								break;
							}
							break;
						}
					}
					dxfDocument.Save(FileNAME);
					num = 3;
					continue;
				case 0:
					dxfDocument = new DxfDocument();
					enumerator = block.GetEnumerator();
					num = 1;
					continue;
				case 3:
					return;
				}
				break;
			}
		}
	}

	private void ᜀ(string A_0)
	{
		int a_ = 13;
		switch (0)
		{
		}
		DXFDocument dXFDocument = new DXFDocument();
		dXFDocument.Load(A_0);
		List<GroupPoint> list = new List<GroupPoint>();
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		double num7 = 99999.0;
		double num8 = -99999.0;
		double num9 = 0.0;
		double num10 = 99999.0;
		double num11 = -99999.0;
		double num12 = 0.0;
		Block block = this.m_ᜃ.database.blockTable[Selections.b("≮Ṱ\u1772\u1074᭶⩸\u0b7aᱼ᱾\ue480", a_)] as Block;
		List<DXFEntity>.Enumerator enumerator = dXFDocument.Entities.GetEnumerator();
		try
		{
			int num13 = 1;
			bool flag39 = default;
			bool flag29 = default;
			DXFSpline dXFSpline = default;
			LitCAD.DatabaseServices.Polyline polyline = default;
			bool flag25 = default;
			bool flag = default;
			DXFPolyLine dXFPolyLine = default;
			PolySline polySline = default;
			LitCAD.DatabaseServices.Line line = default;
			double? num18 = default;
			bool flag46 = default;
			List<DXFLWPolyLine.Element>.Enumerator enumerator4 = default;
			DXFLWPolyLine.Element current4 = default;
			LitCAD.DatabaseServices.Polyline polyline2 = default;
			bool flag8 = default;
			DXFLine dXFLine = default;
			DXFEntity current2 = default;
			bool flag38 = default;
			bool flag37 = default;
			bool flag32 = default;
			bool flag33 = default;
			bool flag26 = default;
			bool flag15 = default;
			bool flag44 = default;
			bool flag24 = default;
			bool flag12 = default;
			bool flag40 = default;
			bool flag42 = default;
			DXFVertex dXFVertex = default;
			bool flag41 = default;
			List<DXFEntity>.Enumerator enumerator5 = default;
			bool flag13 = default;
			List<double>.Enumerator enumerator3 = default;
			List<double> list3 = default;
			bool flag14 = default;
			bool flag27 = default;
			bool flag34 = default;
			bool flag11 = default;
			bool flag18 = default;
			List<DXFPoint>.Enumerator enumerator2 = default;
			DXFPoint current = default;
			double num19 = default;
			double num20 = default;
			int num16 = default;
			int num26 = default;
			int num17 = default;
			bool flag6 = default;
			int num15 = default;
			bool flag3 = default;
			bool flag5 = default;
			bool flag7 = default;
			bool flag2 = default;
			bool flag4 = default;
			bool flag23 = default;
			bool flag36 = default;
			bool flag10 = default;
			bool flag45 = default;
			bool flag43 = default;
			bool flag22 = default;
			bool flag31 = default;
			bool flag9 = default;
			bool flag19 = default;
			bool flag35 = default;
			bool flag21 = default;
			bool flag30 = default;
			bool flag28 = default;
			bool flag20 = default;
			bool flag17 = default;
			bool flag16 = default;
			while (true)
			{
				switch (num13)
				{
				case 30:
					if (flag39)
					{
						num13 = 107;
						continue;
					}
					flag29 = dXFSpline.LayerName == Selections.b("\u036eၰੲ\u1074ն奸䥺", a_);
					num13 = 111;
					continue;
				case 46:
					polyline.color = LitCAD.Colors.Color.FromRGB(0, byte.MaxValue, 0);
					num13 = 88;
					continue;
				case 42:
					if (flag25)
					{
						num13 = 26;
						continue;
					}
					flag = dXFPolyLine.ColorNumber == 5;
					num13 = 101;
					continue;
				case 117:
					polySline.color = LitCAD.Colors.Color.FromRGB(byte.MaxValue, 102, 0);
					num13 = 68;
					continue;
				case 9:
					polyline.color = LitCAD.Colors.Color.FromRGB(byte.MaxValue, 0, 0);
					num13 = 67;
					continue;
				case 15:
					polyline.color = LitCAD.Colors.Color.FromRGB(0, 0, byte.MaxValue);
					num13 = 72;
					continue;
				case 35:
					line.color = LitCAD.Colors.Color.FromRGB(byte.MaxValue, 0, 0);
					num13 = 95;
					continue;
				case 63:
					try
					{
						num13 = 11;
						while (true)
						{
							int num37;
							switch (num13)
							{
							case 10:
								num13 = ((!num18.HasValue) ? 8 : 5);
								continue;
							case 9:
								num13 = 1;
								continue;
							case 8:
								num37 = 0;
								goto IL_071c;
							case 4:
								if (flag46)
								{
									num13 = 0;
									continue;
								}
								goto case 9;
							default:
								num13 = 3;
								continue;
							case 3:
								if (enumerator4.MoveNext())
								{
									current4 = enumerator4.Current;
									num18 = current4.Vertex.X;
									num13 = 10;
								}
								else
								{
									num13 = 2;
								}
								continue;
							case 5:
								num18 = current4.Vertex.Y;
								num13 = 6;
								continue;
							case 6:
								num37 = (num18.HasValue ? 1 : 0);
								goto IL_071c;
							case 0:
							{
								LitMath.Vector2 point2 = default;
								num18 = current4.Vertex.X;
								point2.x = num18.Value;
								num18 = current4.Vertex.Y;
								point2.y = num18.Value;
								polyline2.AddVertexAt(polyline2.NumberOfVertices, point2);
								num13 = 9;
								continue;
							}
							case 2:
								num13 = 7;
								continue;
							case 7:
								break;
								IL_071c:
								flag46 = (byte)num37 != 0;
								num13 = 4;
								continue;
							}
							break;
						}
					}
					finally
					{
						((IDisposable)enumerator4/*cast due to constrained. prefix*/).Dispose();
					}
					block.AppendEntity(polyline2);
					num13 = 2;
					continue;
				case 38:
					line.color = LitCAD.Colors.Color.FromRGB(0, 0, byte.MaxValue);
					num13 = 36;
					continue;
				case 100:
				{
					flag8 = true;
					num3++;
					dXFLine = (DXFLine)current2;
					line = new LitCAD.DatabaseServices.Line();
					LitCAD.DatabaseServices.Line line2 = line;
					double num36 = dXFLine.Start.X.Value;
					num18 = dXFLine.Start.Y;
					line2.startPoint = new LitMath.Vector2(num36, num18.Value);
					line.endPoint = new LitMath.Vector2(100.0, 100.0);
					flag38 = dXFLine.LayerName == Selections.b("\u036eၰੲ\u1074ն奸䩺", a_);
					num13 = 41;
					continue;
				}
				case 41:
					if (flag38)
					{
						num13 = 70;
						continue;
					}
					flag37 = dXFLine.LayerName == Selections.b("\u036eၰੲ\u1074ն奸䥺", a_);
					num13 = 64;
					continue;
				case 118:
					polySline.color = LitCAD.Colors.Color.FromRGB(0, byte.MaxValue, byte.MaxValue);
					num13 = 93;
					continue;
				case 34:
					if (flag32)
					{
						num13 = 51;
						continue;
					}
					flag33 = dXFLine.ColorNumber == 2;
					num13 = 47;
					continue;
				case 99:
					if (flag26)
					{
						num13 = 78;
						continue;
					}
					goto case 4;
				case 39:
					polyline.color = LitCAD.Colors.Color.FromRGB(byte.MaxValue, byte.MaxValue, 0);
					num13 = 65;
					continue;
				case 83:
				{
					flag8 = true;
					num++;
					DXFLWPolyLine dXFLWPolyLine = (DXFLWPolyLine)current2;
					polyline2 = new LitCAD.DatabaseServices.Polyline();
					enumerator4 = dXFLWPolyLine.Elements.GetEnumerator();
					num13 = 63;
					continue;
				}
				case 16:
					flag15 = current2.GetType() == typeof(DXFCircle);
					num13 = 43;
					continue;
				case 43:
					if (flag15)
					{
						num13 = 57;
						continue;
					}
					goto case 84;
				case 5:
				case 54:
				case 61:
				case 65:
				case 72:
				case 98:
				case 108:
					num13 = 33;
					continue;
				case 40:
					if (flag44)
					{
						num13 = 85;
						continue;
					}
					flag24 = dXFPolyLine.ColorNumber == 3;
					num13 = 73;
					continue;
				case 7:
					if (flag12)
					{
						num13 = 102;
						continue;
					}
					flag40 = dXFSpline.ColorNumber == 30;
					num13 = 48;
					continue;
				case 81:
					try
					{
						num13 = 6;
						while (true)
						{
							int num35;
							switch (num13)
							{
							case 2:
								if (flag42)
								{
									num13 = 8;
									continue;
								}
								goto case 11;
							case 1:
								num18 = dXFVertex.Location.Y;
								num13 = 3;
								continue;
							case 3:
								num35 = (num18.HasValue ? 1 : 0);
								goto IL_0bdb;
							case 5:
								num13 = 11;
								continue;
							case 11:
								num13 = 7;
								continue;
							case 0:
							{
								LitMath.Vector2 point = default;
								num18 = dXFVertex.Location.X;
								point.x = num18.Value;
								num18 = dXFVertex.Location.Y;
								point.y = num18.Value;
								polyline.AddVertexAt(polyline.NumberOfVertices, point);
								num13 = 5;
								continue;
							}
							case 4:
								if (flag41)
								{
									num13 = 0;
									continue;
								}
								goto case 5;
							default:
								num13 = 9;
								continue;
							case 9:
								if (enumerator5.MoveNext())
								{
									dXFVertex = (DXFVertex)enumerator5.Current;
									flag42 = dXFVertex.GetType() == typeof(DXFVertex);
									num13 = 2;
								}
								else
								{
									num13 = 13;
								}
								continue;
							case 8:
								num18 = dXFVertex.Location.X;
								num13 = 12;
								continue;
							case 12:
								num13 = (num18.HasValue ? 1 : 14);
								continue;
							case 14:
								num35 = 0;
								goto IL_0bdb;
							case 13:
								num13 = 10;
								continue;
							case 10:
								break;
								IL_0bdb:
								flag41 = (byte)num35 != 0;
								num13 = 4;
								continue;
							}
							break;
						}
					}
					finally
					{
						((IDisposable)enumerator5/*cast due to constrained. prefix*/).Dispose();
					}
					flag13 = dXFPolyLine.LayerName == Selections.b("\u036eၰੲ\u1074ն奸䩺", a_);
					num13 = 52;
					continue;
				case 85:
					polyline.color = LitCAD.Colors.Color.FromRGB(0, byte.MaxValue, 0);
					num13 = 5;
					continue;
				case 112:
					try
					{
						num13 = 0;
						while (true)
						{
							switch (num13)
							{
							default:
								num13 = 2;
								continue;
							case 2:
							{
								if (!enumerator3.MoveNext())
								{
									num13 = 1;
									continue;
								}
								double current3 = enumerator3.Current;
								polySline.AddKnotVertexAt(current3);
								list3.Add(current3);
								num13 = 4;
								continue;
							}
							case 1:
								num13 = 3;
								continue;
							case 3:
								break;
							}
							break;
						}
					}
					finally
					{
						((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
					}
					flag39 = dXFSpline.LayerName == Selections.b("\u036eၰੲ\u1074ն奸䩺", a_);
					num13 = 30;
					continue;
				case 11:
					if (flag14)
					{
						num13 = 9;
						continue;
					}
					flag27 = dXFPolyLine.LayerName == Selections.b("\u036eၰੲ\u1074ն奸䡺", a_);
					num13 = 71;
					continue;
				case 20:
				case 37:
				case 68:
				case 80:
				case 86:
				case 87:
				case 93:
				case 94:
				case 106:
					num13 = 4;
					continue;
				case 27:
					if (flag34)
					{
						num13 = 118;
						continue;
					}
					flag11 = dXFSpline.ColorNumber == 5;
					num13 = 19;
					continue;
				case 111:
					if (!flag29)
					{
						flag26 = dXFSpline.LayerName == Selections.b("\u036eၰੲ\u1074ն奸䡺", a_);
						num13 = 99;
					}
					else
					{
						num13 = 97;
					}
					continue;
				case 78:
					polySline.color = LitCAD.Colors.Color.FromRGB(0, byte.MaxValue, 0);
					num13 = 44;
					continue;
				case 73:
					if (!flag24)
					{
						flag25 = dXFPolyLine.ColorNumber == 4;
						num13 = 42;
					}
					else
					{
						num13 = 0;
					}
					continue;
				case 51:
					line.color = LitCAD.Colors.Color.FromRGB(byte.MaxValue, byte.MaxValue, 0);
					num13 = 3;
					continue;
				case 92:
					flag18 = current2.GetType() == typeof(DXFSpline);
					num13 = 60;
					continue;
				case 60:
					if (flag18)
					{
						num13 = 62;
						continue;
					}
					goto case 16;
				case 58:
					polyline.color = LitCAD.Colors.Color.FromRGB(0, 0, 0);
					num13 = 61;
					continue;
				case 19:
					if (!flag11)
					{
						flag12 = dXFSpline.ColorNumber == 6;
						num13 = 7;
					}
					else
					{
						num13 = 66;
					}
					continue;
				case 13:
					try
					{
						num13 = 17;
						while (true)
						{
							int num14;
							switch (num13)
							{
							default:
								num13 = 1;
								continue;
							case 1:
								if (!enumerator2.MoveNext())
								{
									num13 = 21;
									continue;
								}
								current = enumerator2.Current;
								num19 = 0.0;
								num20 = 0.0;
								num13 = 11;
								continue;
							case 14:
								num14 = 0;
								goto IL_1140;
							case 29:
								num18 = dXFSpline.ControlPoints[num16 - 1].X;
								num19 = num18.Value;
								num18 = dXFSpline.ControlPoints[num16 - 1].Y;
								num20 = num18.Value;
								num13 = 30;
								continue;
							case 19:
								num26 = 1;
								num16 = num17;
								num13 = 15;
								continue;
							case 24:
								num18 = dXFSpline.ControlPoints[num16 - 1].X;
								num19 = num18.Value;
								num18 = dXFSpline.ControlPoints[num16 - 1].Y;
								num20 = num18.Value;
								num13 = 13;
								continue;
							case 8:
								if (!flag6)
								{
									num18 = current.X;
									num19 = num18.Value;
									num18 = current.Y;
									num20 = num18.Value;
									num13 = 25;
								}
								else
								{
									num13 = 20;
								}
								continue;
							case 20:
							{
								double num21 = 0.0;
								double num22 = 0.0;
								num18 = current.X;
								double num23 = num18.Value;
								num18 = dXFSpline.ControlPoints[num15 + 1].X;
								double num24 = Math.Pow(num23 - num18.Value, 2.0);
								num18 = current.Y;
								double num25 = num18.Value;
								num18 = dXFSpline.ControlPoints[num15 + 1].Y;
								double d = num24 + Math.Pow(num25 - num18.Value, 2.0);
								flag3 = Math.Sqrt(d) < 0.05;
								num13 = 2;
								continue;
							}
							case 2:
								if (!flag3)
								{
									num18 = current.X;
									num19 = num18.Value;
									num18 = current.Y;
									num20 = num18.Value;
									num13 = 4;
								}
								else
								{
									num13 = 31;
								}
								continue;
							case 13:
							case 26:
								num13 = 18;
								continue;
							case 31:
								num26 = 0;
								num16 = 0;
								num17 = num15 + 2;
								num13 = 23;
								continue;
							case 16:
								if (flag5)
								{
									num13 = 24;
									continue;
								}
								num18 = current.X;
								num19 = num18.Value;
								num18 = current.Y;
								num20 = num18.Value;
								num13 = 26;
								continue;
							case 10:
							case 25:
								polySline.AddVertexAt(polySline.NumberOfVertices, new LitMath.Vector2(num19, num20));
								num15++;
								num13 = 12;
								continue;
							case 11:
								num13 = ((num15 >= 2) ? 28 : 14);
								continue;
							case 9:
							case 23:
								flag7 = num17 < dXFSpline.ControlPoints.Count;
								num13 = 27;
								continue;
							case 27:
							{
								if (!flag7)
								{
									num13 = 7;
									continue;
								}
								num18 = current.X;
								double num27 = num18.Value;
								num18 = dXFSpline.ControlPoints[num17].X;
								double num28 = Math.Pow(num27 - num18.Value, 2.0);
								num18 = current.Y;
								double num29 = num18.Value;
								num18 = dXFSpline.ControlPoints[num17].Y;
								double num22 = num28 + Math.Pow(num29 - num18.Value, 2.0);
								flag2 = Math.Sqrt(num22) > 0.05;
								num13 = 0;
								continue;
							}
							case 18:
							case 30:
								num13 = 3;
								continue;
							case 7:
							case 15:
								flag4 = num26 == 1;
								num13 = 5;
								continue;
							case 5:
								if (!flag4)
								{
									flag5 = num16 == dXFSpline.ControlPoints.Count - 1;
									num13 = 16;
								}
								else
								{
									num13 = 29;
								}
								continue;
							case 3:
							case 4:
								num13 = 10;
								continue;
							case 0:
								if (!flag2)
								{
									num16 = num17;
									num17++;
									num13 = 9;
								}
								else
								{
									num13 = 19;
								}
								continue;
							case 28:
								num13 = 6;
								continue;
							case 6:
								num14 = ((num15 < dXFSpline.ControlPoints.Count - 2) ? 1 : 0);
								goto IL_1140;
							case 21:
								num13 = 22;
								continue;
							case 22:
								break;
								IL_1140:
								flag6 = (byte)num14 != 0;
								num13 = 8;
								continue;
							}
							break;
						}
					}
					finally
					{
						((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
					}
					enumerator3 = dXFSpline.KnotValues.GetEnumerator();
					num13 = 112;
					continue;
				case 14:
					if (flag23)
					{
						num13 = 89;
						continue;
					}
					flag36 = dXFLine.ColorNumber == 5;
					num13 = 109;
					continue;
				case 31:
					line.color = LitCAD.Colors.Color.FromRGB(0, byte.MaxValue, 0);
					num13 = 91;
					continue;
				case 89:
					line.color = LitCAD.Colors.Color.FromRGB(0, byte.MaxValue, byte.MaxValue);
					num13 = 75;
					continue;
				case 17:
				case 95:
				case 115:
					block.AppendEntity(line);
					num13 = 92;
					continue;
				case 84:
					flag10 = current2.GetType() == typeof(DXFArc);
					num13 = 113;
					continue;
				case 113:
					if (flag10)
					{
						num13 = 25;
						continue;
					}
					goto case 59;
				case 53:
					line.color = LitCAD.Colors.Color.FromRGB(0, byte.MaxValue, 0);
					num13 = 12;
					continue;
				case 102:
					polySline.color = LitCAD.Colors.Color.FromRGB(byte.MaxValue, 0, byte.MaxValue);
					num13 = 87;
					continue;
				case 26:
					polyline.color = LitCAD.Colors.Color.FromRGB(0, byte.MaxValue, byte.MaxValue);
					num13 = 54;
					continue;
				case 21:
					flag8 = true;
					num2++;
					dXFPolyLine = (DXFPolyLine)current2;
					polyline = new LitCAD.DatabaseServices.Polyline();
					enumerator5 = dXFPolyLine.Children.GetEnumerator();
					num13 = 81;
					continue;
				case 74:
					flag45 = dXFPolyLine.ColorNumber == 0;
					num13 = 82;
					continue;
				case 82:
					if (flag45)
					{
						num13 = 58;
						continue;
					}
					flag43 = dXFPolyLine.ColorNumber == 1;
					num13 = 28;
					continue;
				case 28:
					if (!flag43)
					{
						flag44 = dXFPolyLine.ColorNumber == 2;
						num13 = 40;
					}
					else
					{
						num13 = 39;
					}
					continue;
				case 47:
					if (flag33)
					{
						num13 = 31;
						continue;
					}
					flag22 = dXFLine.ColorNumber == 3;
					num13 = 24;
					continue;
				case 110:
					if (!flag31)
					{
						flag34 = dXFSpline.ColorNumber == 4;
						num13 = 27;
					}
					else
					{
						num13 = 18;
					}
					continue;
				case 77:
					polySline.color = LitCAD.Colors.Color.FromRGB(0, byte.MaxValue, 0);
					num13 = 37;
					continue;
				case 29:
					polySline.color = LitCAD.Colors.Color.FromRGB(byte.MaxValue, byte.MaxValue, 0);
					num13 = 86;
					continue;
				case 6:
					line.color = LitCAD.Colors.Color.FromRGB(0, 0, 0);
					num13 = 56;
					continue;
				case 49:
					line.color = LitCAD.Colors.Color.FromRGB(0, byte.MaxValue, 0);
					num13 = 115;
					continue;
				case 48:
					if (flag40)
					{
						num13 = 117;
						continue;
					}
					polySline.color = LitCAD.Colors.Color.FromRGB(0, 0, 0);
					num13 = 106;
					continue;
				case 114:
					if (flag9)
					{
						num13 = 83;
						continue;
					}
					goto case 2;
				case 8:
					polySline.color = LitCAD.Colors.Color.FromRGB(0, 0, 0);
					num13 = 94;
					continue;
				case 64:
					if (flag37)
					{
						num13 = 35;
						continue;
					}
					flag19 = dXFLine.LayerName == Selections.b("\u036eၰੲ\u1074ն奸䡺", a_);
					num13 = 116;
					continue;
				case 109:
					if (!flag36)
					{
						line.color = LitCAD.Colors.Color.FromRGB(0, 0, 0);
						num13 = 22;
					}
					else
					{
						num13 = 38;
					}
					continue;
				case 70:
					flag35 = dXFLine.ColorNumber == 0;
					num13 = 50;
					continue;
				case 50:
					if (!flag35)
					{
						flag32 = dXFLine.ColorNumber == 1;
						num13 = 34;
					}
					else
					{
						num13 = 6;
					}
					continue;
				case 62:
				{
					flag8 = true;
					num5++;
					dXFSpline = (DXFSpline)current2;
					List<GroupPoint> list2 = new List<GroupPoint>();
					list3 = new List<double>();
					polySline = new PolySline();
					string startupPath = Application.StartupPath;
					num15 = 0;
					enumerator2 = dXFSpline.ControlPoints.GetEnumerator();
					num13 = 13;
					continue;
				}
				case 0:
					polyline.color = LitCAD.Colors.Color.FromRGB(0, byte.MaxValue, 0);
					num13 = 108;
					continue;
				case 57:
				{
					flag8 = true;
					num4++;
					DXFCircle dXFCircle = (DXFCircle)current2;
					double num31 = dXFCircle.Center.X.Value;
					double num32 = dXFCircle.Center.Y.Value;
					float num33 = (float)dXFCircle.Radius;
					LitCAD.DatabaseServices.Circle circle = new LitCAD.DatabaseServices.Circle();
					double num34 = dXFCircle.Center.X.Value;
					num18 = dXFCircle.Center.Y;
					circle.center = new LitMath.Vector2(num34, num18.Value);
					circle.radius = (float)dXFCircle.Radius;
					block.AppendEntity(circle);
					num13 = 84;
					continue;
				}
				case 18:
					polySline.color = LitCAD.Colors.Color.FromRGB(0, byte.MaxValue, 0);
					num13 = 80;
					continue;
				case 55:
					if (!flag21)
					{
						flag31 = dXFSpline.ColorNumber == 3;
						num13 = 110;
					}
					else
					{
						num13 = 77;
					}
					continue;
				case 10:
					flag30 = current2.GetType() == typeof(DXFLine);
					num13 = 96;
					continue;
				case 96:
					if (flag30)
					{
						num13 = 100;
						continue;
					}
					goto case 92;
				case 25:
				{
					flag8 = true;
					num6++;
					DXFArc dXFArc = (DXFArc)current2;
					LitCAD.DatabaseServices.Arc arc = new LitCAD.DatabaseServices.Arc();
					double num30 = dXFArc.Center.X.Value;
					num18 = dXFArc.Center.Y;
					arc.center = new LitMath.Vector2(num30, num18.Value);
					arc.radius = dXFArc.Radius;
					arc.startAngle = dXFArc.StartAngle;
					arc.endAngle = dXFArc.EndAngle;
					block.AppendEntity(arc);
					num13 = 59;
					continue;
				}
				case 107:
					flag28 = dXFSpline.ColorNumber == 0;
					num13 = 32;
					continue;
				case 32:
					if (flag28)
					{
						num13 = 8;
						continue;
					}
					flag20 = dXFSpline.ColorNumber == 1;
					num13 = 76;
					continue;
				case 4:
				case 44:
				case 69:
					block.AppendEntity(polySline);
					num13 = 16;
					continue;
				case 71:
					if (flag27)
					{
						num13 = 46;
						continue;
					}
					goto case 33;
				case 24:
					if (!flag22)
					{
						flag23 = dXFLine.ColorNumber == 4;
						num13 = 14;
					}
					else
					{
						num13 = 53;
					}
					continue;
				case 97:
					polySline.color = LitCAD.Colors.Color.FromRGB(byte.MaxValue, 0, 0);
					num13 = 69;
					continue;
				case 76:
					if (!flag20)
					{
						flag21 = dXFSpline.ColorNumber == 2;
						num13 = 55;
					}
					else
					{
						num13 = 29;
					}
					continue;
				case 45:
					num13 = 103;
					continue;
				case 66:
					polySline.color = LitCAD.Colors.Color.FromRGB(0, 0, byte.MaxValue);
					num13 = 20;
					continue;
				case 3:
				case 12:
				case 22:
				case 36:
				case 56:
				case 75:
				case 91:
					num13 = 17;
					continue;
				case 116:
					if (flag19)
					{
						num13 = 49;
						continue;
					}
					goto case 17;
				case 59:
					flag17 = !flag8;
					num13 = 90;
					continue;
				case 90:
					if (flag17)
					{
						num13 = 45;
						continue;
					}
					goto case 103;
				case 103:
					num13 = 104;
					continue;
				case 2:
					flag16 = current2.GetType() == typeof(DXFPolyLine);
					num13 = 79;
					continue;
				case 79:
					if (flag16)
					{
						num13 = 21;
						continue;
					}
					goto case 10;
				case 52:
					if (!flag13)
					{
						flag14 = dXFPolyLine.LayerName == Selections.b("\u036eၰੲ\u1074ն奸䥺", a_);
						num13 = 11;
					}
					else
					{
						num13 = 74;
					}
					continue;
				case 33:
				case 67:
				case 88:
					block.AppendEntity(polyline);
					num13 = 10;
					continue;
				default:
					num13 = 119;
					continue;
				case 119:
					if (enumerator.MoveNext())
					{
						current2 = enumerator.Current;
						flag8 = false;
						flag9 = current2.GetType() == typeof(DXFLWPolyLine);
						num13 = 114;
					}
					else
					{
						num13 = 23;
					}
					continue;
				case 101:
					if (!flag)
					{
						polyline.color = LitCAD.Colors.Color.FromRGB(0, 0, 0);
						num13 = 98;
					}
					else
					{
						num13 = 15;
					}
					continue;
				case 23:
					num13 = 105;
					continue;
				case 105:
					break;
				}
				break;
			}
		}
		finally
		{
			if (true)
			{
			}
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		using (List<GroupPoint>.Enumerator enumerator6 = list.GetEnumerator())
		{
			int num13 = 2;
			List<cncPoint>.Enumerator enumerator7 = default;
			cncPoint current5 = default;
			bool flag50 = default;
			bool flag49 = default;
			bool flag48 = default;
			bool flag47 = default;
			while (true)
			{
				switch (num13)
				{
				default:
					num13 = 0;
					continue;
				case 0:
				{
					if (!enumerator6.MoveNext())
					{
						num13 = 3;
						continue;
					}
					GroupPoint current6 = enumerator6.Current;
					enumerator7 = current6.Points.GetEnumerator();
					num13 = 4;
					continue;
				}
				case 4:
					try
					{
						num13 = 11;
						while (true)
						{
							switch (num13)
							{
							default:
								num13 = 16;
								continue;
							case 16:
								if (!enumerator7.MoveNext())
								{
									num13 = 3;
									continue;
								}
								current5 = enumerator7.Current;
								flag50 = current5.X < num7;
								num13 = 8;
								continue;
							case 5:
								flag49 = current5.X > num8;
								num13 = 0;
								continue;
							case 0:
								if (flag49)
								{
									num13 = 14;
									continue;
								}
								goto case 12;
							case 8:
								if (flag50)
								{
									num13 = 15;
									continue;
								}
								goto case 7;
							case 7:
								flag48 = current5.Y < num10;
								num13 = 6;
								continue;
							case 6:
								if (flag48)
								{
									num13 = 9;
									continue;
								}
								goto case 5;
							case 15:
								num7 = current5.X;
								num13 = 7;
								continue;
							case 14:
								num8 = current5.X;
								num13 = 12;
								continue;
							case 2:
								num13 = 4;
								continue;
							case 13:
								num11 = current5.Y;
								num13 = 2;
								continue;
							case 9:
								num10 = current5.Y;
								num13 = 5;
								continue;
							case 12:
								flag47 = current5.Y > num11;
								num13 = 1;
								continue;
							case 1:
								if (flag47)
								{
									num13 = 13;
									continue;
								}
								goto case 2;
							case 3:
								num13 = 10;
								continue;
							case 10:
								break;
							}
							break;
						}
					}
					finally
					{
						((IDisposable)enumerator7/*cast due to constrained. prefix*/).Dispose();
					}
					num13 = 5;
					continue;
				case 3:
					num13 = 1;
					continue;
				case 1:
					break;
				}
				break;
			}
		}
		num9 = num8 - num7;
		num12 = num11 - num10;
	}

	private double ᜀ(decimal A_0, decimal A_1)
	{
		double num = Math.Asin((double)A_1 / 2.0 / (double)A_0) * 180.0 / Math.PI;
		double result = num;
		if (true)
		{
		}
		return result;
	}

	internal void ᜁ(string A_0)
	{
		int a_ = 17;
		bool flag2 = default;
		while (true)
		{
			string extension = Path.GetExtension(A_0);
			bool flag = extension == Selections.b("嵲ᅴ\u0f76ὸ", a_);
			int num = 6;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 6:
					if (flag)
					{
						num = 7;
						continue;
					}
					this.m_ᜃ.database.Open(A_0);
					num = 5;
					continue;
				case 5:
					if (true)
					{
					}
					num = ((this.m_ᜃ.database == null) ? 9 : 0);
					continue;
				case 0:
					num = 4;
					continue;
				case 4:
					num2 = ((this.m_ᜃ.database.fileName != null) ? 1 : 0);
					goto IL_014d;
				case 8:
					num = 2;
					continue;
				case 2:
					return;
				case 10:
					Text = this.m_ᜃ.database.fileName;
					num = 8;
					continue;
				case 9:
					num2 = 0;
					goto IL_014d;
				case 7:
					presenter._1717(this.m_ᜁ);
					ᜀ(A_0);
					presenter._171A(1);
					num = 3;
					continue;
				case 3:
					return;
				case 1:
					{
						if (flag2)
						{
							num = 10;
							continue;
						}
						goto case 8;
					}
					IL_014d:
					flag2 = (byte)num2 != 0;
					num = 1;
					continue;
				}
				break;
			}
		}
	}

	internal void ᜎ()
	{
		int a_ = 11;
		switch (0)
		{
		}
		bool flag2 = default;
		bool flag3 = default;
		bool flag4 = default;
		bool flag = default;
		while (true)
		{
			Block block = this.m_ᜃ.database.blockTable[Selections.b("\u206cnᕰᙲᥴ⑶ॸ\u1a7aṼ\u1a7e", a_)] as Block;
			LitCAD.DatabaseServices.Line line = new LitCAD.DatabaseServices.Line();
			line.startPoint = new LitMath.Vector2(0.0, 0.0);
			line.endPoint = new LitMath.Vector2(100.0, 100.0);
			line.color = LitCAD.Colors.Color.FromColor(System.Drawing.Color.Green);
			block.AppendEntity(line);
			CombinateType combinateType = new CombinateType();
			int num = 0;
			int num2 = 5;
			while (true)
			{
				switch (num2)
				{
				case 10:
				{
					CombinateData combinateData = new CombinateData();
					combinateData.PointTyte = 5;
					LitMath.Vector2 item = new LitMath.Vector2(0.0, 0.0);
					combinateData._vertices.Add(item);
					LitMath.Vector2 item2 = new LitMath.Vector2(30.0, 15.0);
					combinateData._vertices.Add(item2);
					LitMath.Vector2 item3 = new LitMath.Vector2(40.0, 60.0);
					combinateData._vertices.Add(item3);
					LitMath.Vector2 item4 = new LitMath.Vector2(50.0, 20.0);
					combinateData._vertices.Add(item4);
					LitMath.Vector2 item5 = new LitMath.Vector2(60.0, 60.0);
					combinateData._vertices.Add(item5);
					LitMath.Vector2 item6 = new LitMath.Vector2(55.0, 30.0);
					combinateData._vertices.Add(item6);
					LitMath.Vector2 item7 = new LitMath.Vector2(30.0);
					combinateData._vertices.Add(item7);
					LitMath.Vector2 item8 = new LitMath.Vector2(15.0, 30.0);
					combinateData._vertices.Add(item8);
					combinateType.AddVertexAt(num, combinateData);
					num2 = 8;
					continue;
				}
				case 1:
					if (flag2)
					{
						num2 = 10;
						continue;
					}
					goto case 0;
				case 7:
				{
					CombinateData combinateData3 = new CombinateData();
					combinateData3.PointTyte = 0;
					LitMath.Vector2 item11 = new LitMath.Vector2(0.0, 0.0);
					LitMath.Vector2 item12 = new LitMath.Vector2(50.0, 100.0);
					combinateData3._vertices.Add(item11);
					combinateData3._vertices.Add(item12);
					combinateType.AddVertexAt(num, combinateData3);
					num2 = 0;
					continue;
				}
				case 2:
				case 5:
					flag3 = num < 3;
					num2 = 4;
					continue;
				case 4:
					if (!flag3)
					{
						num2 = 6;
						continue;
					}
					flag4 = num == 0;
					num2 = 11;
					continue;
				case 11:
					if (flag4)
					{
						num2 = 7;
						continue;
					}
					flag = num == 1;
					num2 = 12;
					continue;
				case 0:
				case 3:
				case 8:
					num++;
					num2 = 2;
					continue;
				case 9:
				{
					CombinateData combinateData2 = new CombinateData();
					combinateData2.PointTyte = 0;
					LitMath.Vector2 item9 = new LitMath.Vector2(20.0, 10.0);
					LitMath.Vector2 item10 = new LitMath.Vector2(60.0, 200.0);
					combinateData2._vertices.Add(item9);
					combinateData2._vertices.Add(item10);
					combinateType.AddVertexAt(num, combinateData2);
					num2 = 3;
					continue;
				}
				case 12:
					if (!flag)
					{
						flag2 = num == 2;
						if (true)
						{
						}
						num2 = 1;
					}
					else
					{
						num2 = 9;
					}
					continue;
				case 6:
					combinateType.color = LitCAD.Colors.Color.FromColor(System.Drawing.Color.Green);
					block.AppendEntity(combinateType);
					return;
				}
				break;
			}
		}
	}

	internal void ᜐ()
	{
		bool flag = default;
		while (true)
		{
			this.m_ᜃ.database.Save();
			int num = 6;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 6:
					num = ((this.m_ᜃ.database == null) ? 1 : 5);
					continue;
				case 5:
					num = 2;
					continue;
				case 2:
					num2 = ((this.m_ᜃ.database.fileName != null) ? 1 : 0);
					goto IL_0098;
				case 0:
					Text = this.m_ᜃ.database.fileName;
					num = 4;
					continue;
				case 4:
					return;
				case 3:
					if (flag)
					{
						num = 0;
						continue;
					}
					return;
				case 1:
					{
						num2 = 0;
						goto IL_0098;
					}
					IL_0098:
					flag = (byte)num2 != 0;
					if (true)
					{
					}
					num = 3;
					continue;
				}
				break;
			}
		}
	}

	internal void ᜀ(string A_0, bool A_1 = false)
	{
		bool flag = default;
		while (true)
		{
			this.m_ᜃ.database.SaveAs(A_0, A_1);
			int num = 4;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 4:
					if (true)
					{
					}
					num = ((this.m_ᜃ.database == null) ? 1 : 5);
					continue;
				case 5:
					num = 3;
					continue;
				case 3:
					num2 = ((this.m_ᜃ.database.fileName != null) ? 1 : 0);
					goto IL_00a2;
				case 0:
					Text = this.m_ᜃ.database.fileName;
					num = 2;
					continue;
				case 2:
					return;
				case 6:
					if (flag)
					{
						num = 0;
						continue;
					}
					return;
				case 1:
					{
						num2 = 0;
						goto IL_00a2;
					}
					IL_00a2:
					flag = (byte)num2 != 0;
					num = 6;
					continue;
				}
				break;
			}
		}
	}

	private void ᜌ()
	{
		if (true)
		{
		}
		MenuStrip menuStrip = ᜋ();
		menuStrip.Visible = false;
		MainMenuStrip = menuStrip;
		Controls.Add(menuStrip);
		ᜆ();
	}

	private MenuStrip ᜋ()
	{
		int a_ = 8;
		if (true)
		{
		}
		MenuStrip menuStrip = this.m_ᜀ.GetMenuStrip(Selections.b("❩൫ݭṯ", a_));
		ToolStripMenuItem value = ᜊ();
		menuStrip.Items.Add(value);
		ToolStripMenuItem value2 = ᜉ();
		menuStrip.Items.Add(value2);
		ToolStripMenuItem value3 = ᜈ();
		menuStrip.Items.Add(value3);
		ToolStripMenuItem value4 = ᜇ();
		menuStrip.Items.Add(value4);
		return menuStrip;
	}

	private ToolStripMenuItem ᜊ()
	{
		int a_ = 8;
		if (true)
		{
		}
		ToolStripMenuItem toolStripMenuItem = new ToolStripMenuItem();
		toolStripMenuItem.Text = Selections.b("簖\ufde4", a_);
		ToolStripMenuItem toolStripMenuItem2 = this.m_ᜀ.NewMenuItem(Selections.b("ཀྵ\u086bݭѯ\u2d71ųᡵᱷᕹ", a_), Selections.b("츍泾", a_), Resource1.edit_undo.ToBitmap(), _1716);
		toolStripMenuItem2.ShortcutKeys = Keys.Z | Keys.Control;
		toolStripMenuItem.DropDownItems.Add(toolStripMenuItem2);
		ToolStripMenuItem toolStripMenuItem3 = this.m_ᜀ.NewMenuItem(Selections.b("ཀྵ\u086bݭѯ\u2d71ٳ፵ᱷᕹ", a_), Selections.b("ꟸ㘻", a_), Resource1.edit_redo.ToBitmap(), _1715);
		toolStripMenuItem3.ShortcutKeys = Keys.Y | Keys.Control;
		toolStripMenuItem.DropDownItems.Add(toolStripMenuItem3);
		return toolStripMenuItem;
	}

	private ToolStripMenuItem ᜉ()
	{
		int a_ = 1;
		if (true)
		{
		}
		ToolStripMenuItem toolStripMenuItem = new ToolStripMenuItem();
		toolStripMenuItem.Text = Selections.b("弊樻", a_);
		ToolStripMenuItem value = this.m_ᜀ.NewMenuItem(Selections.b("բ\u0a64ᕦѨ੪ᥬのᵰቲ\u0c74ቶ\u0b78", a_), Selections.b("鴴✸", a_), Resource1.format_layer, ᜀ);
		toolStripMenuItem.DropDownItems.Add(value);
		return toolStripMenuItem;
	}

	private ToolStripMenuItem ᜈ()
	{
		int a_ = 3;
		switch (0)
		{
		}
		bool flag8 = default;
		bool flag6 = default;
		bool flag5 = default;
		bool flag3 = default;
		ToolStripMenuItem result = default;
		bool flag7 = default;
		bool flag4 = default;
		bool flag2 = default;
		while (true)
		{
			ToolStripMenuItem toolStripMenuItem = new ToolStripMenuItem();
			toolStripMenuItem.Text = Selections.b("봚餰", a_);
			ToolStripMenuItem value = this.m_ᜀ.NewMenuItem(Selections.b("Ťᕦࡨᱪ㉬\u036eᡰᵲ\u1074Ѷ", a_), Selections.b("鄒\ud818", a_), Resource1.draw_line.ToBitmap(), ᜈ);
			toolStripMenuItem.DropDownItems.Add(value);
			ToolStripMenuItem value2 = this.m_ᜀ.NewMenuItem(Selections.b("Ťᕦࡨᱪ㉬ᵮၰੲ", a_), Selections.b("愸\ud818", a_), Resource1.draw_ray.ToBitmap(), ᜆ);
			toolStripMenuItem.DropDownItems.Add(value2);
			ToolStripMenuItem value3 = this.m_ᜀ.NewMenuItem(Selections.b("Ťᕦࡨᱪ㉬ᝮᵰ\u1a72᭴ቶ", a_), Selections.b("\ue103䟶혖", a_), Resource1.draw_xline.ToBitmap(), ᜇ);
			toolStripMenuItem.DropDownItems.Add(value3);
			ToolStripMenuItem value4 = this.m_ᜀ.NewMenuItem(Selections.b("Ťᕦࡨᱪ㉬ὮṰὲ\u0c74᭶ၸᕺ\u187c", a_), Selections.b("缽툍혖", a_), Resource1.draw_polyline.ToBitmap(), ᜅ);
			toolStripMenuItem.DropDownItems.Add(value4);
			ToolStripMenuItem value5 = this.m_ᜀ.NewMenuItem(Selections.b("Ťᕦࡨᱪ㉬ὮṰὲ\u0c74ၶᙸᕺ", a_), Selections.b("؏紿탧व", a_), Resource1.draw_polygon.ToBitmap(), ᜄ);
			toolStripMenuItem.DropDownItems.Add(value5);
			ToolStripMenuItem value6 = this.m_ᜀ.NewMenuItem(Selections.b("Ťᕦࡨᱪ㉬ᵮᑰ\u1072Ŵᙶ\u1778ᱺᅼ\u1a7e", a_), Selections.b("谓Թ", a_), Resource1.draw_rectangle.ToBitmap(), ᜃ);
			toolStripMenuItem.DropDownItems.Add(value6);
			ToolStripMenuItem value7 = this.m_ᜀ.NewMenuItem(Selections.b("Ťᕦࡨᱪ㉬౮ᡰŲᙴ᭶ᱸ", a_), Selections.b("挳", a_), Resource1.draw_circle_cr.ToBitmap(), ᜂ);
			toolStripMenuItem.DropDownItems.Add(value7);
			ToolStripMenuItem value8 = this.m_ᜀ.NewMenuItem(Selections.b("Ťᕦࡨᱪ㉬\u0e6eͰ\u1072", a_), Selections.b("挳䀹", a_), Resource1.draw_arc_cse.ToBitmap(), ᜁ);
			toolStripMenuItem.DropDownItems.Add(value8);
			string text = "";
			bool flag = _MachinePara.mLanguage == 0;
			int num = 26;
			while (true)
			{
				switch (num)
				{
				case 26:
					if (flag)
					{
						num = 12;
						continue;
					}
					text = Selections.b("⡤ࡦὨ\u0e6a", a_);
					num = 17;
					continue;
				case 13:
				case 22:
				{
					ToolStripMenuItem value16 = this.m_ᜀ.NewMenuItem(Selections.b("Ťᕦࡨᱪ㉬Ṯᕰᅲὴ", a_), text, Resource1.draw_qdbj.ToBitmap(), OnQDBJ);
					toolStripMenuItem.DropDownItems.Add(value16);
					flag8 = _MachinePara.mLanguage == 0;
					num = 3;
					continue;
				}
				case 3:
					if (flag8)
					{
						num = 7;
						continue;
					}
					text = Selections.b("㝤ࡦᵨ੪ᥬ੮", a_);
					num = 20;
					continue;
				case 5:
				case 17:
				{
					ToolStripMenuItem value11 = this.m_ᜀ.NewMenuItem(Selections.b("Ťᕦࡨᱪ㉬ɮṰղ\u1074", a_), text, Resource1.draw_move.ToBitmap(), ᜋ);
					toolStripMenuItem.DropDownItems.Add(value11);
					flag6 = _MachinePara.mLanguage == 0;
					num = 1;
					continue;
				}
				case 1:
					if (!flag6)
					{
						text = Selections.b("ᙤѦࡨὪᥬ੮Ͱ", a_);
						num = 10;
					}
					else
					{
						num = 28;
					}
					continue;
				case 14:
				case 23:
				{
					ToolStripMenuItem value13 = this.m_ᜀ.NewMenuItem(Selections.b("Ťᕦࡨᱪ㉬ᱮ॰ᅲὴ", a_), text, Resource1.draw_sxbj.ToBitmap(), OnXLBJ);
					toolStripMenuItem.DropDownItems.Add(value13);
					flag5 = _MachinePara.mLanguage == 0;
					num = 16;
					continue;
				}
				case 16:
					if (flag5)
					{
						num = 0;
						continue;
					}
					text = Selections.b("㙤፦ࡨᥪᥬٮὰᑲ啴ݶᙸቺ፼\u0b7eꆀ\ue682\ue184\uee86ﶈ\ue28a\ue38c\ue88e", a_);
					num = 13;
					continue;
				case 2:
					text = Selections.b("儈ᐸ㗽ꐺ", a_);
					num = 15;
					continue;
				case 10:
				case 18:
				{
					ToolStripMenuItem value9 = this.m_ᜀ.NewMenuItem(Selections.b("Ťᕦࡨᱪ㉬୮ɰ", a_), text, Resource1.draw_ds.ToBitmap(), ᜊ);
					toolStripMenuItem.DropDownItems.Add(value9);
					flag3 = _MachinePara.mLanguage == 0;
					num = 30;
					continue;
				}
				case 30:
					if (flag3)
					{
						num = 4;
						continue;
					}
					text = Selections.b("٤ࡦѨ४ѬŮᑰ", a_);
					num = 29;
					continue;
				case 7:
					text = Selections.b("긁௩", a_);
					if (true)
					{
					}
					num = 6;
					continue;
				case 6:
				case 20:
				{
					ToolStripMenuItem value15 = this.m_ᜀ.NewMenuItem(Selections.b("ࡤࡦ൨ɪ୬᙮\u2e70Ṳᱴն\u0b78ᑺ\u0f7c", a_), text, Resource1.modify_mirror.ToBitmap(), ᜑ);
					toolStripMenuItem.DropDownItems.Add(value15);
					result = toolStripMenuItem;
					num = 21;
					continue;
				}
				case 9:
				case 29:
				{
					ToolStripMenuItem value14 = this.m_ᜀ.NewMenuItem(Selections.b("Ťᕦࡨᱪ㉬ծᥰ", a_), text, Resource1.draw_jh.ToBitmap(), ᜉ);
					toolStripMenuItem.DropDownItems.Add(value14);
					flag7 = _MachinePara.mLanguage == 0;
					num = 11;
					continue;
				}
				case 11:
					if (flag7)
					{
						num = 24;
						continue;
					}
					text = Selections.b("ࡤ\u0e66᭨ᥪɬᵮ兰ղ\u1074ն൸ቺṼṾ\ued80\uef82ﲄ", a_);
					num = 27;
					continue;
				case 12:
					text = Selections.b("鸝켴", a_);
					num = 5;
					continue;
				case 4:
					text = Selections.b("똚漲", a_);
					num = 9;
					continue;
				case 28:
					text = Selections.b("㘆Ѓ", a_);
					num = 18;
					continue;
				case 25:
					text = Selections.b("\uea3a瀴缗\ufae5", a_);
					num = 23;
					continue;
				case 24:
					text = Selections.b("\ue733錐㗽ꐺ", a_);
					num = 32;
					continue;
				case 15:
				case 31:
				{
					ToolStripMenuItem value12 = this.m_ᜀ.NewMenuItem(Selections.b("Ťᕦࡨᱪ㉬ᱮŰṲᱴն\u0b78ᑺ\u0f7c", a_), text, Resource1.draw_spmirror.ToBitmap(), OnSPMirror);
					toolStripMenuItem.DropDownItems.Add(value12);
					flag4 = _MachinePara.mLanguage == 0;
					num = 8;
					continue;
				}
				case 8:
					if (!flag4)
					{
						text = Selections.b("㙤ɦᡨṪ\u086cŮተᙲ啴ቶᵸቺॼᙾ\uef80\ue482", a_);
						num = 14;
					}
					else
					{
						num = 25;
					}
					continue;
				case 27:
				case 32:
				{
					ToolStripMenuItem value10 = this.m_ᜀ.NewMenuItem(Selections.b("٤ᵦѨɪὬᵮṰŲ", a_), text, Resource1.czmirror.ToBitmap(), ᜌ);
					toolStripMenuItem.DropDownItems.Add(value10);
					flag2 = _MachinePara.mLanguage == 0;
					num = 19;
					continue;
				}
				case 19:
					if (!flag2)
					{
						text = Selections.b("ⵤࡦ᭨ɪᝬnὰݲᑴ᭶奸㙺ᑼൾ\uf380\uec82\uf784", a_);
						num = 31;
					}
					else
					{
						num = 2;
					}
					continue;
				case 0:
					text = Selections.b("ዩ\ude16缗\ufae5", a_);
					num = 22;
					continue;
				case 21:
					return result;
				}
				break;
			}
		}
	}

	private ToolStripMenuItem ᜇ()
	{
		int a_ = 6;
		if (true)
		{
		}
		ToolStripMenuItem toolStripMenuItem = new ToolStripMenuItem();
		toolStripMenuItem.Text = Selections.b("蘨匌", a_);
		ToolStripMenuItem value = this.m_ᜀ.NewMenuItem(Selections.b("էթ\u086bݭᙯୱ⭳፵\u0a77᭹\u0f7b᭽", a_), Selections.b("䠵\u0eff", a_), Resource1.modify_erase.ToBitmap(), _1713);
		toolStripMenuItem.DropDownItems.Add(value);
		ToolStripMenuItem value2 = this.m_ᜀ.NewMenuItem(Selections.b("էթ\u086bݭᙯୱ⭳ᕵ\u1777\u0a79ջ", a_), Selections.b("放尻", a_), Resource1.modify_copy.ToBitmap(), _1712);
		toolStripMenuItem.DropDownItems.Add(value2);
		ToolStripMenuItem value3 = this.m_ᜀ.NewMenuItem(Selections.b("էթ\u086bݭᙯୱ⭳\u1975ṷᱹ\u0f7b᭽\uf47f", a_), Selections.b("✷鄐", a_), Resource1.modify_offset.ToBitmap(), ᜐ);
		toolStripMenuItem.DropDownItems.Add(value3);
		ToolStripMenuItem value4 = this.m_ᜀ.NewMenuItem(Selections.b("էթ\u086bݭᙯୱ⭳᭵\u1777౹\u197b", a_), Selections.b("錞숻", a_), Resource1.modify_move.ToBitmap(), ᜎ);
		toolStripMenuItem.DropDownItems.Add(value4);
		ToolStripMenuItem toolStripMenuItem2 = this.m_ᜀ.NewMenuItem(Selections.b("էթ\u086bݭᙯୱ⭳յ᭷᭹ၻ᭽", a_), Selections.b("䄘同", a_), Resource1.modify_scale.ToBitmap(), _1714);
		toolStripMenuItem.DropDownItems.Add(value4);
		return toolStripMenuItem;
	}

	private void ᜆ()
	{
		if (true)
		{
		}
		ᜅ();
		ᜄ();
		ᜃ();
		ᜂ();
		ᜁ();
	}

	private ToolStrip ᜅ()
	{
		int a_ = 3;
		if (true)
		{
		}
		ToolStrip toolStrip = this.m_ᜀ.GetToolStrip(Selections.b("\u2064\u0366hὪ", a_));
		ToolStripButton value = this.m_ᜀ.NewToolStripButton(Selections.b("d\u0366hὪ㉬\u1a6eὰ\u1772\u1a74", a_));
		toolStrip.Items.Add(value);
		this.m_ᜅ = value;
		ToolStripButton value2 = this.m_ᜀ.NewToolStripButton(Selections.b("d\u0366hὪ㉬ᵮᑰ\u1772\u1a74", a_));
		toolStrip.Items.Add(value2);
		this.m_ᜆ = value2;
		return toolStrip;
	}

	private ToolStrip ᜄ()
	{
		int a_ = 9;
		ToolStrip toolStrip = this.m_ᜀ.GetToolStrip(Selections.b("⽪Ὤ\u0e6e\u0670", a_));
		ToolStripButton value = this.m_ᜀ.NewToolStripButton(Selections.b("ཪὬ\u0e6e\u0670Ⱳᡴᡶ\u0f78Ṻ", a_));
		toolStrip.Items.Add(value);
		ToolStripButton value2 = this.m_ᜀ.NewToolStripButton(Selections.b("ཪὬ\u0e6e\u0670ⱲᅴѶ", a_));
		toolStrip.Items.Add(value2);
		ToolStripButton value3 = this.m_ᜀ.NewToolStripButton(Selections.b("ཪὬ\u0e6e\u0670Ⱳὴὶ", a_));
		toolStrip.Items.Add(value3);
		ToolStripButton value4 = this.m_ᜀ.NewToolStripButton(Selections.b("ཪὬ\u0e6e\u0670Ⱳٴݶᑸቺ\u0f7cൾ\uee80\uf182", a_));
		toolStrip.Items.Add(value4);
		ToolStripButton value5 = this.m_ᜀ.NewToolStripButton(Selections.b("ཪὬ\u0e6e\u0670Ⱳٴ\u0f76᭸ᅺ", a_));
		toolStrip.Items.Add(value5);
		ToolStripButton value6 = this.m_ᜀ.NewToolStripButton(Selections.b("ཪὬ\u0e6e\u0670ⱲѴ፶᭸ᅺ", a_));
		toolStrip.Items.Add(value6);
		ToolStripButton value7 = this.m_ᜀ.NewToolStripButton(Selections.b("ࡪᝬɮᡰŲݴᡶ\u0b78", a_));
		toolStrip.Items.Add(value7);
		ToolStripButton value8 = this.m_ᜀ.NewToolStripButton(Selections.b("٪ɬ୮ᡰᕲ\u0c74⡶ᑸቺ\u0f7cൾ\uee80\uf182", a_));
		toolStrip.Items.Add(value8);
		ToolStrip result = toolStrip;
		if (true)
		{
		}
		return result;
	}

	private ToolStrip ᜃ()
	{
		int a_ = 19;
		if (true)
		{
		}
		ToolStrip toolStrip = this.m_ᜀ.GetToolStrip(Selections.b("㡴ᡶᵸቺ᭼پ", a_));
		ToolStripButton value = this.m_ᜀ.NewToolStripButton(Selections.b("ᡴᡶᵸቺ᭼پ\ude80\ue682\uf784\ue686愈\uee8a", a_));
		toolStrip.Items.Add(value);
		ToolStripButton value2 = this.m_ᜀ.NewToolStripButton(Selections.b("ᡴᡶᵸቺ᭼پ\ude80\ue082\uea84\uf786\uf088", a_));
		toolStrip.Items.Add(value2);
		ToolStripButton value3 = this.m_ᜀ.NewToolStripButton(Selections.b("ᡴᡶᵸቺ᭼پ\ude80\uee82\uec84\uf586ﮈ\ue48aﾌ", a_));
		toolStrip.Items.Add(value3);
		ToolStripButton value4 = this.m_ᜀ.NewToolStripButton(Selections.b("ᡴᡶᵸቺ᭼پ\ude80\uec82\ue384\ue186愈\uee8a歷", a_));
		toolStrip.Items.Add(value4);
		ToolStripButton value5 = this.m_ᜀ.NewToolStripButton(Selections.b("ᡴᡶᵸቺ᭼پ\ude80\uee82\uea84\uf186\uec88", a_));
		toolStrip.Items.Add(value5);
		ToolStripButton value6 = this.m_ᜀ.NewToolStripButton(Selections.b("ᡴᡶᵸቺ᭼پ\ude80\uf082\ue684\ue686\ue588\uee8a", a_));
		toolStrip.Items.Add(value6);
		return toolStrip;
	}

	private ToolStrip ᜂ()
	{
		int a_ = 14;
		switch (0)
		{
		default:
		{
			ToolStrip toolStrip = this.m_ᜀ.GetToolStrip(Selections.b("㱯፱൳፵\u0a77", a_));
			ToolStripButton value = this.m_ᜀ.NewToolStripButton(Selections.b("ᙯᵱٳ᭵\u1977\u0e79⍻ች\ue17fﮁ\ue183\uf485", a_));
			toolStrip.Items.Add(value);
			this.m_ᜇ = new ToolStripComboBox();
			this.m_ᜇ.DropDownStyle = ComboBoxStyle.DropDownList;
			this.m_ᜀ.AddToolStripItem(this.m_ᜇ);
			toolStrip.Items.Add(this.m_ᜇ);
			IEnumerator<DBTableRecord> enumerator = this.m_ᜃ.database.layerTable.GetEnumerator();
			try
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					default:
						num = 1;
						continue;
					case 1:
					{
						if (!enumerator.MoveNext())
						{
							num = 4;
							continue;
						}
						DBTableRecord current = enumerator.Current;
						Layer layer = current as Layer;
						ToolStripButton toolStripButton = new ToolStripButton(layer.name);
						toolStripButton.Tag = layer.id;
						this.m_ᜇ.Items.Add(toolStripButton);
						num = 3;
						continue;
					}
					case 3:
						if (1 == 0)
						{
						}
						goto default;
					case 4:
						num = 0;
						continue;
					case 0:
						break;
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
			ᜀ(this.m_ᜃ.currentLayerId);
			this.m_ᜇ.SelectedIndexChanged += _1718;
			return toolStrip;
		}
		}
	}

	private void _1718(object A_0, EventArgs A_1)
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			ObjectId objectId = default;
			bool flag2 = default;
			while (true)
			{
				bool flag = this.m_ᜇ.SelectedItem == null;
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 1:
					{
						if (flag)
						{
							num = 3;
							continue;
						}
						ToolStripButton toolStripButton = this.m_ᜇ.SelectedItem as ToolStripButton;
						objectId = (ObjectId)toolStripButton.Tag;
						flag2 = this.m_ᜃ.database.layerTable.Has(objectId);
						num = 0;
						continue;
					}
					case 2:
						this.m_ᜃ.currentLayerId = objectId;
						num = 4;
						continue;
					case 4:
						return;
					case 0:
						if (flag2)
						{
							num = 2;
							continue;
						}
						return;
					case 3:
						num = 5;
						continue;
					case 5:
						return;
					}
					break;
				}
			}
		}
		}
	}

	private void ᜀ(ObjectId A_0, ObjectId A_1)
	{
		ᜀ(A_1);
	}

	private int ᜀ(ObjectId A_0)
	{
		switch (0)
		{
		}
		bool flag = default;
		bool flag2 = default;
		int result = default;
		while (true)
		{
			int num = -1;
			int num2 = 0;
			int num3 = 2;
			while (true)
			{
				switch (num3)
				{
				case 2:
				case 7:
					flag = num2 < this.m_ᜇ.Items.Count;
					num3 = 6;
					continue;
				case 6:
				{
					if (!flag)
					{
						num3 = 0;
						continue;
					}
					ToolStripButton toolStripButton = this.m_ᜇ.Items[num2] as ToolStripButton;
					ObjectId objectId = (ObjectId)toolStripButton.Tag;
					flag2 = objectId == A_0;
					num3 = 1;
					continue;
				}
				case 1:
					if (!flag2)
					{
						num2++;
						num3 = 7;
					}
					else
					{
						num3 = 3;
					}
					continue;
				case 0:
				case 5:
					this.m_ᜇ.SelectedIndex = num;
					result = num;
					if (true)
					{
					}
					num3 = 4;
					continue;
				case 3:
					num = num2;
					num3 = 5;
					continue;
				case 4:
					return result;
				}
				break;
			}
		}
	}

	private void ᜁ(Layer A_0)
	{
		if (true)
		{
		}
		ToolStripButton toolStripButton = new ToolStripButton(A_0.name);
		toolStripButton.Tag = A_0.id;
		this.m_ᜇ.Items.Add(toolStripButton);
	}

	private void ᜀ(Layer A_0)
	{
		switch (0)
		{
		}
		bool flag2 = default;
		bool flag = default;
		while (true)
		{
			int num = 0;
			int num2 = 5;
			while (true)
			{
				switch (num2)
				{
				case 2:
					this.m_ᜇ.Items.RemoveAt(num);
					num2 = 3;
					continue;
				case 3:
					return;
				case 1:
					if (!flag2)
					{
						num++;
						num2 = 6;
					}
					else
					{
						num2 = 2;
					}
					continue;
				case 5:
				case 6:
					flag = num < this.m_ᜇ.Items.Count;
					num2 = 0;
					continue;
				case 0:
					if (true)
					{
					}
					if (flag)
					{
						ToolStripButton toolStripButton = this.m_ᜇ.Items[num] as ToolStripButton;
						ObjectId objectId = (ObjectId)toolStripButton.Tag;
						flag2 = objectId == A_0.id;
						num2 = 1;
					}
					else
					{
						num2 = 4;
					}
					continue;
				case 4:
					return;
				}
				break;
			}
		}
	}

	private void ᜁ(DBTableRecord A_0)
	{
		Layer a_ = A_0 as Layer;
		ᜁ(a_);
	}

	private void ᜀ(DBTableRecord A_0)
	{
		Layer a_ = A_0 as Layer;
		ᜀ(a_);
	}

	private ToolStrip ᜁ()
	{
		int a_ = 8;
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			ToolStrip toolStrip = this.m_ᜀ.GetToolStrip(Selections.b("㩩ṫŭo\u1771ٳɵŷ", a_));
			this.m_ᜈ = new ToolStripComboBox();
			this.m_ᜈ.DropDownStyle = ComboBoxStyle.DropDownList;
			this.m_ᜀ.AddToolStripItem(this.m_ᜈ);
			toolStrip.Items.Add(this.m_ᜈ);
			IEnumerator<LitCAD.Colors.Color> enumerator = this.m_ᜃ.commonColors.GetEnumerator();
			try
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						num = 2;
						continue;
					case 2:
					{
						if (!enumerator.MoveNext())
						{
							num = 0;
							continue;
						}
						LitCAD.Colors.Color current = enumerator.Current;
						ToolStripButton toolStripButton = new ToolStripButton(this.m_ᜃ.commonColors.ᜀ(current));
						toolStripButton.Tag = current;
						this.m_ᜈ.Items.Add(toolStripButton);
						num = 4;
						continue;
					}
					case 0:
						num = 3;
						continue;
					case 3:
						break;
					}
					break;
				}
			}
			finally
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					default:
						if (enumerator != null)
						{
							num = 1;
							continue;
						}
						break;
					case 1:
						enumerator.Dispose();
						num = 0;
						continue;
					case 0:
						break;
					}
					break;
				}
			}
			this.m_ᜉ = this.m_ᜈ.Items.Count;
			ToolStripButton toolStripButton2 = new ToolStripButton(Selections.b("揹蔉\uf2f5\u02ed山婳塵", a_));
			toolStripButton2.Tag = null;
			this.m_ᜈ.Items.Add(toolStripButton2);
			ᜀ(this.m_ᜃ.currentColor);
			this.m_ᜈ.SelectedIndexChanged += _1717;
			return toolStrip;
		}
		}
	}

	private void _1717(object A_0, EventArgs A_1)
	{
		switch (0)
		{
		}
		ToolStripButton toolStripButton = default;
		bool flag3 = default;
		ColorDialog colorDialog = default;
		bool flag2 = default;
		while (true)
		{
			bool flag = this.m_ᜈ.SelectedItem == null;
			int num = 9;
			while (true)
			{
				switch (num)
				{
				case 9:
					if (flag)
					{
						num = 3;
						continue;
					}
					toolStripButton = this.m_ᜈ.SelectedItem as ToolStripButton;
					flag3 = toolStripButton.Tag == null;
					num = 8;
					continue;
				case 7:
				{
					LitCAD.Colors.Color currentColor = LitCAD.Colors.Color.FromColor(colorDialog.Color);
					this.m_ᜃ.currentColor = currentColor;
					num = 0;
					continue;
				}
				case 8:
				{
					if (flag3)
					{
						num = 1;
						continue;
					}
					LitCAD.Colors.Color currentColor2 = (LitCAD.Colors.Color)toolStripButton.Tag;
					this.m_ᜃ.currentColor = currentColor2;
					num = 5;
					continue;
				}
				case 5:
					return;
				case 3:
					num = 6;
					continue;
				case 6:
					if (1 == 0)
					{
					}
					return;
				case 0:
				case 2:
					num = 10;
					continue;
				case 10:
					return;
				case 1:
				{
					colorDialog = new ColorDialog();
					colorDialog.AllowFullOpen = true;
					colorDialog.SolidColorOnly = true;
					DialogResult dialogResult = colorDialog.ShowDialog();
					flag2 = dialogResult == DialogResult.OK;
					num = 4;
					continue;
				}
				case 4:
					if (!flag2)
					{
						ᜀ(this.m_ᜃ.currentColor);
						num = 2;
					}
					else
					{
						num = 7;
					}
					continue;
				}
				break;
			}
		}
	}

	private void ᜀ(LitCAD.Colors.Color A_0, LitCAD.Colors.Color A_1)
	{
		ᜀ(A_1);
	}

	private int ᜀ(LitCAD.Colors.Color A_0)
	{
		switch (0)
		{
		}
		bool flag4 = default;
		ToolStripButton toolStripButton = default;
		bool flag3 = default;
		bool flag2 = default;
		bool flag = default;
		int result = default;
		while (true)
		{
			int num = -1;
			int num2 = 0;
			int num3 = 9;
			while (true)
			{
				switch (num3)
				{
				case 2:
				case 10:
					flag4 = num == -1;
					num3 = 11;
					continue;
				case 11:
					if (flag4)
					{
						num3 = 6;
						continue;
					}
					goto case 8;
				case 3:
					num2++;
					num3 = 5;
					continue;
				case 12:
				{
					LitCAD.Colors.Color color = (LitCAD.Colors.Color)toolStripButton.Tag;
					flag3 = color == A_0;
					num3 = 13;
					continue;
				}
				case 13:
					num3 = ((!flag3) ? 3 : 4);
					continue;
				case 6:
				{
					ToolStripButton toolStripButton2 = new ToolStripButton(A_0.Name);
					toolStripButton2.Tag = A_0;
					this.m_ᜈ.Items.Insert(this.m_ᜉ, toolStripButton2);
					num = this.m_ᜉ;
					num3 = 8;
					continue;
				}
				case 0:
					if (flag2)
					{
						num3 = 12;
						continue;
					}
					goto case 3;
				case 5:
				case 9:
					flag = num2 < this.m_ᜈ.Items.Count;
					num3 = 7;
					continue;
				case 7:
					if (flag)
					{
						toolStripButton = this.m_ᜈ.Items[num2] as ToolStripButton;
						flag2 = toolStripButton.Tag != null;
						num3 = 0;
					}
					else
					{
						num3 = 10;
					}
					continue;
				case 8:
					this.m_ᜈ.SelectedIndex = num;
					result = num;
					num3 = 1;
					continue;
				case 1:
					if (true)
					{
					}
					return result;
				case 4:
					num = num2;
					num3 = 2;
					continue;
				}
				break;
			}
		}
	}

	private void _1716(object A_0, EventArgs A_1)
	{
		int a_ = 5;
		switch (0)
		{
		}
		bool flag6 = default;
		bool flag5 = default;
		int num3 = default;
		int count = default;
		Block block = default;
		bool flag7 = default;
		bool flag4 = default;
		bool flag3 = default;
		bool flag2 = default;
		while (true)
		{
			bool flag = this.m_ᜄ.ᜫ();
			int num = 20;
			while (true)
			{
				switch (num)
				{
				case 20:
					if (flag)
					{
						num = 13;
						continue;
					}
					flag6 = this.m_ᜄ.ᜣ.Count > 0;
					num = 7;
					continue;
				case 5:
				case 15:
					flag5 = num3 < count;
					if (true)
					{
					}
					num = 9;
					continue;
				case 9:
					if (!flag5)
					{
						num = 3;
						continue;
					}
					block.AppendEntity(this.m_ᜄ.ᜢ[num3]);
					num3++;
					num = 15;
					continue;
				case 1:
					block.ClearEntity();
					num3 = 0;
					num = 5;
					continue;
				case 0:
					return;
				case 21:
					num = 18;
					continue;
				case 12:
				{
					int count2 = this.m_ᜄ.ᜣ[this.m_ᜄ.ᜣ.Count - 1].Count;
					this.m_ᜄ._1719(this.m_ᜄ.ᜣ[this.m_ᜄ.ᜣ.Count - 1][count2 - 1]);
					this.m_ᜄ.ᜤ().currentDYINdex = 0;
					_1757 obj = this.m_ᜄ;
					int num2 = obj._171A();
					obj._1717(num2 - 1);
					this.m_ᜄ.ᜤ().SetDYP(this.m_ᜄ.ᜤ().currentDYINdex);
					this.m_ᜄ._1739().Clear();
					this.m_ᜄ._171A(A_0: true);
					num = 10;
					continue;
				}
				case 10:
					return;
				case 3:
					this.m_ᜄ._171A(A_0: true);
					this.m_ᜄ.ᜢ.Clear();
					this.m_ᜄ.ᜣ.RemoveAt(this.m_ᜄ.ᜣ.Count - 1);
					num = 21;
					continue;
				case 2:
					return;
				case 11:
				{
					block = this.m_ᜃ.database.blockTable[Selections.b("⩦٨ཪ\u086c\u036e≰Ͳᑴᑶᱸ", a_)] as Block;
					List<Entity> list = new List<Entity>();
					flag7 = block != null;
					num = 6;
					continue;
				}
				case 6:
					if (flag7)
					{
						num = 1;
						continue;
					}
					goto case 21;
				case 7:
					if (flag6)
					{
						num = 4;
						continue;
					}
					return;
				case 18:
					num = 8;
					continue;
				case 8:
					return;
				case 4:
					this.m_ᜄ.ᜢ.Clear();
					this.m_ᜄ.ᜢ = this.m_ᜄ.ᜣ[this.m_ᜄ.ᜣ.Count - 1];
					flag4 = this.m_ᜄ.ᜢ.Count > 0;
					num = 19;
					continue;
				case 19:
					num = (flag4 ? 16 : 2);
					continue;
				case 13:
					flag3 = this.m_ᜄ.ᜣ.Count > 0;
					num = 17;
					continue;
				case 17:
					num = (flag3 ? 12 : 0);
					continue;
				case 16:
					count = this.m_ᜄ.ᜢ.Count;
					flag2 = count > 0;
					num = 14;
					continue;
				case 14:
					if (flag2)
					{
						num = 11;
						continue;
					}
					goto case 18;
				}
				break;
			}
		}
	}

	private void _1715(object A_0, EventArgs A_1)
	{
		ᜑ cmd = new ᜑ();
		this.m_ᜄ.OnCommand(cmd);
	}

	public void ONCombinate()
	{
	}

	public void OnScsle(double xscale, double yscale)
	{
		if (true)
		{
		}
		_1754 obj = new _1754();
		obj.ᜀ(xscale, yscale);
		this.m_ᜄ.OnCommand(obj);
	}

	private void _1714(object A_0, EventArgs A_1)
	{
		_1754 cmd = new _1754();
		this.m_ᜄ.OnCommand(cmd);
	}

	private void _1713(object A_0, EventArgs A_1)
	{
		_1738 cmd = new _1738();
		this.m_ᜄ.OnCommand(cmd);
	}

	private void _1712(object A_0, EventArgs A_1)
	{
		_1753 cmd = new _1753();
		this.m_ᜄ.OnCommand(cmd);
	}

	private void ᜑ(object A_0, EventArgs A_1)
	{
		ᜆ cmd = new ᜆ();
		this.m_ᜄ.OnCommand(cmd);
	}

	private void ᜐ(object A_0, EventArgs A_1)
	{
		ᝀ cmd = new ᝀ();
		this.m_ᜄ.OnCommand(cmd);
	}

	private void ᜏ(object A_0, EventArgs A_1)
	{
	}

	private void ᜎ(object A_0, EventArgs A_1)
	{
		ᝅ cmd = new ᝅ();
		this.m_ᜄ.OnCommand(cmd);
	}

	private void ᜍ(object A_0, EventArgs A_1)
	{
	}

	public void OnQDBJ(object sender, EventArgs e)
	{
		this.m_ᜄ.ᜥ();
	}

	public void OnXLBJ(object sender, EventArgs e)
	{
		this.m_ᜄ.ᜩ();
	}

	public void OnSPMirror(object sender, EventArgs e)
	{
		this.m_ᜄ._1718(0);
	}

	private void ᜌ(object A_0, EventArgs A_1)
	{
		this.m_ᜄ._1718(1);
	}

	private void ᜋ(object A_0, EventArgs A_1)
	{
		if (true)
		{
		}
		this.m_ᜄ._1718(A_0: false);
		this.m_ᜄ._1717(A_0: false);
		this.m_ᜄ._1717(0);
	}

	private void ᜊ(object A_0, EventArgs A_1)
	{
		this.m_ᜄ._1732();
	}

	private void ᜉ(object A_0, EventArgs A_1)
	{
		this.m_ᜄ.ᜨ();
	}

	private void ᜈ(object A_0, EventArgs A_1)
	{
		ᝌ cmd = new ᝌ();
		this.m_ᜄ.OnCommand(cmd);
	}

	private void ᜇ(object A_0, EventArgs A_1)
	{
		ᜡ cmd = new ᜡ();
		this.m_ᜄ.OnCommand(cmd);
	}

	private void ᜆ(object A_0, EventArgs A_1)
	{
		_173D cmd = new _173D();
		this.m_ᜄ.OnCommand(cmd);
	}

	private void ᜅ(object A_0, EventArgs A_1)
	{
		_173E cmd = new _173E();
		this.m_ᜄ.OnCommand(cmd);
	}

	private void ᜄ(object A_0, EventArgs A_1)
	{
		_1756 cmd = new _1756();
		this.m_ᜄ.OnCommand(cmd);
	}

	private void ᜃ(object A_0, EventArgs A_1)
	{
		_1715 cmd = new _1715();
		this.m_ᜄ.OnCommand(cmd);
	}

	private void ᜂ(object A_0, EventArgs A_1)
	{
		ᜇ cmd = new ᜇ();
		this.m_ᜄ.OnCommand(cmd);
	}

	private void ᜁ(object A_0, EventArgs A_1)
	{
		ᝋ cmd = new ᝋ();
		this.m_ᜄ.OnCommand(cmd);
	}

	private void ᜀ(object A_0, EventArgs A_1)
	{
		LayersManagementForm.Instance.Show();
	}

	protected override void OnFormClosing(FormClosingEventArgs e)
	{
		this.m_ᜀ.DisableAll();
		base.OnFormClosing(e);
	}

	internal void _1713()
	{
	}

	protected override void Dispose(bool disposing)
	{
		bool flag = default;
		while (true)
		{
			int num = 0;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 0:
					if (true)
					{
					}
					num = ((!disposing) ? 1 : 3);
					continue;
				case 3:
					num = 6;
					continue;
				case 6:
					num2 = ((this.m_ᜊ != null) ? 1 : 0);
					goto IL_006d;
				case 2:
					this.m_ᜊ.Dispose();
					num = 5;
					continue;
				case 4:
					if (flag)
					{
						num = 2;
						continue;
					}
					goto case 5;
				case 1:
					num2 = 0;
					goto IL_006d;
				case 5:
					{
						base.Dispose(disposing);
						return;
					}
					IL_006d:
					flag = (byte)num2 != 0;
					num = 4;
					continue;
				}
				break;
			}
		}
	}

	private void ᜀ()
	{
		int a_ = 9;
		if (true)
		{
		}
		SuspendLayout();
		AutoScaleDimensions = new SizeF(8f, 15f);
		AutoScaleMode = AutoScaleMode.Font;
		ClientSize = new Size(746, 374);
		FormBorderStyle = FormBorderStyle.None;
		Name = Selections.b("⽪ɬ౮ѰṲ\u1074\u1976൸㵺ቼൾ\uec80", a_);
		Text = Selections.b("⽪ɬ౮ѰṲ\u1074\u1976൸㵺ቼൾ\uec80", a_);
		ResumeLayout(performLayout: false);
	}
}
