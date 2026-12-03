using S100TidalHeightsAndStreamsGenerator.Types;

namespace S100TidalHeightsAndStreamsGenerator.Interface
{
    public interface IEX_Extent : IXmlAssist
    {
        string Description { get; set; }
        EX_GeographicExtent? GeographicElement { get; set; }
        EX_TemporalExtent? TemporalElement { get; set; }
        EX_VerticalExtent? VerticalElement { get; set; }
    }
}
