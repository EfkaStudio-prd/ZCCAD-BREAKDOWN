using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace DXFLib;

public class DXFHeader
{
	public enum Direction
	{
		CounterClockWise,
		ClockWise
	}

	public enum AttribVisibility
	{
		None,
		Normal,
		All
	}

	public enum ColorEntity
	{
		ByBlock = 0,
		ByLayer = 0x100
	}

	public enum MultilineJustification
	{
		Top,
		Middle,
		Bottom
	}

	public enum CoordinateDisplay
	{
		Static,
		UpdateContinuous,
		DLessAFormat
	}

	public enum DeletePolicy
	{
		Deleted,
		Retained
	}

	public enum SuppressionZeroPolicy
	{
		SuppressZeroFeetKeepInches,
		IncludeZeroFeetKeepInchs,
		IncludeZeroFeetSuppressInches,
		IncludeZeroInchesSupressFeet
	}

	public enum UnitType
	{
		Scientific = 1,
		Decimal,
		Engineering,
		ArchitecturalStacked,
		FractionalStacked,
		Architectural,
		Fractional
	}

	public enum EntityGroupingPolicy
	{
		CreateAssociations = 1,
		DrawIndividual = 0
	}

	public enum Angletype
	{
		DecimalDegree,
		DegreeMinutesSeconds,
		Gradians,
		Radians,
		SurveyoursUnits
	}

	public enum TextPositionings
	{
		AboveDimensionLineAndCenterJustifiedBetweenExtensionLines,
		AboveDimensionLineAndNextToFirstExtensionLine,
		AboveDimensionLineAndNextToSecondExtensionLine,
		AboveAndCenterJustifiedToFirstExtensionLine,
		AboveAndCenterJustifiedToSecondExtensionLine
	}

	public enum SuppressionSettings
	{
		NotSuppressed,
		Suppressed
	}

	public enum DraggingPolicy
	{
		RecomputeDimensionsWhileDragging,
		DragOriginalImage
	}

	public enum CursorControl
	{
		OnlyDimensionLine,
		TextAndDimensionLine
	}

	public enum DisplaySilhouettePolicy
	{
		DontDraw,
		Draw
	}

	public enum DraggingMode
	{
		off,
		on,
		auto
	}

	public enum DrawingUnits
	{
		English,
		Metric
	}

	public enum SelectionPolicy
	{
		NoGroupingAtAll,
		GroupSelection,
		AssociativeHatchSelection,
		Both
	}

	public enum PolyLineGeneration
	{
		EachVertexADash,
		ContinousPatternAroundVertices
	}

	public enum LinetypeScaling
	{
		ViewportScaling,
		NoScaling
	}

	public enum ShadingOptions
	{
		ShadeFaces,
		ShadeFacesHighlightEdgesInBlack,
		DontFillFacesAndEdgesInEntityColor,
		FacesInEntityColorEdgesInBlack
	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int? ᜀ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private string ᜁ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double? ᜂ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Direction? ᜃ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private bool? ᜄ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private AttribVisibility? ᜅ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private bool? ᜆ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int? ᜇ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int? ᜈ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int? ᜉ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private ColorEntity? ᜊ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double? ᜋ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private string ᜌ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double? ᜍ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double? ᜎ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double? ᜏ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double? ᜐ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private string ᜑ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private MultilineJustification? _1712;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double? _1713;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private string _1714;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private CoordinateDisplay? _1715;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private DeletePolicy? _1716;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int? _1717;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int? _1718;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double? _1719;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int? _171A;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private SuppressionZeroPolicy? _171B;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private UnitType? _171C;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private SuppressionZeroPolicy? _171D;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private string _171E;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private EntityGroupingPolicy? ᜟ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double? ᜠ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Angletype? ᜡ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private string ᜢ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private string ᜣ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private string ᜤ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double? ᜥ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int? ᜦ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int? ᜧ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private string ᜨ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int? ᜩ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double? ᜪ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double? ᜫ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double? ᜬ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double? ᜭ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int? ᜮ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double? ᜯ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private TextPositionings? ᜰ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double? ᜱ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int? _1732;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private string _1733;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double? _1734;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int? _1735;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double? _1736;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private SuppressionSettings? _1737;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private SuppressionSettings? _1738;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int? _1739;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int? _173A;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private DraggingPolicy? _173B;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int? _173C;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private string _173D;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int? _173E;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int? _173F;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double? ᝀ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int? ᝁ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int? ᝂ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double? ᝃ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int? ᝄ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int? ᝅ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int? ᝆ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private MultilineJustification? ᝇ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double? ᝈ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double? ᝉ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double? ᝊ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private string ᝋ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double? ᝌ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private SuppressionZeroPolicy? ᝍ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private UnitType? ᝎ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private CursorControl? ᝏ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private SuppressionZeroPolicy? ᝐ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private DisplaySilhouettePolicy? ᝑ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private DraggingMode? _1752;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private string _1753;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double? _1754;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private DXFPoint _1755;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private DXFPoint _1756;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double? _1757;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int? _1758;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int? _1759;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private string _175A;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private DXFPoint _175B;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int? _175C;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private DXFPoint _175D;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private DXFPoint _175E;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double? _175F;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int? ᝠ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int? ᝡ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int ᝢ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private DrawingUnits? ᝣ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private string ᝤ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int? ᝥ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int? ᝦ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int? ᝧ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int? ᝨ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double? ᝩ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double? ᝪ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private DXFPoint ᝫ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private DXFPoint ᝬ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private SelectionPolicy? _176D;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private DXFPoint ᝮ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int? ᝯ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private DXFPoint ᝰ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private DXFPoint _1771;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private PolyLineGeneration? _1772;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double? _1773;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int? _1774;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private LinetypeScaling? _1775;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private string _1776;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private DXFPoint _1777;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private DXFPoint _1778;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private DXFPoint _1779;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int? _177A;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int? _177B;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private ShadingOptions? _177C;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int? _177D;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double _177E;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int? _177F;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int? ក;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int? ខ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int? គ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int? ឃ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int? ង;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int? ច;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int? ឆ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int? ជ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double? ឈ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double? ញ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double? ដ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double? ឋ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double? ឌ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private string ឍ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double? ណ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int? ត;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double? ថ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int? ទ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private string ធ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private DXFPoint ន;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private DXFPoint ប;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private DXFPoint ផ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int? ព;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int? ភ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int? ម;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int? យ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int? រ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int? ល;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double? វ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double? ឝ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double? ឞ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double? ស;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double? ហ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int? ឡ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int? អ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int? ឣ;

