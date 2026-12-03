using static S100ExchangeSetGenerator.Types.Enumerations;

namespace S100ExchangeSetGenerator.Interface
{
    public interface ICI_Telephone : IXmlAssist
    {
        string Number { get; set; }
        CI_TelephoneTypeEnum? NumberType { get; set; }
    }
}
