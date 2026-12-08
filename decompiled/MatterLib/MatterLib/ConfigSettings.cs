using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using ClipperLib;

namespace MatterLib;

public class ConfigSettings
{
	private static List<PropertyInfo> m_ᜀ;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private bool ᜁ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private bool ᜂ;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private string ᜃ;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private string ᜄ;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private double ᜅ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private bool ᜆ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int ᜇ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int ᜈ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int ᜉ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private bool ᜊ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private bool ᜋ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private string ᜌ;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private bool ᜍ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double ᜎ;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private double ᜏ;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private double ᜐ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double ᜑ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int _1712;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private SEAM_PLACEMENT _1713;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private int _1714;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int _1715;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int _1716;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int _1717;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int _1718;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double _1719;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private double _171A;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private bool _171B;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double _171C;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private double _171D;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private int _171E;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double ᜟ;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private int ᜠ;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private bool ᜡ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double ᜢ;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private double ᜣ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int ᜤ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double ᜥ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private INFILL_TYPE ᜦ;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private int ᜧ;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private int ᜨ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int ᜩ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private string ᜪ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double ᜫ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private bool ᜬ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double ᜭ;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private int ᜮ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int ᜯ;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private double ᜰ;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private double ᜱ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int _1732;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private int _1733;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private int _1734;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private int _1735;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int _1736;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private int _1737;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private int _1738;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private bool _1739;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double _173A;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private bool _173B;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int _173C;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double _173D;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double _173E;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private double _173F;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private int ᝀ;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private int ᝁ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int ᝂ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int ᝃ;

	private int ᝄ;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private double ᝅ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double ᝆ;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private int ᝇ;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private double ᝈ;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private bool ᝉ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double ᝊ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int ᝋ;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private string ᝌ;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private double ᝍ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int ᝎ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double ᝏ;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private int ᝐ;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private int ᝑ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double _1752;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int _1753;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int _1754;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int _1755;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private bool _1756;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private bool _1757;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double _1758;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double _1759;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private SUPPORT_TYPE _175A;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double _175B;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double _175C;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private int _175D;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private double _175E;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private double _175F;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double ᝠ;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private bool ᝡ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double ᝢ;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private double ᝣ;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private double ᝤ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double ᝥ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double ᝦ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double ᝧ;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private double ᝨ;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private double ᝩ;

	[SettingDescription("Avoid crossing any of the perimeters of a shape while printing its parts.")]
	public bool AvoidCrossingPerimeters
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

	public bool MonotonicSolidInfill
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

	public string BooleanOperations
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

	public string AdditionalArgsToProcess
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

	[SettingDescription("This is the speed to print the bottom layers infill, mm/s.")]
	public double BottomInfillSpeed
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

	public bool BridgeOverInfill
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

	[SettingDescription("The speed to run the fan during bridging.")]
	public int BridgeFanSpeedPercent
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

	[SettingDescription("mm/s.")]
	public int BridgeSpeed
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

	[SettingDescription("mm/s")]
	public int AirGapSpeed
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

	[SettingDescription("This will cause the z height to raise continuously while on the outer perimeter.")]
	public bool ContinuousSpiralOuterPerimeter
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

	[SettingDescription("mm.")]
	public bool EnableRaft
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

	public string EndCode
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

	[SettingDescription("Detect and output walls than are less than the nozzle diameter. Output width will be nozzle diameter.")]
	public bool ExpandThinWalls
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

	public double FuzzyThickness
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

	public long FuzzyThickness_um => (long)(FuzzyThickness * 1000.0);

	public double FuzzyFrequency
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

	public long FuzzyFrequency_um => (long)(FuzzyFrequency * 1000.0);

	[SettingDescription("Lets you adjust how much material to extrude.")]
	public double ExtrusionMultiplier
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

	[SettingDescription("The width of the line to extrude.")]
	public double ExtrusionWidth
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

	public int ExtruderCount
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

	public long ExtrusionWidth_um => (long)(ExtrusionWidth * 1000.0);

	public SEAM_PLACEMENT SeamPlacement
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

	[SettingDescription("The min fan speed based on layer time.")]
	public int FanSpeedMinPercent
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

	[SettingDescription("The min fan speed allowed regardless of layer time.")]
	public int FanSpeedMinPercentAbsolute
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

	public int MinFanSpeedLayerTime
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

	public int FanSpeedMaxPercent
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

	public int MaxFanSpeedLayerTime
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

	public long CoastAtEndDistance_um => (long)(CoastAtEndDistance * 1000.0);

	public double CoastAtEndDistance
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

	[SettingDescription("The width of the filament being fed into the extruder, in millimeters.")]
	public double FilamentDiameter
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

	public long FilamentDiameter_um => (long)(FilamentDiameter * 1000.0);

	[SettingDescription("If set thin gaps between perimeter lines will be filled.")]
	public bool FillThinGaps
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

	[SettingDescription("The width of the line to extrude for the first layer.")]
	public double FirstLayerExtrusionWidth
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

	public long FirstLayerExtrusionWidth_um => (long)(FirstLayerExtrusionWidth * 1000.0);

	[SettingDescription("This is the speed to print everything on the first layer, mm/s.")]
	public double FirstLayerSpeed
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

	public int NumberOfFirstLayers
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

	[SettingDescription("The height of the first layer to print, in millimeters.")]
	public double FirstLayerThickness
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

	public long FirstLayerThickness_um => (long)(FirstLayerThickness * 1000.0);

	[SettingDescription("The fan will be force to stay off below this layer.")]
	public int FirstLayerToAllowFan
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

	[SettingDescription("If True, an external perimeter will be created around each support island.")]
	public bool GenerateSupportPerimeter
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

	[SettingDescription("The amount the infill extends into the perimeter in millimeters.")]
	public double InfillExtendIntoPerimeter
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

	public long InfillExtendIntoPerimeter_um => (long)(InfillExtendIntoPerimeter * 1000.0);

	[SettingDescription("The percent of filled space to open space while infilling.")]
	public double InfillPercent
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

	[SettingDescription("mm/s.")]
	public int InfillSpeed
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

	[SettingDescription("The starting angle that infill lines will be drawn at (angle in x y).")]
	public double InfillStartingAngle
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

	public INFILL_TYPE InfillType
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

	[SettingDescription("The speed of all perimeters but the outside one. mm/s.")]
	public int InsidePerimetersSpeed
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

	public int PerimeterAcceleration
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

	public int DefaultAcceleration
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

	public string LayerChangeCode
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

	public double LayerThickness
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

	public long LayerThickness_um => (long)(LayerThickness * 1000.0);

	public bool MergeOverlappingLines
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

	[SettingDescription("mm.")]
	public double MinimumExtrusionBeforeRetraction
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

	public int MinimumLayerTimeSeconds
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

	[SettingDescription("The minimum speed that the extruder is allowed to move while printing. mm/s.")]
	public int MinimumPrintingSpeed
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

	[SettingDescription("The minimum travel distance that will require a retraction")]
	public double MinimumTravelToCauseRetraction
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

	public double MinimumTravelToCauseAvoidRetraction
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