	[_171B("$ACADMAINTVER")]
	public int? MaintenanceVersionNumber
	{
		[CompilerGenerated]
		get
		{
			return ᜀ;
		}
		[CompilerGenerated]
		set
		{
			ᜀ = value;
		}
	}

	[_171B("$ACADVER")]
	public string AutoCADVersion
	{
		[CompilerGenerated]
		get
		{
			return ᜁ;
		}
		[CompilerGenerated]
		set
		{
			ᜁ = value;
		}
	}

	[_171B("$ANGBASE")]
	public double? AngleBase
	{
		[CompilerGenerated]
		get
		{
			return ᜂ;
		}
		[CompilerGenerated]
		set
		{
			ᜂ = value;
		}
	}

	[_171B("$ANGDIR")]
	public Direction? AngleDirection
	{
		[CompilerGenerated]
		get
		{
			return ᜃ;
		}
		[CompilerGenerated]
		set
		{
			ᜃ = value;
		}
	}

	[_171B("$ATTDIA")]
	public bool? AttributeDialogs
	{
		[CompilerGenerated]
		get
		{
			return ᜄ;
		}
		[CompilerGenerated]
		set
		{
			ᜄ = value;
		}
	}

	[_171B("$ATTMODE")]
	public AttribVisibility? AttributeVisibility
	{
		[CompilerGenerated]
		get
		{
			return ᜅ;
		}
		[CompilerGenerated]
		set
		{
			ᜅ = value;
		}
	}

	[_171B("$ATTREQ")]
	public bool? RequestAttributesDuringInsert
	{
		[CompilerGenerated]
		get
		{
			return ᜆ;
		}
		[CompilerGenerated]
		set
		{
			ᜆ = value;
		}
	}

	[_171B("$AUINTS")]
	public int? AngleUnits
	{
		[CompilerGenerated]
		get
		{
			return ᜇ;
		}
		[CompilerGenerated]
		set
		{
			ᜇ = value;
		}
	}

	[_171B("$AUPREC")]
	public int? AngleUnitPrecision
	{
		[CompilerGenerated]
		get
		{
			return ᜈ;
		}
		[CompilerGenerated]
		set
		{
			ᜈ = value;
		}
	}

	[_171B("$BLIPMODE")]
	public int? BlipMode
	{
		[CompilerGenerated]
		get
		{
			return ᜉ;
		}
		[CompilerGenerated]
		set
		{
			ᜉ = value;
		}
	}

	[_171B("$CECOLOR")]
	public ColorEntity? CurrentEntityColor
	{
		[CompilerGenerated]
		get
		{
			return ᜊ;
		}
		[CompilerGenerated]
		set
		{
			ᜊ = value;
		}
	}

	[_171B("$CELTSCALE")]
	public double? CurrentEntityLinetypeScale
	{
		[CompilerGenerated]
		get
		{
			return ᜋ;
		}
		[CompilerGenerated]
		set
		{
			ᜋ = value;
		}
	}

	[_171B("$CELTYPE")]
	public string EntityLinetypeName
	{
		[CompilerGenerated]
		get
		{
			return ᜌ;
		}
		[CompilerGenerated]
		set
		{
			ᜌ = value;
		}
	}

	[_171B("$CHAMFERA")]
	public double? FirstChamferDistance
	{
		[CompilerGenerated]
		get
		{
			return ᜍ;
		}
		[CompilerGenerated]
		set
		{
			ᜍ = value;
		}
	}

	[_171B("$CHAMFERB")]
	public double? SecondChamferDistance
	{
		[CompilerGenerated]
		get
		{
			return ᜎ;
		}
		[CompilerGenerated]
		set
		{
			ᜎ = value;
		}
	}

	[_171B("$CHAMFERC")]
	public double? ChamferLength
	{
		[CompilerGenerated]
		get
		{
			return ᜏ;
		}
		[CompilerGenerated]
		set
		{
			ᜏ = value;
		}
	}

	[_171B("$CHAMFERD")]
	public double? ChamferAngle
	{
		[CompilerGenerated]
		get
		{
			return ᜐ;
		}
		[CompilerGenerated]
		set
		{
			ᜐ = value;
		}
	}

	[_171B("$CLAYER")]
	public string CurrentLayer
	{
		[CompilerGenerated]
		get
		{
			return ᜑ;
		}
		[CompilerGenerated]
		set
		{
			ᜑ = value;
		}
	}

	[_171B("$CMLJUST")]
	public MultilineJustification? CurrentMultilineJustification
	{
		[CompilerGenerated]
		get
		{
			return _1712;
		}
		[CompilerGenerated]
		set
		{
			_1712 = value;
		}
	}

	[_171B("$CMLSCALE")]
	public double? CurrentMultilineScale
	{
		[CompilerGenerated]
		get
		{
			return _1713;
		}
		[CompilerGenerated]
		set
		{
			_1713 = value;
		}
	}

	[_171B("$CMLSTYLE")]
	public string CurrentMultilineStyle
	{
		[CompilerGenerated]
		get
		{
			return _1714;
		}
		[CompilerGenerated]
		set
		{
			_1714 = value;
		}
	}

