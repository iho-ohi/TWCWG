using S100ExchangeSetGenerator.Types;

namespace S100ExchangeSetGenerator.Interface
{
    public interface IEX_Extent : IXmlAssist
    {
        string Description { get; set; }
        EX_GeographicExtent? GeographicExtent { get; set; }
        EX_TemporalExtent? TemporalExtent { get; set; }
        EX_VerticalExtent? VerticalExtent { get; set; }
    }
}
