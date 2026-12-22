using S100ExchangeSetGenerator.Types;

namespace S100ExchangeSetGenerator.Interface
{
    public interface IEX_VerticalExtent : IXmlAssist
    {
        double MinimumValue { get; set; }
        double MaximumValue { get; set; }
        MD_ReferenceSystem? VerticalCRSId { get; set; }
    }
}