	public long MinimumTravelToCauseRetraction_um
	{
		get
		{
			long result = default;
			while (true)
			{
				bool avoidCrossingPerimeters = AvoidCrossingPerimeters;
				if (true)
				{
				}
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 3:
						if (avoidCrossingPerimeters)
						{
							num = 0;
							continue;
						}
						result = (long)(MinimumTravelToCauseRetraction * 1000.0);
						num = 2;
						continue;
					case 0:
						result = (long)(MinimumTravelToCauseAvoidRetraction * 1000.0);
						num = 1;
						continue;
					case 1:
					case 2:
						return result;
					}
					break;
				}
			}
		}
	}

	public int MultiExtruderOverlapPercent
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

	public int NumberOfBottomLayers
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

	[SettingDescription("The number of loops to draw around islands.")]
	public int NumberOfBrimLoops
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

	public int NumberOfPerimeters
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

	[SettingDescription("The number of loops to draw around the convex hull")]
	public int NumberOfSkirtLoops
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

	public int NumberOfBrimLayers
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

	public int NumberOfTopLayers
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

	[SettingDescription("Output only the first layer of the print.")]
	public bool outputOnlyFirstLayer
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

	public long OutsideExtrusionWidth_um => (long)(OutsidePerimeterExtrusionWidth * 1000.0);

	[SettingDescription("The extrusion width of all outside perimeters")]
	public double OutsidePerimeterExtrusionWidth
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

	[SettingDescription("Print the outside perimeter before the inside ones. This can help with accuracy.")]
	public bool OutsidePerimetersFirst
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

	[SettingDescription("The speed of the first perimeter. mm/s.")]
	public int OutsidePerimeterSpeed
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

	[SettingDescription("The ratio that the end of a perimeter will overlap the start in nozzle diameters.")]
	public double PerimeterStartEndOverlapRatio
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

	public double RaftAirGap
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

	public long RaftAirGap_um => (long)(RaftAirGap * 1000.0);

	public long RaftBaseExtrusionWidth_um => ExtrusionWidth_um * 3;

	public long RaftBaseLineSpacing_um => ExtrusionWidth_um * 4;

	public long RaftBaseThickness_um => ExtrusionWidth_um * 300 / 400;

	public double RaftExtraDistanceAroundPart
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

	public long RaftExtraDistanceAroundPart_um => (long)(RaftExtraDistanceAroundPart * 1000.0);

	public int RaftExtruder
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

	public int BrimExtruder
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

	public long RaftInterfaceExtrusionWidth_um => ExtrusionWidth_um * 350 / 400;

	public long RaftInterfaceLineSpacing_um => ExtrusionWidth_um * 1000 / 400;

	public long RaftInterfaceThicknes_um => ExtrusionWidth_um * 250 / 400;

	public int RaftPrintSpeed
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

	public long RaftSurfaceExtrusionWidth_um => ExtrusionWidth_um * 400 / 400;

	public int RaftSurfaceLayers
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

	public long RaftSurfaceLineSpacing_um => ExtrusionWidth_um * 400 / 400;

	public int RaftSurfacePrintSpeed
	{
		get
		{
			int raftPrintSpeed = default;
			while (true)
			{
				bool flag = ᝄ == 0;
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 3:
						if (flag)
						{
							num = 0;
							continue;
						}
						raftPrintSpeed = ᝄ;
						num = 1;
						continue;
					case 0:
						raftPrintSpeed = RaftPrintSpeed;
						if (true)
						{
						}
						num = 2;
						continue;
					case 1:
					case 2:
						return raftPrintSpeed;
					}
					break;
				}
			}
		}
		set
		{
			ᝄ = value;
		}
	}

	public long RaftSurfaceThickness_um => ExtrusionWidth_um * 250 / 400;

	public double RetractionOnExtruderSwitch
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

	public double RetractionOnTravel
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

	[SettingDescription("mm/s.")]
	public int RetractionSpeed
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

	[SettingDescription("The amount to move the extruder up in z after retracting (before a move). mm.")]
	public double RetractionZHop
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

	public bool RetractWhenChangingIslands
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

	public long SkirtDistance_um => (long)(SkirtDistanceFromObject * 1000.0);

	[SettingDescription("How far from objects the first skirt loop should be, in millimeters.")]
	public double SkirtDistanceFromObject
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

	[SettingDescription("The minimum length of the skirt line, in millimeters.")]
	public int SkirtMinLength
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

	public long SkirtMinLength_um => SkirtMinLength * 1000;

	public string StartCode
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

	public double SupportAirGap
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

	public long SupportAirGap_um => (long)(SupportAirGap * 1000.0);

	public int SupportExtruder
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

	[SettingDescription("The starting angle that the support lines will be drawn at (similar to infill start angle).")]
	public double SupportInfillStartingAngle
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

	public int SupportInterfaceExtruder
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

	public int SupportInterfaceLayers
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

	public double SupportLineSpacing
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

	public long SupportLineSpacing_um => (long)(SupportLineSpacing * 1000.0);

	[SettingDescription("mm/s.")]
	public int SupportMaterialSpeed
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

	public int InterfaceLayerSpeed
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

	[SettingDescription("The number of layers to skip in z. The gap between the support and the model.")]
	public int SupportNumberOfLayersToSkipInZ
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

	[SettingDescription("If True, support will be generated from the bed. If false no support will be generated at all.")]
	public bool GenerateSupport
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

	[SettingDescription("If True, support will be generated within the part as well as from the bed.")]
	public bool GenerateInternalSupport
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

	public long SupportGrabDistance_um => (long)(SupportGrabDistance * 1000.0);

	[SettingDescription("The amount automatic support is expanded so that it is easy to grab.")]
	public double SupportGrabDistance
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

	[SettingDescription("The percent of support to generate.")]
	public double SupportPercent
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

	public SUPPORT_TYPE SupportType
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

	public long SupportXYDistance_um => (long)(SupportXYDistanceFromObject * 1000.0);

	[SettingDescription("The closest xy distance that support will be to the object. mm/s.")]
	public double SupportXYDistanceFromObject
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

	[SettingDescription("This is the speed to print the top layer infill, mm/s.")]
	public double TopInfillSpeed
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

	[SettingDescription("The speed to move when not extruding material. mm/s.")]
	public int TravelSpeed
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

	[SettingDescription("The amount of extra extrusion to do when unretracting (resume printing after retraction).")]
	public double UnretractExtraExtrusion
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

	public double RetractRestartExtraTimeToApply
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

	public double UnretractExtraOnExtruderSwitch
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

	public bool ResetLongExtrusion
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

	[SettingDescription("If greater than 0 this creates an outline around shapes so the extrude will be wiped when entering.")]
	public double WipeShieldDistanceFromObject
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

	public long WipeShieldDistanceFromShapes_um => (long)(WipeShieldDistanceFromObject * 1000.0);

	public double WipeTowerPerimetersPerExtruder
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

	[SettingDescription("Unlike the wipe shield this is a square of size*size in the lower left corner for wiping during extruder changing.")]
	public double WipeTowerSize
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

	public long WipeTowerSize_um => (long)(WipeTowerSize * 1000.0);

	public double MaxAcceleration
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

	public double MaxVelocity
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

	public double JerkVelocity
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

	public double PrintTimeEstimateMultiplier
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

	public double AvoidCrossingMaxRatio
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

	public long TreatAsBridge_um => ExtrusionWidth_um * 30;

	public ConfigSettings()
	{
		int a_ = 5;
		ᜃ = "";
		ᜄ = "";
		ᜍ = false;
		ᜎ = 0.2;
		ᜏ = 0.5;
		_1712 = 1;
		_1715 = 0;
		_171B = false;
		ᜥ = 45.0;
		ᜧ = 50;
		ᜨ = 0;
		ᜩ = 0;
		ᜪ = Vector3FloatEx.b("\uefd3\uf6d5铗鯙藛鯝닟\ud8e1뿣諥觧鏩觫鳭꿯鳱至鯵ꗷ", a_);
		ᜬ = true;
		ᜰ = 10.0;
		ᜱ = 10.0;
		_1735 = 2;
		_1737 = 1;
		_173D = 1.0;
		ᝃ = 2;
		ᝄ = 0;
		_1756 = false;
		_1757 = false;
		_1758 = 1.0;
		_1759 = 50.0;
		_175E = 0.0;
		_175F = 0.0;
		ᝣ = 6.0;
		ᝨ = 1.0;
		ᝩ = 2.0;
		base._002Ector();
		SetToDefault();
	}

	public int GetNumberOfPerimeters()
	{
		int result = default;
		while (true)
		{
			bool continuousSpiralOuterPerimeter = ContinuousSpiralOuterPerimeter;
			if (true)
			{
			}
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (continuousSpiralOuterPerimeter)
					{
						num = 0;
						continue;
					}
					result = NumberOfPerimeters;
					num = 2;
					continue;
				case 0:
					result = 1;
					num = 1;
					continue;
				case 1:
				case 2:
					return result;
				}
				break;
			}
		}
	}

	private bool ᜀ(PropertyInfo A_0)
	{
		int a_ = 14;
		switch (0)
		{
		}
		bool flag = default;
		bool result = default;
		while (true)
		{
			string name = A_0.Name;
			MethodInfo[] accessors = A_0.GetAccessors();
			MethodInfo[] array = accessors;
			int num = 0;
			int num2 = 4;
			while (true)
			{
				switch (num2)
				{
				case 1:
				case 4:
					num2 = 0;
					continue;
				case 0:
				{
					if (num >= array.Length)
					{
						num2 = 3;
						continue;
					}
					MethodInfo methodInfo = array[num];
					flag = methodInfo.Name.Contains(Vector3FloatEx.b("껜뫞闠볢", a_));
					num2 = 7;
					continue;
				}
				case 7:
					if (!flag)
					{
						num++;
						num2 = 1;
					}
					else
					{
						num2 = 2;
					}
					continue;
				case 3:
					result = false;
					num2 = 5;
					continue;
				case 5:
					if (1 == 0)
					{
					}
					goto case 6;
				case 2:
					result = true;
					num2 = 6;
					continue;
				case 6:
					return result;
				}
				break;
			}
		}
	}

	public void DumpSettings(string fileName)
	{
		int a_ = 15;
		switch (0)
		{
		}
		string text2 = default;
		uint num3 = default;
		bool flag = default;
		string text = default;
		string name = default;
		string text3 = default;
		bool flag5 = default;
		IntPoint thisPoint = default;
		bool flag2 = default;
		int num5 = default;
		object value = default;
		SettingDescription settingDescription = default;
		int num4 = default;
		IntPoint[] array2 = default;
		bool flag4 = default;
		Attribute[] customAttributes = default;
		PropertyInfo propertyInfo = default;
		bool flag3 = default;
		while (true)
		{
			List<string> list = new List<string>();
			PropertyInfo[] properties = GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public);
			int num = 0;
			int num2 = 136;
			while (true)
			{
				switch (num2)
				{
				case 10:
					if (!(text2 == Vector3FloatEx.b("賝ꗟ닡ꗣ꿥뫧뗩ꏫ믭ꓯ뻱뷳룵뷷꧹", a_)))
					{
						num2 = 21;
						continue;
					}
					goto IL_0f84;
				case 66:
					if (!(text2 == Vector3FloatEx.b("飝귟菡郣铥臧鋩\udfeb雭쏯", a_)))
					{
						num2 = 112;
						continue;
					}
					goto IL_05ec;
				case 102:
					num2 = 114;
					continue;
				case 114:
					num2 = ((num3 == 1615808600) ? 75 : 138);
					continue;
				case 13:
					num2 = 139;
					continue;
				case 4:
					num2 = 103;
					continue;
				case 103:
					num2 = ((num3 == 900123620) ? 15 : 122);
					continue;
				case 75:
					if (!(text2 == Vector3FloatEx.b("距铟郡跣裥迧", a_)))
					{
						num2 = 14;
						continue;
					}
					flag = text != "";
					num2 = 7;
					continue;
				case 12:
					list.Add(Vector3FloatEx.b("ꗝ탟鿡\ud9e3鷥\ud9e7韩뇫闭싯迱", a_).FormatWith(name, text3, text));
					num2 = 87;
					continue;
				case 112:
					num2 = 9;
					continue;
				case 58:
					num2 = 24;
					continue;
				case 18:
					if (flag5)
					{
						num2 = 124;
						continue;
					}
					goto case 25;
				case 1:
				case 33:
				case 34:
				case 63:
				case 87:
				case 94:
					num2 = 76;
					continue;
				case 108:
					num2 = 133;
					continue;
				case 80:
					num2 = ((num3 > 1790808172) ? 6 : 102);
					continue;
				case 65:
					num2 = ((num3 != 1013376492) ? 31 : 0);
					continue;
				case 6:
					num2 = ((num3 == 1879034045) ? 119 : 35);
					continue;
				case 25:
					text3 += thisPoint.OutputInMm();
					flag2 = false;
					num5++;
					num2 = 82;
					continue;
				case 0:
					if (!(text2 == Vector3FloatEx.b("韝껟ꓡ귣ꫥꓧ뗩룫럭ꃯ럱", a_)))
					{
						num2 = 61;
						continue;
					}
					goto IL_0f84;
				case 99:
					num2 = ((num3 > 2916687773u) ? 118 : 73);
					continue;
				case 73:
					num2 = 91;
					continue;
				case 91:
					num2 = ((num3 == 2711245919u) ? 116 : 43);
					continue;
				case 126:
					if (!(text2 == Vector3FloatEx.b("髝迟韡蛣諥跧뫩菫蟭黯蛱", a_)))
					{
						num2 = 11;
						continue;
					}
					list.Add(Vector3FloatEx.b("ꗝ탟鿡\ud9e3뷥鏧\udbe9釫십误샱觳꯵菷짹臻", a_).FormatWith(name, ((DoublePoint)value).X, ((DoublePoint)value).Y, text));
					num2 = 63;
					continue;
				case 44:
					num2 = 67;
					continue;
				case 138:
					num2 = 135;
					continue;
				case 131:
					num2 = 101;
					continue;
				case 101:
					num2 = ((num3 > 2137120905) ? 47 : 130);
					continue;
				case 120:
					num2 = 90;
					continue;
				case 90:
					num2 = ((num3 != 1880373534) ? 55 : 126);
					continue;
				case 35:
					num2 = 120;
					continue;
				case 46:
					num2 = 64;
					continue;
				case 121:
					text = Vector3FloatEx.b("ﻝ쏟싡鿣훥闧", a_).FormatWith(settingDescription.Description);
					num2 = 16;
					continue;
				case 28:
					if (!(text2 == Vector3FloatEx.b("韝軟雡틣틥", a_)))
					{
						num2 = 38;
						continue;
					}
					goto IL_05ec;
				case 47:
					num2 = ((num3 == 2386971688u) ? 85 : 83);
					continue;
				case 137:
					num2 = 98;
					continue;
				case 60:
					num2 = 113;
					continue;
				case 113:
					num2 = ((num3 == 2677114448u) ? 57 : 36);
					continue;
				case 124:
					text3 += Vector3FloatEx.b("\uf2dd", a_);
					num2 = 25;
					continue;
				case 122:
					num2 = 8;
					continue;
				case 16:
					num4++;
					num2 = 107;
					continue;
				case 7:
					if (flag)
					{
						num2 = 39;
						continue;
					}
					list.Add(Vector3FloatEx.b("ꗝ탟鿡\ud9e3鷥\ud9e7韩", a_).FormatWith(name, value).Replace(Vector3FloatEx.b("퓝", a_), Vector3FloatEx.b("苝軟", a_)));
					num2 = 34;
					continue;
				case 55:
					num2 = 68;
					continue;
				case 22:
					num2 = 4;
					continue;
				case 23:
					num2 = 26;
					continue;
				case 89:
					num2 = ((num3 > 1880373534) ? 20 : 53);
					continue;
				case 81:
					num2 = 17;
					continue;
				case 17:
					num2 = ((num3 != 1398108406) ? 52 : 10);
					continue;
				case 30:
					num2 = 74;
					continue;
				case 130:
					num2 = 86;
					continue;
				case 86:
					num2 = ((num3 != 2119178064) ? 44 : 66);
					continue;
				case 27:
					if (!(text2 == Vector3FloatEx.b("距뗟닡듣\ua9e5뫧뻩돫뫭ꧯꋱ뇳", a_)))
					{
						num2 = 137;
						continue;
					}
					goto IL_0f84;
				case 82:
				case 123:
					num2 = 70;
					continue;
				case 70:
					if (num5 < array2.Length)
					{
						thisPoint = array2[num5];
						flag5 = !flag2;
						num2 = 18;
					}
					else
					{
						num2 = 12;
					}
					continue;
				case 52:
					num2 = 125;
					continue;
				case 88:
					num2 = 19;
					continue;
				case 43:
					num2 = 129;
					continue;
				case 62:
					if (!(text2 == Vector3FloatEx.b("鳝迟跡裣菥觧蓩", a_)))
					{
						num2 = 78;
						continue;
					}
					goto IL_05ec;
				case 45:
					num2 = 42;
					continue;
				case 42:
					num2 = ((num3 != 697196164) ? 22 : 28);
					continue;
				case 128:
					num2 = 72;
					continue;
				case 77:
					if (!(text2 == Vector3FloatEx.b("鏝臟雡難迥郧\udee9듫\udaed", a_)))
					{
						num2 = 88;
						continue;
					}
					goto IL_05ec;
				case 100:
					num2 = 29;
					continue;
				case 129:
					num2 = 127;
					continue;
				case 127:
					num2 = ((num3 != 2916687773u) ? 108 : 27);
					continue;
				case 29:
					num2 = 106;
					continue;
				case 106:
					num2 = ((num3 != 3969205087u) ? 95 : 62);
					continue;
				case 78:
					num2 = 2;
					continue;
				case 38:
					num2 = 59;
					continue;
				case 118:
					num2 = ((num3 == 3546726435u) ? 109 : 100);
					continue;
				case 11:
					num2 = 105;
					continue;
				case 109:
					if (!(text2 == Vector3FloatEx.b("距ꗟꏡꧣ맥룧ꛩ귫귭뗯뿱뇳룵곷", a_)))
					{
						num2 = 13;
						continue;
					}
					goto IL_0f84;
				case 57:
					if (text2 == Vector3FloatEx.b("韝軟雡듣觥臧蓩飫", a_))
					{
						list.Add(Vector3FloatEx.b("ꗝ탟鿡\ud9e3鷥\ud9e7韩韫\udced路", a_).FormatWith(name, ((IntPoint)value).OutputInMm(), text));
						num2 = 33;
					}
					else
					{
						if (true)
						{
						}
						num2 = 30;
					}
					continue;
				case 135:
					num2 = 37;
					continue;
				case 37:
					num2 = ((num3 != 1790808172) ? 58 : 77);
					continue;
				case 132:
					num2 = 3;
					continue;
				case 84:
					num2 = 5;
					continue;
				case 5:
					num2 = ((num3 <= 900123620) ? 45 : 65);
					continue;
				case 93:
					if (flag4)
					{
						num2 = 121;
						continue;
					}
					goto case 16;
				case 31:
					num2 = 81;
					continue;
				case 95:
					num2 = 51;
					continue;
				case 119:
					if (!(text2 == Vector3FloatEx.b("賝ꗟ닡ꗣ꿥뫧뗩ꏫ룭뗯ꃱ룳럵ꣷ꧹", a_)))
					{
						num2 = 128;
						continue;
					}
					goto IL_0f84;
				case 21:
					num2 = 117;
					continue;
				case 14:
					num2 = 54;
					continue;
				case 83:
					num2 = 60;
					continue;
				case 110:
					num2 = 40;
					continue;
				case 96:
				case 107:
					num2 = 111;
					continue;
				case 111:
					if (num4 < customAttributes.Length)
					{
						Attribute attribute = customAttributes[num4];
						settingDescription = attribute as SettingDescription;
						flag4 = settingDescription != null;
						num2 = 93;
					}
					else
					{
						num2 = 115;
					}
					continue;
				case 115:
					name = propertyInfo.Name;
					value = propertyInfo.GetValue(this);
					flag3 = !ᜀ(propertyInfo);
					num2 = 104;
					continue;
				case 104:
					if (!flag3)
					{
						string name2 = propertyInfo.PropertyType.Name;
						text2 = name2;
						num3 = global::ᝄ.ᜀ(text2);
						num2 = 89;
					}
					else
					{
						num2 = 132;
					}
					continue;
				case 41:
					num2 = 69;
					continue;
				case 85:
					if (!(text2 == Vector3FloatEx.b("髝迟韡蛣諥跧", a_)))
					{
						num2 = 110;
						continue;
					}
					goto IL_05ec;
				case 116:
					if (!(text2 == Vector3FloatEx.b("韝軟雡ퟣ퓥", a_)))
					{
						num2 = 46;
						continue;
					}
					goto IL_05ec;
				case 36:
					num2 = 56;
					continue;
				case 71:
					if (!(text2 == Vector3FloatEx.b("針뗟뛡듣돥볧뗩룫럭ꃯ럱", a_)))
					{
						num2 = 23;
						continue;
					}
					goto IL_0f84;
				case 20:
					num2 = ((num3 <= 2677114448u) ? 131 : 99);
					continue;
				case 2:
				case 8:
				case 9:
				case 19:
				case 24:
				case 26:
				case 40:
				case 50:
				case 51:
				case 54:
				case 56:
				case 59:
				case 64:
				case 68:
				case 69:
				case 72:
				case 74:
				case 79:
				case 98:
				case 105:
				case 117:
				case 125:
				case 133:
				case 139:
					throw new NotImplementedException(Vector3FloatEx.b("ꯝ軟觡諣觥鿧蓩쳫髭觯英釳훵\udff7臹쳻菽⟿", a_).FormatWith(propertyInfo.PropertyType.Name));
				case 39:
					throw new Exception(Vector3FloatEx.b("觝藟싡蟣蟥蛧췩飫컭鿯蟱胳蛵跷軹\udcfb鿽\u20ff昁愃甅欇砉攋縍搏笑笓砕㠗甙爛㸝䄟ȡ圣別娧䌩䈫䤭\u102f匱䜳ᘵ伷弹᰻倽┿❁⁃晅㱇╉汋㥍≏㭑⁓㍕硗ⵙ㑛㽝ᑟݡባ\u0365\u1a67䩩ᡫ٭ᕯ剱ݳɵ\u0a77፹ቻ\u197dꁿ\uf181\ue583ﾅﮇꒉ", a_));
				case 61:
					num2 = 50;
					continue;
				case 48:
					num2 = 79;
					continue;
				case 3:
				case 76:
					num++;
					num2 = 134;
					continue;
				case 15:
					if (text2 == Vector3FloatEx.b("韝軟雡듣觥臧蓩飫뗭귯", a_))
					{
						IntPoint[] array = value as IntPoint[];
						text3 = Vector3FloatEx.b("藝", a_);
						flag2 = true;
						array2 = array;
						num5 = 0;
						num2 = 123;
					}
					else
					{
						num2 = 41;
					}
					continue;
				case 134:
				case 136:
					num2 = 92;
					continue;
				case 92:
					if (num < properties.Length)
					{
						propertyInfo = properties[num];
						text = "";
						customAttributes = Attribute.GetCustomAttributes(propertyInfo);
						num4 = 0;
						num2 = 96;
					}
					else
					{
						num2 = 32;
					}
					continue;
				case 53:
					num2 = 49;
					continue;
				case 49:
					num2 = ((num3 <= 1398108406) ? 84 : 80);
					continue;
				case 67:
					num2 = 97;
					continue;
				case 97:
					num2 = ((num3 != 2137120905) ? 48 : 71);
					continue;
				case 32:
					{
						list.Sort();
						File.WriteAllLines(fileName, list.ToArray());
						return;
					}
					IL_0f84:
					list.Add(Vector3FloatEx.b("ꗝ탟鿡\ud9e3鷥\ud9e7韩쳫췭탯觱웳诵菷짹臻", a_).FormatWith(name, value, ᜀ(propertyInfo.PropertyType, propertyInfo.PropertyType.Name), text));
					num2 = 1;
					continue;
					IL_05ec:
					list.Add(Vector3FloatEx.b("ꗝ탟鿡\ud9e3鷥\ud9e7韩韫\udced路", a_).FormatWith(name, value, text));
					num2 = 94;
					continue;
				}
				break;
			}
		}
	}

	public bool ReadSettings(string fileName)
	{
		switch (0)
		{
		}
		bool result = default;
		int num3 = default;
		string text2 = default;
		string text = default;
		string text3 = default;
		int num4 = default;
		bool flag4 = default;
		string[] array = default;
		bool flag3 = default;
		bool flag2 = default;
		while (true)
		{
			bool flag = File.Exists(fileName);
			int num = 17;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 17:
					if (flag)
					{
						num = 0;
						continue;
					}
					result = false;
					num = 8;
					continue;
				case 14:
					num3++;
					num = 2;
					continue;
				case 3:
					SetSetting(text2, text);
					num = 4;
					continue;
				case 16:
					text2 = text3.Substring(0, num4).Trim();
					text = text3.Substring(num4 + 1).Trim();
					num = 15;
					continue;
				case 15:
					if (true)
					{
					}
					num = ((text2.Length <= 0) ? 5 : 7);
					continue;
				case 1:
					result = true;
					num = 6;
					continue;
				case 11:
					if (flag4)
					{
						num = 16;
						continue;
					}
					goto case 14;
				case 4:
					num = 14;
					continue;
				case 5:
					num2 = 0;
					goto IL_01d3;
				case 0:
					array = File.ReadAllLines(fileName);
					num3 = 0;
					num = 12;
					continue;
				case 2:
				case 12:
					flag3 = num3 < array.Length;
					num = 10;
					continue;
				case 10:
					if (flag3)
					{
						text3 = array[num3];
						num4 = text3.IndexOf('=');
						flag4 = num4 > 0;
						num = 11;
					}
					else
					{
						num = 1;
					}
					continue;
				case 13:
					if (flag2)
					{
						num = 3;
						continue;
					}
					goto case 4;
				case 7:
					num = 9;
					continue;
				case 9:
					num2 = ((text.Length > 0) ? 1 : 0);
					goto IL_01d3;
				case 6:
				case 8:
					{
						return result;
					}
					IL_01d3:
					flag2 = (byte)num2 != 0;
					num = 13;
					continue;
				}
				break;
			}
		}
	}

	public bool SetSetting(string keyToSet, string valueToSetTo)
	{
		int a_ = 4;
		switch (0)
		{
		}
		bool result = default;
		uint num3 = default;
		PropertyInfo current = default;
		string text = default;
		int num5 = default;
		List<IntPoint> list = default;
		HashSet<string> hashSet = default;
		LegacyName legacyName = default;
		bool flag3 = default;
		string a_2 = default;
		int num4 = default;
		string A_ = default;
		bool flag7 = default;
		int num6 = default;
		string[] array3 = default;
		double[] array4 = default;
		Attribute[] customAttributes = default;
		bool flag6 = default;
		bool flag5 = default;
		bool flag4 = default;
		List<PropertyInfo>.Enumerator enumerator = default;
		bool flag2 = default;
		bool flag = default;
		while (true)
		{
			int num = 3;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 3:
					num = ((!(keyToSet != Vector3FloatEx.b("鋒뇔돖냘꿚드냞迠苢觤ꛦ鯨質黬믮黰ꏲ蟴飶髸黺軼賾", a_))) ? 9 : 11);
					continue;
				case 2:
					try
					{
						num = 92;
						while (true)
						{
							switch (num)
							{
							case 37:
							case 46:
							case 50:
							case 63:
							case 65:
							case 71:
							case 89:
							case 114:
							case 118:
							case 129:
								result = true;
								num = 113;
								continue;
							case 113:
								break;
							case 77:
								num = 64;
								continue;
							case 13:
								num = ((num3 == 1879034045) ? 83 : 135);
								continue;
							case 33:
								num = 44;
								continue;
							case 44:
								num = ((num3 == 1615808600) ? 43 : 15);
								continue;
							case 51:
								num = ((num3 > 2677114448u) ? 126 : 95);
								continue;
							case 74:
								current.SetValue(this, valueToSetTo);
								num = 110;
								continue;
							case 25:
								num = 22;
								continue;
							case 39:
								num = ((num3 == 3546726435u) ? 20 : 25);
								continue;
							case 116:
								num = 17;
								continue;
							case 6:
								num = 48;
								continue;
							case 29:
								num = 105;
								continue;
							case 105:
								num = ((num3 == 1880373534) ? 68 : 112);
								continue;
							case 91:
								num = 35;
								continue;
							case 19:
								num = 80;
								continue;
							case 80:
								num = ((num3 == 2119178064) ? 70 : 41);
								continue;
							case 95:
								num = 40;
								continue;
							case 40:
								num = ((num3 > 2137120905) ? 53 : 19);
								continue;
							case 68:
								if (text == Vector3FloatEx.b("韒뫔ꋖ믘럚룜连軠諢诤鏦", a_))
								{
									string text2 = ᜀ(valueToSetTo, '[', ']');
									string[] array = text2.Split(',');
									current.SetValue(this, new DoublePoint(double.Parse(array[0]), double.Parse(array[1])));
									num = 50;
								}
								else
								{
									num = 122;
								}
								continue;
							case 124:
								num5++;
								num = 57;
								continue;
							case 70:
								if (!(text == Vector3FloatEx.b("闒飔뛖귘\ua9da드\ua7de틠鯢훤", a_)))
								{
									num = 31;
									continue;
								}
								current.SetValue(this, new DMatrix3x3(valueToSetTo));
								num = 114;
								continue;
							case 11:
								num = 100;
								continue;
							case 100:
								num = ((num3 == 2711245919u) ? 59 : 119);
								continue;
							case 84:
								num = 128;
								continue;
							case 128:
								num = ((num3 == 2916687773u) ? 111 : 134);
								continue;
							case 99:
								current.SetValue(this, list.ToArray());
								num = 46;
								continue;
							case 56:
								num = ((num3 <= 1790808172) ? 33 : 13);
								continue;
							case 132:
								hashSet.Add(legacyName.Name);
								num = 124;
								continue;
							case 78:
							case 110:
								num = 89;
								continue;
							case 41:
								num = 121;
								continue;
							case 120:
								num = 42;
								continue;
							case 79:
								num = 103;
								continue;
							case 103:
								num = ((num3 == 900123620) ? 61 : 127);
								continue;
							case 117:
								num = 4;
								continue;
							case 4:
								num = ((num3 == 1790808172) ? 87 : 82);
								continue;
							case 81:
								num = 75;
								continue;
							case 121:
								num = 106;
								continue;
							case 106:
								num = ((num3 == 2137120905) ? 136 : 91);
								continue;
							case 30:
								if (flag3)
								{
									num = 74;
									continue;
								}
								current.SetValue(this, valueToSetTo.Replace(Vector3FloatEx.b("迒믔", a_), Vector3FloatEx.b("\ud9d2", a_)));
								num = 78;
								continue;
							case 82:
								num = 38;
								continue;
							case 9:
								num = 96;
								continue;
							case 134:
								num = 90;
								continue;
							case 61:
								if (text == Vector3FloatEx.b("髒믔ꏖ觘듚드뇞闠룢룤", a_))
								{
									a_2 = ᜀ(valueToSetTo, '[', ']');
									list = new List<IntPoint>();
									num4 = ᜀ(out A_, a_2, '[', ']', 0);
									num = 98;
								}
								else
								{
									num = 49;
								}
								continue;
							case 66:
								num = 125;
								continue;
							case 125:
								num = ((num3 == 1398108406) ? 26 : 120);
								continue;
							case 104:
								num = 21;
								continue;
							case 43:
								if (text == Vector3FloatEx.b("胒ꇔꗖ냘뗚뫜", a_))
								{
									flag3 = keyToSet == Vector3FloatEx.b("닒뇔돖냘꿚드냞迠苢觤ꛦ鯨質黬믮黰ꏲ蟴飶髸黺軼賾", a_);
									num = 30;
								}
								else
								{
									num = 9;
								}
								continue;
							case 28:
								num = 60;
								continue;
							case 59:
								if (text == Vector3FloatEx.b("髒믔ꏖ\uead8\ue9da", a_))
								{
									current.SetValue(this, (int)double.Parse(valueToSetTo));
									num = 71;
								}
								else
								{
									num = 77;
								}
								continue;
							case 108:
								if (!(text == Vector3FloatEx.b("釒뫔룖뗘뻚볜뇞", a_)))
								{
									num = 12;
									continue;
								}
								current.SetValue(this, bool.Parse(valueToSetTo));
								num = 118;
								continue;
							case 0:
								num = 62;
								continue;
							case 73:
								try
								{
									valueToSetTo = valueToSetTo.Replace('|', ',');
									valueToSetTo = valueToSetTo.Replace(' ', '_');
									current.SetValue(this, Enum.Parse(current.PropertyType, valueToSetTo.ToUpper()));
								}
								catch (Exception)
								{
								}
								num = 63;
								continue;
							case 31:
								num = 131;
								continue;
							case 138:
								if (text == Vector3FloatEx.b("韒뫔ꋖ믘럚룜", a_))
								{
									current.SetValue(this, double.Parse(valueToSetTo));
									num = 65;
								}
								else
								{
									num = 28;
								}
								continue;
							case 26:
								if (!(text == Vector3FloatEx.b("臒郔蟖飘鋚远胞껠뛢뇤\uabe6ꃨꗪ\ua8ec볮", a_)))
								{
									num = 116;
									continue;
								}
								goto IL_0e11;
							case 16:
							case 123:
								flag7 = num6 < array3.Length;
								num = 23;
								continue;
							case 23:
								if (flag7)
								{
									double.TryParse(array3[num6], out array4[num6]);
									num6++;
									num = 123;
								}
								else
								{
									num = 93;
								}
								continue;
							case 49:
								num = 34;
								continue;
							case 135:
								num = 29;
								continue;
							case 67:
								num = 107;
								continue;
							case 107:
								num = ((num3 <= 1398108406) ? 79 : 56);
								continue;
							case 55:
								num = 66;
								continue;
							case 57:
							case 101:
								num = 88;
								continue;
							case 88:
							{
								if (num5 >= customAttributes.Length)
								{
									num = 8;
									continue;
								}
								Attribute attribute = customAttributes[num5];
								legacyName = attribute as LegacyName;
								flag6 = legacyName != null;
								num = 54;
								continue;
							}
							case 15:
								num = 117;
								continue;
							case 72:
								num = 76;
								continue;
							case 36:
								num = 45;
								continue;
							case 136:
								if (!(text == Vector3FloatEx.b("鳒胔菖觘軚觜胞뗠뫢뗤ꋦ", a_)))
								{
									num = 36;
									continue;
								}
								goto IL_0e11;
							case 85:
								if (!(text == Vector3FloatEx.b("髒鯔釖郘韚釜胞뗠뫢뗤ꋦ", a_)))
								{
									num = 32;
									continue;
								}
								goto IL_0e11;
							case 119:
								num = 84;
								continue;
							case 58:
								if (text == Vector3FloatEx.b("髒믔ꏖ觘듚드뇞闠", a_))
								{
									string text3 = ᜀ(valueToSetTo, '[', ']');
									string[] array5 = text3.Split(',');
									current.SetValue(this, new IntPoint(double.Parse(array5[0]), double.Parse(array5[1])));
									num = 37;
								}
								else
								{
									num = 0;
								}
								continue;
							case 93:
								num = 129;
								continue;
							case 54:
								if (flag6)
								{
									num = 132;
									continue;
								}
								goto case 124;
							case 8:
								flag5 = hashSet.Contains(keyToSet);
								num = 3;
								continue;
							case 3:
								num = ((!flag5) ? 27 : 18);
								continue;
							case 111:
								if (!(text == Vector3FloatEx.b("胒胔蟖觘铚远诞뻠럢볤럦골", a_)))
								{
									num = 1;
									continue;
								}
								goto IL_0e11;
							case 115:
								num = 102;
								continue;
							case 87:
								if (text == Vector3FloatEx.b("黒듔ꏖꯘ닚ꗜ\uebde맠ퟢ", a_))
								{
									array3 = valueToSetTo.Split(',');
									array4 = new double[array3.Length];
									num6 = 0;
									num = 16;
								}
								else
								{
									num = 115;
								}
								continue;
							case 22:
								num = 94;
								continue;
							case 94:
								num = ((num3 != 3969205087u) ? 72 : 108);
								continue;
							case 83:
								if (!(text == Vector3FloatEx.b("臒郔蟖飘鋚远胞껠뗢ꃤ뗦ꗨꫪ뷬볮", a_)))
								{
									num = 81;
									continue;
								}
								goto IL_0e11;
							case 112:
								num = 130;
								continue;
							case 20:
								if (!(text == Vector3FloatEx.b("胒郔雖铘蓚跜鏞ꃠꃢꃤꫦ골ꗪ맬", a_)))
								{
									num = 104;
									continue;
								}
								goto IL_0e11;
							case 2:
								num = 109;
								continue;
							case 98:
							{
								string[] array2 = A_.Split(',');
								list.Add(new IntPoint(double.Parse(array2[0]) * 1000.0, double.Parse(array2[1]) * 1000.0));
								num4 = ᜀ(out A_, a_2, '[', ']', num4);
								flag4 = num4 != -1;
								num = 14;
								continue;
							}
							case 14:
								if (!flag4)
								{
									num = 99;
									continue;
								}
								goto case 98;
							case 1:
								num = 69;
								continue;
							case 53:
								num = ((num3 != 2386971688u) ? 6 : 138);
								continue;
							case 126:
								num = ((num3 <= 2916687773u) ? 11 : 39);
								continue;
							case 32:
								num = 5;
								continue;
							case 122:
								num = 133;
								continue;
							case 12:
								num = 47;
								continue;
							case 5:
							case 17:
							case 21:
							case 34:
							case 35:
							case 38:
							case 42:
							case 45:
							case 47:
							case 60:
							case 62:
							case 64:
							case 69:
							case 75:
							case 76:
							case 90:
							case 96:
							case 102:
							case 109:
							case 130:
							case 131:
							case 133:
								throw new NotImplementedException(Vector3FloatEx.b("ꛒ믔볖럘듚ꫜ뇞쇠韢鳤韦賨", a_));
							default:
								num = 137;
								continue;
							case 137:
								if (enumerator.MoveNext())
								{
									current = enumerator.Current;
									hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
									hashSet.Add(current.Name);
									customAttributes = Attribute.GetCustomAttributes(current);
									num5 = 0;
									num = 101;
								}
								else
								{
									num = 24;
								}
								continue;
							case 18:
							{
								string name = current.PropertyType.Name;
								text = name;
								num3 = global::ᝄ.ᜀ(text);
								num = 52;
								continue;
							}
							case 52:
								num = ((num3 <= 1880373534) ? 67 : 51);
								continue;
							case 127:
								num = 97;
								continue;
							case 48:
								num = 7;
								continue;
							case 7:
								num = ((num3 != 2677114448u) ? 2 : 58);
								continue;
							case 97:
								num = 86;
								continue;
							case 86:
								num = ((num3 != 1013376492) ? 55 : 85);
								continue;
							case 24:
								num = 10;
								continue;
							case 10:
								goto IL_1130;
								IL_0e11:
								num = 73;
								continue;
							}
							break;
						}
					}
					finally
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
					goto case 6;
				case 0:
					if (true)
					{
					}
					num = 7;
					continue;
				case 9:
					num2 = 0;
					goto IL_119a;
				case 11:
					num = 5;
					continue;
				case 5:
					num2 = ((keyToSet != Vector3FloatEx.b("닒뇔돖냘꿚드냞迠苢觤ꛦ鯨質黬믮黰ꏲ蟴飶髸黺軼賾", a_)) ? 1 : 0);
					goto IL_119a;
				case 7:
					enumerator = ConfigSettings.m_ᜀ.GetEnumerator();
					num = 2;
					continue;
				case 10:
					valueToSetTo = valueToSetTo.Replace(Vector3FloatEx.b("\uf1d2", a_), "").Trim();
					flag2 = valueToSetTo.Contains(Vector3FloatEx.b("\uf0d2\uf5d4", a_));
					num = 8;
					continue;
				case 8:
					if (flag2)
					{
						num = 4;
						continue;
					}
					goto case 0;
				case 1:
					if (flag)
					{
						num = 10;
						continue;
					}
					goto case 7;
				case 4:
					valueToSetTo = valueToSetTo.Substring(0, valueToSetTo.IndexOf('#'));
					num = 0;
					continue;
				case 6:
					{
						return result;
					}
					IL_1130:
					result = false;
					num = 6;
					continue;
					IL_119a:
					flag = (byte)num2 != 0;
					num = 1;
					continue;
				}
				break;
			}
		}
	}

	public void SetToDefault()
	{
		int a_ = 18;
		if (true)
		{
		}
		FilamentDiameter = 2.89;
		ExtrusionMultiplier = 1.0;
		FirstLayerThickness = 0.3;
		LayerThickness = 0.1;
		FirstLayerExtrusionWidth = 0.8;
		ExtrusionWidth = 0.4;
		NumberOfPerimeters = 2;
		NumberOfBottomLayers = 6;
		NumberOfTopLayers = 6;
		FirstLayerSpeed = 20.0;
		TopInfillSpeed = 20.0;
		BottomInfillSpeed = 20.0;
		SupportMaterialSpeed = 40;
		InterfaceLayerSpeed = 40;
		InfillSpeed = 50;
		BridgeSpeed = 20;
		AirGapSpeed = 15;
		BridgeFanSpeedPercent = 100;
		RetractWhenChangingIslands = true;
		OutsidePerimeterSpeed = 50;
		OutsidePerimeterExtrusionWidth = ExtrusionWidth;
		InsidePerimetersSpeed = 50;
		PerimeterAcceleration = 0;
		TravelSpeed = 200;
		FirstLayerToAllowFan = 2;
		SkirtDistanceFromObject = 6.0;
		NumberOfSkirtLoops = 1;
		NumberOfBrimLoops = 0;
		SkirtMinLength = 0;
		InfillPercent = 20.0;
		InfillExtendIntoPerimeter = 0.06;
		InfillStartingAngle = 45.0;
		InfillType = INFILL_TYPE.GRID;
		EnableRaft = false;
		RaftAirGap = 0.2;
		SupportAirGap = 0.3;
		RaftExtraDistanceAroundPart = 5.0;
		SupportType = SUPPORT_TYPE.GRID;
		GenerateSupportPerimeter = true;
		RaftExtruder = -1;
		BrimExtruder = -1;
		SupportLineSpacing = ExtrusionWidth * 5.0;
		SupportExtruder = -1;
		SupportXYDistanceFromObject = 0.7;
		SupportNumberOfLayersToSkipInZ = 1;
		SupportInterfaceLayers = 3;
		SupportInterfaceExtruder = -1;
		RetractionOnTravel = 4.5;
		RetractionSpeed = 45;
		RetractionOnExtruderSwitch = 14.5;
		UnretractExtraOnExtruderSwitch = 0.0;
		MinimumExtrusionBeforeRetraction = 0.0;
		WipeShieldDistanceFromObject = 0.0;
		AvoidCrossingPerimeters = true;
		WipeTowerSize = 5.0;
		MultiExtruderOverlapPercent = 0;
		MinimumLayerTimeSeconds = 5;
		MinimumPrintingSpeed = 10;
		FanSpeedMinPercent = 100;
		MinFanSpeedLayerTime = 300;
		FanSpeedMaxPercent = 100;
		MaxFanSpeedLayerTime = 300;
		ContinuousSpiralOuterPerimeter = false;
		StartCode = Vector3FloatEx.b("고틢헤\udee6짨룪\udfec\udeee쇰폲헴ퟶ\ud9f8\udbfa웼럾搀戂焄爆礈⬊礌怎ㄐℒ␔✖娘ᄚ娜ⴞဠ\u0322Ԥܦनପബ༮ᄰጲᔴ᜶ȸ嘺堼䬾㍀⩂♄杆㽈⩊⅌㩎㑐⁒彔\u1056恘歚絜罞䅠䍢䕤䝦䥨䭪䵬佮兰䡲ᑴᕶ\u0a78ᑺᅼ\u0a7e\uf580\ue682ꖄ\uf786\ue688\uf88a\ue48cﮎ\uf890ﲒﮔﺖ\uf798ﲚ鞜\ud89e鎠鮢薤螦覨讪趬辮醰鎲閴鞶馸肺\uf5bc킾곀ꛂ쿄胆\uf0c8流\uedcc諎\ue1d0\uf3d2\uf5d4\uf7d6律ﯚ\ufddc\uffde쇠\ud8e2鿤苦鯨蓪췬鯮駰雲헴鋶臸迺迼諾攀昂愄✆攈渊挌栎攐笒ἔ", a_);
		EndCode = Vector3FloatEx.b("고틢헤폦짨룪\uddec쿮퇰폲헴ퟶ\ud9f8\udbfa\uddfc\udffe℀⌂┄✆⤈⬊ⴌ⼎ㄐ㌒㔔㜖∘縚攜欞匠嘢䄤䈦嬨ପ䔬䨮倰䜲倴䔶\u1938吺嬼夾䭀โ瑄獆祈歊Ṍ罎煐獒畔睖祘筚絜罞䅠䍢䕤䝦䥨䭪䵬佮兰卲啴坶奸䁺ᕼ\u1a7e\ue080\uf782\ue084\ue386ꦈ\ue98a\ue88c\ueb8e놐ﮒ\uf094\uf696\ued98ﺚ\uef9c뾞캠얢쎤螦膨슪쮬辮좰\udcb2살鞶톸\udaba쮼\udabe\ue1c0ꫂ뇄\ueec6쏈蛊\uf5cc\ufbce\uf1d0\uf3d2\uf5d4\uf7d6律ﯚ\ufddc\uffde쇠쏢엤쟦짨쯪췬쿮퇰폲헴ퟶ\ud9f8\udbfa\uddfc\udffe℀㠂瘄猆氈笊紌樎挐怒㔔砖缘級\u171c", a_);
	}

	public bool ShouldGenerateRaft()
	{
		bool result = default;
		while (true)
		{
			int num = 3;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 3:
					if (true)
					{
					}
					if (EnableRaft)
					{
						num = 6;
						continue;
					}
					goto IL_0049;
				case 1:
					num2 = 0;
					goto IL_0084;
				case 5:
					num = 0;
					continue;
				case 0:
					num2 = ((RaftInterfaceThicknes_um > 0) ? 1 : 0);
					goto IL_0084;
				case 6:
					num = 4;
					continue;
				case 4:
					if (RaftBaseThickness_um > 0)
					{
						num = 5;
						continue;
					}
					goto IL_0049;
				case 2:
					{
						return result;
					}
					IL_0049:
					num = 1;
					continue;
					IL_0084:
					result = (byte)num2 != 0;
					num = 2;
					continue;
				}
				break;
			}
		}
	}

	private static string ᜀ(Type A_0, string A_1)
	{
		int a_ = 5;
		switch (0)
		{
		}
		string[] array2 = default;
		string result = default;
		bool flag3 = default;
		bool flag2 = default;
		while (true)
		{
			bool flag = true;
			string text = Vector3FloatEx.b("闓ꃕ맗동냛뿝苟軡臣웥뻧诩胫鯭闯臱컳훵", a_);
			FieldInfo[] fields = A_0.GetFields();
			FieldInfo[] array = fields;
			int num = 0;
			int num2 = 8;
			while (true)
			{
				int num3;
				switch (num2)
				{
				case 5:
					num++;
					num2 = 9;
					continue;
				case 10:
					text += Vector3FloatEx.b("\uf8d3\uf6d5", a_);
					num2 = 4;
					continue;
				case 14:
					num2 = 6;
					continue;
				case 6:
					num3 = ((array2[0] == A_1) ? 1 : 0);
					goto IL_016a;
				case 8:
				case 9:
					num2 = 0;
					continue;
				case 0:
				{
					if (num >= array.Length)
					{
						num2 = 1;
						continue;
					}
					FieldInfo fieldInfo = array[num];
					array2 = fieldInfo.ToString().Split(' ');
					num2 = 13;
					continue;
				}
				case 13:
					num2 = ((array2.Length != 2) ? 3 : 14);
					continue;
				case 4:
					text += array2[1];
					flag = false;
					num2 = 5;
					continue;
				case 1:
					result = text;
					num2 = 12;
					continue;
				case 2:
					if (flag3)
					{
						num2 = 11;
						continue;
					}
					goto case 5;
				case 11:
					if (true)
					{
					}
					flag2 = !flag;
					num2 = 7;
					continue;
				case 3:
					num3 = 0;
					goto IL_016a;
				case 7:
					if (flag2)
					{
						num2 = 10;
						continue;
					}
					goto case 4;
				case 12:
					{
						return result;
					}
					IL_016a:
					flag3 = (byte)num3 != 0;
					num2 = 2;
					continue;
				}
				break;
			}
		}
	}

	private string ᜀ(string A_0, char A_1, char A_2)
	{
		if (true)
		{
		}
		ᜀ(out var A_3, A_0, A_1, A_2, 0);
		return A_3;
	}

	private int ᜀ(out string A_0, string A_1, char A_2, char A_3, int A_4, int A_5 = -1)
	{
		switch (0)
		{
		}
		int num5 = default;
		int num2 = default;
		int num4 = default;
		bool flag3 = default;
		int num3 = default;
		bool flag6 = default;
		int result = default;
		bool flag5 = default;
		bool flag4 = default;
		bool flag2 = default;
		while (true)
		{
			bool flag = A_5 == -1;
			int num = 15;
			while (true)
			{
				int num6;
				switch (num)
				{
				case 15:
					if (flag)
					{
						num = 4;
						continue;
					}
					goto case 18;
				case 22:
					num5 = num2;
					A_0 = A_1.Substring(num4 + 1, num2 - (num4 + 1));
					num = 14;
					continue;
				case 17:
					num6 = 0;
					goto IL_0278;
				case 11:
					flag3 = num4 == -1;
					num = 10;
					continue;
				case 10:
					if (flag3)
					{
						num = 8;
						continue;
					}
					goto case 3;
				case 12:
				case 13:
					num2++;
					num = 1;
					continue;
				case 18:
					if (true)
					{
					}
					A_0 = "";
					num4 = -1;
					num3 = 0;
					num5 = -1;
					num2 = A_4;
					num = 7;
					continue;
				case 16:
					num3--;
					flag6 = num3 == 0;
					num = 19;
					continue;
				case 19:
					num = ((!flag6) ? 13 : 22);
					continue;
				case 6:
				case 14:
					result = num5;
					num = 23;
					continue;
				case 2:
					num = 20;
					continue;
				case 20:
					num6 = ((A_1[num2] == A_3) ? 1 : 0);
					goto IL_0278;
				case 21:
					num = ((!flag5) ? 5 : 11);
					continue;
				case 1:
				case 7:
					flag4 = num2 < A_5;
					num = 0;
					continue;
				case 0:
					if (flag4)
					{
						flag5 = A_1[num2] == A_2;
						num = 21;
					}
					else
					{
						num = 6;
					}
					continue;
				case 3:
					num3++;
					num = 12;
					continue;
				case 4:
					A_5 = A_1.Length;
					num = 18;
					continue;
				case 8:
					num4 = num2;
					num = 3;
					continue;
				case 5:
					num = ((num3 > 0) ? 2 : 17);
					continue;
				case 9:
					if (flag2)
					{
						num = 16;
						continue;
					}
					goto case 12;
				case 23:
					{
						return result;
					}
					IL_0278:
					flag2 = (byte)num6 != 0;
					num = 9;
					continue;
				}
				break;
			}
		}
	}

	static ConfigSettings()
	{
		ConfigSettings.m_ᜀ = typeof(ConfigSettings).GetProperties(BindingFlags.Instance | BindingFlags.Public).ToList();
	}
}