	[_171B("$COORDS")]
	public CoordinateDisplay? CoordinateUpdateSetting
	{
		[CompilerGenerated]
		get
		{
			return _1715;
		}
		[CompilerGenerated]
		set
		{
			_1715 = value;
		}
	}

	[_171B("$DELOBJ")]
	public DeletePolicy? DeletionPolicy
	{
		[CompilerGenerated]
		get
		{
			return _1716;
		}
		[CompilerGenerated]
		set
		{
			_1716 = value;
		}
	}

	[_171B("$DIMALT")]
	public int? AlternateUnitConversionIfNonzero
	{
		[CompilerGenerated]
		get
		{
			return _1717;
		}
		[CompilerGenerated]
		set
		{
			_1717 = value;
		}
	}

	[_171B("$DIMALTD")]
	public int? AlternateUnitDecimalPlaces
	{
		[CompilerGenerated]
		get
		{
			return _1718;
		}
		[CompilerGenerated]
		set
		{
			_1718 = value;
		}
	}

	[_171B("$DIMALTF")]
	public double? AlternateUnitScaleFactor
	{
		[CompilerGenerated]
		get
		{
			return _1719;
		}
		[CompilerGenerated]
		set
		{
			_1719 = value;
		}
	}

	[_171B("$DIMALTTD")]
	public int? AlternateUnitToleranceDecimals
	{
		[CompilerGenerated]
		get
		{
			return _171A;
		}
		[CompilerGenerated]
		set
		{
			_171A = value;
		}
	}

	[_171B("$DIMALTTZ")]
	public SuppressionZeroPolicy? AlternateUnitSuppressionPolicyForTolerances
	{
		[CompilerGenerated]
		get
		{
			return _171B;
		}
		[CompilerGenerated]
		set
		{
			_171B = value;
		}
	}

	[_171B("$DIMALTU")]
	public UnitType? AlternateUnitFormat
	{
		[CompilerGenerated]
		get
		{
			return _171C;
		}
		[CompilerGenerated]
		set
		{
			_171C = value;
		}
	}

	[_171B("$DIMALTZ")]
	public SuppressionZeroPolicy? ALternateUnitSuppressionPolicyForValues
	{
		[CompilerGenerated]
		get
		{
			return _171D;
		}
		[CompilerGenerated]
		set
		{
			_171D = value;
		}
	}

	[_171B("$DIMAPOST")]
	public string AlternateUnitSuffix
	{
		[CompilerGenerated]
		get
		{
			return _171E;
		}
		[CompilerGenerated]
		set
		{
			_171E = value;
		}
	}

	[_171B("$DIMASO")]
	public EntityGroupingPolicy? EntityGrouping
	{
		[CompilerGenerated]
		get
		{
			return ᜟ;
		}
		[CompilerGenerated]
		set
		{
			ᜟ = value;
		}
	}

	[_171B("$DIMASZ")]
	public double? DimensioningArrowSize
	{
		[CompilerGenerated]
		get
		{
			return ᜠ;
		}
		[CompilerGenerated]
		set
		{
			ᜠ = value;
		}
	}

	[_171B("$DIMAUNIT")]
	public Angletype? AlternateUnitAngleType
	{
		[CompilerGenerated]
		get
		{
			return ᜡ;
		}
		[CompilerGenerated]
		set
		{
			ᜡ = value;
		}
	}

	[_171B("$DIMBLK")]
	public string ArrowBlockName
	{
		[CompilerGenerated]
		get
		{
			return ᜢ;
		}
		[CompilerGenerated]
		set
		{
			ᜢ = value;
		}
	}

	[_171B("$DIMBLK1")]
	public string FirstArrowBlockName
	{
		[CompilerGenerated]
		get
		{
			return ᜣ;
		}
		[CompilerGenerated]
		set
		{
			ᜣ = value;
		}
	}

	[_171B("$DIMBLK2")]
	public string SecondArrowBlockName
	{
		[CompilerGenerated]
		get
		{
			return ᜤ;
		}
		[CompilerGenerated]
		set
		{
			ᜤ = value;
		}
	}

	[_171B("$DIMCEN")]
	public double? MarkLinesSizeCenter
	{
		[CompilerGenerated]
		get
		{
			return ᜥ;
		}
		[CompilerGenerated]
		set
		{
			ᜥ = value;
		}
	}

	[_171B("$DIMCLRD")]
	public int? DimensionLineColor
	{
		[CompilerGenerated]
		get
		{
			return ᜦ;
		}
		[CompilerGenerated]
		set
		{
			ᜦ = value;
		}
	}

	[_171B("$DIMCLRE")]
	public int? DimensionExtensionLineColor
	{
		[CompilerGenerated]
		get
		{
			return ᜧ;
		}
		[CompilerGenerated]
		set
		{
			ᜧ = value;
		}
	}

	[_171B("$DIMCLRT")]
	public string DimensionLineTextColor
	{
		[CompilerGenerated]
		get
		{
			return ᜨ;
		}
		[CompilerGenerated]
		set
		{
			ᜨ = value;
		}
	}

	[_171B("$DIMDEC")]
	public int? ToleranceDecimalsForPrimaryunit
	{
		[CompilerGenerated]
		get
		{
			return ᜩ;
		}
		[CompilerGenerated]
		set
		{
			ᜩ = value;
		}
	}

	[_171B("$DIMDLE")]
	public double? DimensionLineExtension
	{
		[CompilerGenerated]
		get
		{
			return ᜪ;
		}
		[CompilerGenerated]
		set
		{
			ᜪ = value;
		}
	}

	[_171B("$DIMDLI")]
	public double? DimensionLineIncrement
	{
		[CompilerGenerated]
		get
		{
			return ᜫ;
		}
		[CompilerGenerated]
		set
		{
			ᜫ = value;
		}
	}

	[_171B("$DIMEXE")]
	public double? ExtensionLineExtension
	{
		[CompilerGenerated]
		get
		{
			return ᜬ;
		}
		[CompilerGenerated]
		set
		{
			ᜬ = value;
		}
	}

