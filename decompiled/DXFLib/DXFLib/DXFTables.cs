using System.Collections.Generic;

namespace DXFLib;

public class DXFTables
{
	private List<DXFAppIDRecord> ᜀ = new List<DXFAppIDRecord>();

	private List<DXFBlockRecord> ᜁ = new List<DXFBlockRecord>();

	private List<DXFDimStyleRecord> ᜂ = new List<DXFDimStyleRecord>();

	private List<DXFLayerRecord> ᜃ = new List<DXFLayerRecord>();

	private List<DXFLineTypeRecord> ᜄ = new List<DXFLineTypeRecord>();

	private List<DXFStyleRecord> ᜅ = new List<DXFStyleRecord>();

	private List<DXFUCSRecord> ᜆ = new List<DXFUCSRecord>();

	private List<DXFViewRecord> ᜇ = new List<DXFViewRecord>();

	private List<DXFVPortRecord> ᜈ = new List<DXFVPortRecord>();

	[_1735("APPID", typeof(ᝃ))]
	public List<DXFAppIDRecord> AppIDs => ᜀ;

	[_1735("BLOCK_RECORD", typeof(ᜦ))]
	public List<DXFBlockRecord> Blocks => ᜁ;

	[_1735("DIMSTYLE", typeof(_171D))]
	public List<DXFDimStyleRecord> DimStyles => ᜂ;

	[_1735("LAYER", typeof(ᜤ))]
	public List<DXFLayerRecord> Layers => ᜃ;

	[_1735("LTYPE", typeof(ᜟ))]
	public List<DXFLineTypeRecord> LineTypes => ᜄ;

	[_1735("STYLE", typeof(_171E))]
	public List<DXFStyleRecord> Styles => ᜅ;

	[_1735("UCS", typeof(ᜡ))]
	public List<DXFUCSRecord> UCS => ᜆ;

	[_1735("VIEW", typeof(_171C))]
	public List<DXFViewRecord> Views => ᜇ;

	[_1735("VPORT", typeof(ᝀ))]
	public List<DXFVPortRecord> VPorts => ᜈ;
}
