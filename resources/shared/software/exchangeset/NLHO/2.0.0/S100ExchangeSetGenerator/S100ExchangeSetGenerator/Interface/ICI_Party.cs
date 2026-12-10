using S100ExchangeSetGenerator.Types;

namespace S100ExchangeSetGenerator.Interface
{
    public interface ICI_Party : IXmlAssist
    {
        string Name { get; set; }
        CI_Contact[] ContactInfo { get; set; }
        MD_Identifier[] PartyIdentifier { get; set; }
    }
}
