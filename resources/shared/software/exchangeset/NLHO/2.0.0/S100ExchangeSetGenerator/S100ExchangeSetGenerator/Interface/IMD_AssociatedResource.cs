using S100ExchangeSetGenerator.Types;

namespace S100ExchangeSetGenerator.Interface
{
    public interface IMD_AssociatedResource : IXmlAssist
    {
        CI_Citation Name { get; set; }
        string AssociationType { get; set; }
    }
}
