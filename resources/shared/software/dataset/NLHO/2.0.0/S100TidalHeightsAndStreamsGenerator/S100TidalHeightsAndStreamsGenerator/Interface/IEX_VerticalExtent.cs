using S100TidalHeightsAndStreamsGenerator.Types;

namespace S100TidalHeightsAndStreamsGenerator.Interface
{
    public interface IEX_VerticalExtent : IXmlAssist
    {
        double MinimumValue { get; set; }
        double MaximumValue { get; set; }
        MD_ReferenceSystem? VerticalCRSId { get; set; }
    }
}
