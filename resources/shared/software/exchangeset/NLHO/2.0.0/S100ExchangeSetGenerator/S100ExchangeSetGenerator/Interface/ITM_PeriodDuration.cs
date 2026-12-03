using S100ExchangeSetGenerator.Types;

namespace S100ExchangeSetGenerator.Interface
{
    public interface ITM_PeriodDuration : IXmlAssist
    {
        DatasetDeliveryInterval? DeliveryInterval { get; set; }
    }
}