	[_171B("$DIMEXO")]
	public double? ExtensionLineOffset
	{
		[CompilerGenerated]
		get
		{
			return ᜭ;
		}
		[CompilerGenerated]
		set
		{
			ᜭ = value;
		}
	}

	[_171B("$DIMFIT")]
	public int? TextAndArrowPlacement
	{
		[CompilerGenerated]
		get
		{
			return ᜮ;
		}
		[CompilerGenerated]
		set
		{
			ᜮ = value;
		}
	}

	[_171B("$DIMGAP")]
	public double? DimensionLineGap
	{
		[CompilerGenerated]
		get
		{
			return ᜯ;
		}
		[CompilerGenerated]
		set
		{
			ᜯ = value;
		}
	}

	[_171B("$DIMJUST")]
	public TextPositionings? HorizontalTextPosition
	{
		[CompilerGenerated]
		get
		{
			return ᜰ;
		}
		[CompilerGenerated]
		set
		{
			ᜰ = value;
		}
	}

	[_171B("$DIMLFAC")]
	public double? LinearMeasurementScaleFactor
	{
		[CompilerGenerated]
		get
		{
			return ᜱ;
		}
		[CompilerGenerated]
		set
		{
			ᜱ = value;
		}
	}

	[_171B("$DIMLIM")]
	public int? DimensionLimitsIfNonZero
	{
		[CompilerGenerated]
		get
		{
			return _1732;
		}
		[CompilerGenerated]
		set
		{
			_1732 = value;
		}
	}

	[_171B("$DIMPOST")]
	public string DimensionSuffix
	{
		[CompilerGenerated]
		get
		{
			return _1733;
		}
		[CompilerGenerated]
		set
		{
			_1733 = value;
		}
	}

	[_171B("$DIMRND")]
	public double? DimensionDistanceRounding
	{
		[CompilerGenerated]
		get
		{
			return _1734;
		}
		[CompilerGenerated]
		set
		{
			_1734 = value;
		}
	}

	[_171B("$DIMSAH")]
	public int? UseSeparateArrowsBlocksIfNonZero
	{
		[CompilerGenerated]
		get
		{
			return _1735;
		}
		[CompilerGenerated]
		set
		{
			_1735 = value;
		}
	}

	[_171B("$DIMSCALE")]
	public double? DimensioningScale
	{
		[CompilerGenerated]
		get
		{
			return _1736;
		}
		[CompilerGenerated]
		set
		{
			_1736 = value;
		}
	}

	[_171B("$DIMSD1")]
	public SuppressionSettings? SuppressionOfFirstExtensionLine
	{
		[CompilerGenerated]
		get
		{
			return _1737;
		}
		[CompilerGenerated]
		set
		{
			_1737 = value;
		}
	}

	[_171B("$DIMSD2")]
	public SuppressionSettings? SuppressionOfSecondExtensionLine
	{
		[CompilerGenerated]
		get
		{
			return _1738;
		}
		[CompilerGenerated]
		set
		{
			_1738 = value;
		}
	}

	[_171B("$DIMSE1")]
	public int? SuppressFirstExtensionLineIfNonZero
	{
		[CompilerGenerated]
		get
		{
			return _1739;
		}
		[CompilerGenerated]
		set
		{
			_1739 = value;
		}
	}

	[_171B("$DIMSE2")]
	public int? SuppressSecondExtensionLineIfNonZero
	{
		[CompilerGenerated]
		get
		{
			return _173A;
		}
		[CompilerGenerated]
		set
		{
			_173A = value;
		}
	}

	[_171B("$DIMSHO")]
	public DraggingPolicy? DraggingSettings
	{
		[CompilerGenerated]
		get
		{
			return _173B;
		}
		[CompilerGenerated]
		set
		{
			_173B = value;
		}
	}

	[_171B("$DIMSOXD")]
	public int? SuppressOutsideExtensionLinesIfNonZero
	{
		[CompilerGenerated]
		get
		{
			return _173C;
		}
		[CompilerGenerated]
		set
		{
			_173C = value;
		}
	}

	[_171B("$DIMSTYLE")]
	public string DimensionStyleName
	{
		[CompilerGenerated]
		get
		{
			return _173D;
		}
		[CompilerGenerated]
		set
		{
			_173D = value;
		}
	}

	[_171B("$DIMTAD")]
	public int? TextAboveDimensionLineIfNonZero
	{
		[CompilerGenerated]
		get
		{
			return _173E;
		}
		[CompilerGenerated]
		set
		{
			_173E = value;
		}
	}

	[_171B("$DIMTDEC")]
	public int? NumberOfDimensionToleranceDecimals
	{
		[CompilerGenerated]
		get
		{
			return _173F;
		}
		[CompilerGenerated]
		set
		{
			_173F = value;
		}
	}

	[_171B("$DIMTFAC")]
	public double? DimensionToleranceScaleFactor
	{
		[CompilerGenerated]
		get
		{
			return ᝀ;
		}
		[CompilerGenerated]
		set
		{
			ᝀ = value;
		}
	}

	[_171B("$DIMTIH")]
	public int? TextInsideHorizontalIfNonZero
	{
		[CompilerGenerated]
		get
		{
			return ᝁ;
		}
		[CompilerGenerated]
		set
		{
			ᝁ = value;
		}
	}

	[_171B("$DIMTIX")]
	public int? ForceTextInsideExtensionsIfNonZero
	{
		[CompilerGenerated]
		get
		{
			return ᝂ;
		}
		[CompilerGenerated]
		set
		{
			ᝂ = value;
		}
	}

	[_171B("$DIMTM")]
	public double? MinusTolerance
	{
		[CompilerGenerated]
		get
		{
			return ᝃ;
		}
		[CompilerGenerated]
		set
		{
			ᝃ = value;
		}
	}

