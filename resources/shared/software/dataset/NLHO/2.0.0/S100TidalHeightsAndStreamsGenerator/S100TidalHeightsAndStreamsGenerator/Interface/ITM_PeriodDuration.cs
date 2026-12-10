using S100TidalHeightsAndStreamsGenerator.Types;

namespace S100TidalHeightsAndStreamsGenerator.Interface
{
    public interface ITM_PeriodDuration : IXmlAssist
    {
        DatasetDeliveryInterval? DeliveryInterval { get; set; }
    }
}