	[_171B("$DIMTOFL")]
	public int? IfTextOutsideExtensionsForceLineExtensionsBetweenExtensionsIfNonZero
	{
		[CompilerGenerated]
		get
		{
			return ᝄ;
		}
		[CompilerGenerated]
		set
		{
			ᝄ = value;
		}
	}

	[_171B("$DIMTOH")]
	public int? TextOutsideHorizontalIfNonZero
	{
		[CompilerGenerated]
		get
		{
			return ᝅ;
		}
		[CompilerGenerated]
		set
		{
			ᝅ = value;
		}
	}

	[_171B("$DIMTOL")]
	public int? DimensionTolerancesGeneratedIfNonZero
	{
		[CompilerGenerated]
		get
		{
			return ᝆ;
		}
		[CompilerGenerated]
		set
		{
			ᝆ = value;
		}
	}

	[_171B("$DIMTOLJ")]
	public MultilineJustification? ToleranceJustification
	{
		[CompilerGenerated]
		get
		{
			return ᝇ;
		}
		[CompilerGenerated]
		set
		{
			ᝇ = value;
		}
	}

	[_171B("$DIMTP")]
	public double? PlusTolerance
	{
		[CompilerGenerated]
		get
		{
			return ᝈ;
		}
		[CompilerGenerated]
		set
		{
			ᝈ = value;
		}
	}

	[_171B("$DIMTSZ")]
	public double? DimensioningTickSize
	{
		[CompilerGenerated]
		get
		{
			return ᝉ;
		}
		[CompilerGenerated]
		set
		{
			ᝉ = value;
		}
	}

	[_171B("$DIMTVP")]
	public double? TextVerticalPosition
	{
		[CompilerGenerated]
		get
		{
			return ᝊ;
		}
		[CompilerGenerated]
		set
		{
			ᝊ = value;
		}
	}

	[_171B("$DIMTXSTY")]
	public string DimensionTextStyle
	{
		[CompilerGenerated]
		get
		{
			return ᝋ;
		}
		[CompilerGenerated]
		set
		{
			ᝋ = value;
		}
	}

	[_171B("$DIMTXT")]
	public double? DimensionTextHeight
	{
		[CompilerGenerated]
		get
		{
			return ᝌ;
		}
		[CompilerGenerated]
		set
		{
			ᝌ = value;
		}
	}

	[_171B("$DIMTZIN")]
	public SuppressionZeroPolicy? SuppressionOfZerosForToleranceValues
	{
		[CompilerGenerated]
		get
		{
			return ᝍ;
		}
		[CompilerGenerated]
		set
		{
			ᝍ = value;
		}
	}

	[_171B("$DIMUNIT")]
	public UnitType? DimensionUnitType
	{
		[CompilerGenerated]
		get
		{
			return ᝎ;
		}
		[CompilerGenerated]
		set
		{
			ᝎ = value;
		}
	}

	[_171B("$DIMUPT")]
	public CursorControl? CursorSetting
	{
		[CompilerGenerated]
		get
		{
			return ᝏ;
		}
		[CompilerGenerated]
		set
		{
			ᝏ = value;
		}
	}

	[_171B("$DIMZIN")]
	public SuppressionZeroPolicy? SuppressionOfZerosForPrimaryUnitValues
	{
		[CompilerGenerated]
		get
		{
			return ᝐ;
		}
		[CompilerGenerated]
		set
		{
			ᝐ = value;
		}
	}

	[_171B("$DISPSILH")]
	public DisplaySilhouettePolicy? DisplaySilhoutteInGridMode
	{
		[CompilerGenerated]
		get
		{
			return ᝑ;
		}
		[CompilerGenerated]
		set
		{
			ᝑ = value;
		}
	}

	[_171B("$DRAGMODE")]
	public DraggingMode? DraggingEnabled
	{
		[CompilerGenerated]
		get
		{
			return _1752;
		}
		[CompilerGenerated]
		set
		{
			_1752 = value;
		}
	}

	[_171B("$DWGCODEPAGE")]
	public string CodePage
	{
		[CompilerGenerated]
		get
		{
			return _1753;
		}
		[CompilerGenerated]
		set
		{
			_1753 = value;
		}
	}

	[_171B("$ELEVATION")]
	public double? Elevation
	{
		[CompilerGenerated]
		get
		{
			return _1754;
		}
		[CompilerGenerated]
		set
		{
			_1754 = value;
		}
	}

	[_171B("$EXTMAX")]
	public DXFPoint DrawingExtendsUpperRight
	{
		[CompilerGenerated]
		get
		{
			return _1755;
		}
		[CompilerGenerated]
		set
		{
			_1755 = value;
		}
	}

	[_171B("$EXTMIN")]
	public DXFPoint DrawingExtendsLowerRight
	{
		[CompilerGenerated]
		get
		{
			return _1756;
		}
		[CompilerGenerated]
		set
		{
			_1756 = value;
		}
	}

	[_171B("$FILLETRAD")]
	public double? FilletRadius
	{
		[CompilerGenerated]
		get
		{
			return _1757;
		}
		[CompilerGenerated]
		set
		{
			_1757 = value;
		}
	}

	[_171B("$FILLMODE")]
	public int? FillModeIfNonZero
	{
		[CompilerGenerated]
		get
		{
			return _1758;
		}
		[CompilerGenerated]
		set
		{
			_1758 = value;
		}
	}

	[_171B("$HANDLING")]
	public int? NextAvailableHandle
	{
		[CompilerGenerated]
		get
		{
			return _1759;
		}
		[CompilerGenerated]
		set
		{
			_1759 = value;
		}
	}

	[_171B("$HANDSEED")]
	public string HandleSeed
	{
		[CompilerGenerated]
		get
		{
			return _175A;
		}
		[CompilerGenerated]
		set
		{
			_175A = value;
		}
	}

	[_171B("$INSBASE")]
	public DXFPoint InsertionBase
	{
		[CompilerGenerated]
		get
		{
			return _175B;
		}
		[CompilerGenerated]
		set
		{
			_175B = value;
		}
	}

	[_171B("$LIMCHECK")]
	public int? CheckLimitsIfNonZero
	{
		[CompilerGenerated]
		get
		{
			return _175C;
		}
		[CompilerGenerated]
		set
		{
			_175C = value;
		}
	}

	[_171B("$LIMMAX")]
	public DXFPoint LimitsUpperRight
	{
		[CompilerGenerated]
		get
		{
			return _175D;
		}
		[CompilerGenerated]
		set
		{
			_175D = value;
		}
	}

	[_171B("$LIMMIN")]
	public DXFPoint LimitsLowerLeft
	{
		[CompilerGenerated]
		get
		{
			return _175E;
		}
		[CompilerGenerated]
		set
		{
			_175E = value;
		}
	}

	[_171B("$LTSCALE")]
	public double? LineTypeScale
	{
		[CompilerGenerated]
		get
		{
			return _175F;
		}
		[CompilerGenerated]
		set
		{
			_175F = value;
		}
	}

	[_171B("$LUNITS")]
	public int? UnitsForCoordinatesAndDistances
	{
		[CompilerGenerated]
		get
		{
			return ᝠ;
		}
		[CompilerGenerated]
		set
		{
			ᝠ = value;
		}
	}

	[_171B("$LUPREC")]
	public int? UnitPrecisionForCoordinatesAndDistances
	{
		[CompilerGenerated]
		get
		{
			return ᝡ;
		}
		[CompilerGenerated]
		set
		{
			ᝡ = value;
		}
	}

	[_171B("$MAXACTVP")]
	public int MaximumNumberOfViewPorts
	{
		[CompilerGenerated]
		get
		{
			return ᝢ;
		}
		[CompilerGenerated]
		set
		{
			ᝢ = value;
		}
	}

	[_171B("$MEASUREMENT")]
	public DrawingUnits? MeasurementUnits
	{
		[CompilerGenerated]
		get
		{
			return ᝣ;
		}
		[CompilerGenerated]
		set
		{
			ᝣ = value;
		}
	}

	[_171B("$MENU")]
	public string MenuFileName
	{
		[CompilerGenerated]
		get
		{
			return ᝤ;
		}
		[CompilerGenerated]
		set
		{
			ᝤ = value;
		}
	}

	[_171B("$MIRRTEXT")]
	public int? MirrorTextIfNonZero
	{
		[CompilerGenerated]
		get
		{
			return ᝥ;
		}
		[CompilerGenerated]
		set
		{
			ᝥ = value;
		}
	}

	[_171B("$ORTHOMODE")]
	public int? OrthogonalModeOnIfNonZero
	{
		[CompilerGenerated]
		get
		{
			return ᝦ;
		}
		[CompilerGenerated]
		set
		{
			ᝦ = value;
		}
	}

	[_171B("$OSMODE")]
	public int? RunningObjectSnapModes
	{
		[CompilerGenerated]
		get
		{
			return ᝧ;
		}
		[CompilerGenerated]
		set
		{
			ᝧ = value;
		}
	}

	[_171B("$PDMODE")]
	public int? PointDisplayMode
	{
		[CompilerGenerated]
		get
		{
			return ᝨ;
		}
		[CompilerGenerated]
		set
		{
			ᝨ = value;
		}
	}

	[_171B("$PDSIZE")]
	public double? PointDisplaySize
	{
		[CompilerGenerated]
		get
		{
			return ᝩ;
		}
		[CompilerGenerated]
		set
		{
			ᝩ = value;
		}
	}

	[_171B("$PELEVATION")]
	public double? PaperElevation
	{
		[CompilerGenerated]
		get
		{
			return ᝪ;
		}
		[CompilerGenerated]
		set
		{
			ᝪ = value;
		}
	}

	[_171B("$PEXTMAX")]
	public DXFPoint PaperExtensionUpperRight
	{
		[CompilerGenerated]
		get
		{
			return ᝫ;
		}
		[CompilerGenerated]
		set
		{
			ᝫ = value;
		}
	}

	[_171B("$PEXTMIN")]
	public DXFPoint PaperExtensionLowerLeft
	{
		[CompilerGenerated]
		get
		{
			return ᝬ;
		}
		[CompilerGenerated]
		set
		{
			ᝬ = value;
		}
	}

	[_171B("$PICKSTYLE")]
	public SelectionPolicy? SelectionBehaviour
	{
		[CompilerGenerated]
		get
		{
			return _176D;
		}
		[CompilerGenerated]
		set
		{
			_176D = value;
		}
	}

	[_171B("$PINSBASE")]
	public DXFPoint PaperSpaceInsertionBase
	{
		[CompilerGenerated]
		get
		{
			return ᝮ;
		}
		[CompilerGenerated]
		set
		{
			ᝮ = value;
		}
	}

	[_171B("$PLIMCHECK")]
	public int? PaperSpaceLimitCheckingIfNonZero
	{
		[CompilerGenerated]
		get
		{
			return ᝯ;
		}
		[CompilerGenerated]
		set
		{
			ᝯ = value;
		}
	}

	[_171B("$PLIMMAX")]
	public DXFPoint PaperSpaceUpperRightLimit
	{
		[CompilerGenerated]
		get
		{
			return ᝰ;
		}
		[CompilerGenerated]
		set
		{
			ᝰ = value;
		}
	}

	[_171B("$PLIMMIN")]
	public DXFPoint PaperSpaceLowerLeftLimit
	{
		[CompilerGenerated]
		get
		{
			return _1771;
		}
		[CompilerGenerated]
		set
		{
			_1771 = value;
		}
	}

	[_171B("$PLINEGEN")]
	public PolyLineGeneration? PolyLineBehaviour
	{
		[CompilerGenerated]
		get
		{
			return _1772;
		}
		[CompilerGenerated]
		set
		{
			_1772 = value;
		}
	}

	[_171B("$PLINEWID")]
	public double? PolyLineWidth
	{
		[CompilerGenerated]
		get
		{
			return _1773;
		}
		[CompilerGenerated]
		set
		{
			_1773 = value;
		}
	}

	[_171B("$PROXYGRAPHICS")]
	public int? ProxyGraphics
	{
		[CompilerGenerated]
		get
		{
			return _1774;
		}
		[CompilerGenerated]
		set
		{
			_1774 = value;
		}
	}

	[_171B("$PSLTSCALE")]
	public LinetypeScaling? PaperSpaceLinetypeScaling
	{
		[CompilerGenerated]
		get
		{
			return _1775;
		}
		[CompilerGenerated]
		set
		{
			_1775 = value;
		}
	}

	[_171B("$PUCSNAME")]
	public string PaperSpaceUCSName
	{
		[CompilerGenerated]
		get
		{
			return _1776;
		}
		[CompilerGenerated]
		set
		{
			_1776 = value;
		}
	}

	[_171B("$PUCSORG")]
	public DXFPoint PaperSpaceUCSOrigin
	{
		[CompilerGenerated]
		get
		{
			return _1777;
		}
		[CompilerGenerated]
		set
		{
			_1777 = value;
		}
	}

	[_171B("$PUCSXDIR")]
	public DXFPoint PaperSpaceUCSXAxis
	{
		[CompilerGenerated]
		get
		{
			return _1778;
		}
		[CompilerGenerated]
		set
		{
			_1778 = value;
		}
	}

	[_171B("$PUCSYDIR")]
	public DXFPoint PaperSpaceUCSYAxis
	{
		[CompilerGenerated]
		get
		{
			return _1779;
		}
		[CompilerGenerated]
		set
		{
			_1779 = value;
		}
	}

	[_171B("$QTEXTMODE")]
	public int? QuickTextModeIfNonZero
	{
		[CompilerGenerated]
		get
		{
			return _177A;
		}
		[CompilerGenerated]
		set
		{
			_177A = value;
		}
	}

	[_171B("$REGENMODE")]
	public int? RegenAutoIfNonZero
	{
		[CompilerGenerated]
		get
		{
			return _177B;
		}
		[CompilerGenerated]
		set
		{
			_177B = value;
		}
	}

	[_171B("$SHADEDGE")]
	public ShadingOptions? ShadingSettings
	{
		[CompilerGenerated]
		get
		{
			return _177C;
		}
		[CompilerGenerated]
		set
		{
			_177C = value;
		}
	}

	[_171B("$SHADEDIF")]
	public int? ShadingAmbientLight
	{
		[CompilerGenerated]
		get
		{
			return _177D;
		}
		[CompilerGenerated]
		set
		{
			_177D = value;
		}
	}

	[_171B("$SKETCHINC")]
	public double SketchRecordIncrement
	{
		[CompilerGenerated]
		get
		{
			return _177E;
		}
		[CompilerGenerated]
		set
		{
			_177E = value;
		}
	}

	[_171B("$SKPOLY")]
	public int? SketchLinesIfZeroPolylinesIfOne
	{
		[CompilerGenerated]
		get
		{
			return _177F;
		}
		[CompilerGenerated]
		set
		{
			_177F = value;
		}
	}

	[_171B("$SPLFRAME")]
	public int? DrawSplineControlPolygonIfOne
	{
		[CompilerGenerated]
		get
		{
			return ក;
		}
		[CompilerGenerated]
		set
		{
			ក = value;
		}
	}

	[_171B("$SPLINESEGS")]
	public int? NumberOfLineSegmentsPerSplinePatch
	{
		[CompilerGenerated]
		get
		{
			return ខ;
		}
		[CompilerGenerated]
		set
		{
			ខ = value;
		}
	}

	[_171B("$SPLINETYPE")]
	public int? SplineTypeForPEDITSpline
	{
		[CompilerGenerated]
		get
		{
			return គ;
		}
		[CompilerGenerated]
		set
		{
			គ = value;
		}
	}

	[_171B("$SURFTAB1")]
	public int? NumberOfMeshTabulationsInFirstDirection
	{
		[CompilerGenerated]
		get
		{
			return ឃ;
		}
		[CompilerGenerated]
		set
		{
			ឃ = value;
		}
	}

	[_171B("$SURFTAB2")]
	public int? NumberOfMeshTabulationsInSecondDirection
	{
		[CompilerGenerated]
		get
		{
			return ង;
		}
		[CompilerGenerated]
		set
		{
			ង = value;
		}
	}

	[_171B("$SURFTYPE")]
	public int? SurfaceTypeForPEDITSmooth
	{
		[CompilerGenerated]
		get
		{
			return ច;
		}
		[CompilerGenerated]
		set
		{
			ច = value;
		}
	}

	[_171B("$SURFU")]
	public int? SurfaceDensityForPEDITSmoothInM
	{
		[CompilerGenerated]
		get
		{
			return ឆ;
		}
		[CompilerGenerated]
		set
		{
			ឆ = value;
		}
	}

	[_171B("$SURFV")]
	public int? SurfaceDensityForPEDITSmoothInN
	{
		[CompilerGenerated]
		get
		{
			return ជ;
		}
		[CompilerGenerated]
		set
		{
			ជ = value;
		}
	}

	[_171B("$TDCREATE")]
	public double? CreationDate
	{
		[CompilerGenerated]
		get
		{
			return ឈ;
		}
		[CompilerGenerated]
		set
		{
			ឈ = value;
		}
	}

	[_171B("$TDINDWG")]
	public double? TotalEditingTime
	{
		[CompilerGenerated]
		get
		{
			return ញ;
		}
		[CompilerGenerated]
		set
		{
			ញ = value;
		}
	}

	[_171B("$TDUPDATE")]
	public double? UpdateDate
	{
		[CompilerGenerated]
		get
		{
			return ដ;
		}
		[CompilerGenerated]
		set
		{
			ដ = value;
		}
	}

	[_171B("$TDUSRTIMER")]
	public double? UserElapsedTimer
	{
		[CompilerGenerated]
		get
		{
			return ឋ;
		}
		[CompilerGenerated]
		set
		{
			ឋ = value;
		}
	}

	[_171B("$TEXTSIZE")]
	public double? DefaultTextSize
	{
		[CompilerGenerated]
		get
		{
			return ឌ;
		}
		[CompilerGenerated]
		set
		{
			ឌ = value;
		}
	}

	[_171B("$TEXTSTYLE")]
	public string DefaultTextStyle
	{
		[CompilerGenerated]
		get
		{
			return ឍ;
		}
		[CompilerGenerated]
		set
		{
			ឍ = value;
		}
	}

	[_171B("$THICKNESS")]
	public double? Thickness
	{
		[CompilerGenerated]
		get
		{
			return ណ;
		}
		[CompilerGenerated]
		set
		{
			ណ = value;
		}
	}

	[_171B("$TILEMODE")]
	public int? ReleaseCompatibilityTileModeIfOne
	{
		[CompilerGenerated]
		get
		{
			return ត;
		}
		[CompilerGenerated]
		set
		{
			ត = value;
		}
	}

	[_171B("$TRACEWID")]
	public double? TraceWidth
	{
		[CompilerGenerated]
		get
		{
			return ថ;
		}
		[CompilerGenerated]
		set
		{
			ថ = value;
		}
	}

	[_171B("$TREEDEPTH")]
	public int? MaximumDepthOfSpatialIndex
	{
		[CompilerGenerated]
		get
		{
			return ទ;
		}
		[CompilerGenerated]
		set
		{
			ទ = value;
		}
	}

	[_171B("$UCSNAME")]
	public string UCSName
	{
		[CompilerGenerated]
		get
		{
			return ធ;
		}
		[CompilerGenerated]
		set
		{
			ធ = value;
		}
	}

	[_171B("$UCSORG")]
	public DXFPoint UCSOrigin
	{
		[CompilerGenerated]
		get
		{
			return ន;
		}
		[CompilerGenerated]
		set
		{
			ន = value;
		}
	}

	[_171B("$UCSXDIR")]
	public DXFPoint UCSXAxis
	{
		[CompilerGenerated]
		get
		{
			return ប;
		}
		[CompilerGenerated]
		set
		{
			ប = value;
		}
	}

	[_171B("$UCSYDIR")]
	public DXFPoint UCSYAxis
	{
		[CompilerGenerated]
		get
		{
			return ផ;
		}
		[CompilerGenerated]
		set
		{
			ផ = value;
		}
	}

	[_171B("$UNITMODE")]
	public int? UnitMode
	{
		[CompilerGenerated]
		get
		{
			return ព;
		}
		[CompilerGenerated]
		set
		{
			ព = value;
		}
	}

	[_171B("$USERI1")]
	public int? UserInt1
	{
		[CompilerGenerated]
		get
		{
			return ភ;
		}
		[CompilerGenerated]
		set
		{
			ភ = value;
		}
	}

	[_171B("$USERI2")]
	public int? UserInt2
	{
		[CompilerGenerated]
		get
		{
			return ម;
		}
		[CompilerGenerated]
		set
		{
			ម = value;
		}
	}

	[_171B("$USERI3")]
	public int? UserInt3
	{
		[CompilerGenerated]
		get
		{
			return យ;
		}
		[CompilerGenerated]
		set
		{
			យ = value;
		}
	}

	[_171B("$USERI4")]
	public int? UserInt4
	{
		[CompilerGenerated]
		get
		{
			return រ;
		}
		[CompilerGenerated]
		set
		{
			រ = value;
		}
	}

	[_171B("$USERI5")]
	public int? UserInt5
	{
		[CompilerGenerated]
		get
		{
			return ល;
		}
		[CompilerGenerated]
		set
		{
			ល = value;
		}
	}

	[_171B("$USERR1")]
	public double? UserReal1
	{
		[CompilerGenerated]
		get
		{
			return វ;
		}
		[CompilerGenerated]
		set
		{
			វ = value;
		}
	}

	[_171B("$USERR2")]
	public double? UserReal2
	{
		[CompilerGenerated]
		get
		{
			return ឝ;
		}
		[CompilerGenerated]
		set
		{
			ឝ = value;
		}
	}

	[_171B("$USERR3")]
	public double? UserReal3
	{
		[CompilerGenerated]
		get
		{
			return ឞ;
		}
		[CompilerGenerated]
		set
		{
			ឞ = value;
		}
	}

	[_171B("$USERR4")]
	public double? UserReal4
	{
		[CompilerGenerated]
		get
		{
			return ស;
		}
		[CompilerGenerated]
		set
		{
			ស = value;
		}
	}

	[_171B("$USERR5")]
	public double? UserReal5
	{
		[CompilerGenerated]
		get
		{
			return ហ;
		}
		[CompilerGenerated]
		set
		{
			ហ = value;
		}
	}

	[_171B("$USRTIMER")]
	public int? UserTimerEnabledIfOne
	{
		[CompilerGenerated]
		get
		{
			return ឡ;
		}
		[CompilerGenerated]
		set
		{
			ឡ = value;
		}
	}

	[_171B("$VISRETAIN")]
	public int? RetainVisibleXRefDependendVisibilitySettingsIfOne
	{
		[CompilerGenerated]
		get
		{
			return អ;
		}
		[CompilerGenerated]
		set
		{
			អ = value;
		}
	}

	[_171B("$WORLDVIEW")]
	public int? SetUCSToWCSDuringVIEWIfOne
	{
		[CompilerGenerated]
		get
		{
			return ឣ;
		}
		[CompilerGenerated]
		set
		{
			ឣ = value;
		}
	}
}
