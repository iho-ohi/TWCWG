using S100TidalHeightsAndStreamsGenerator.Types;

namespace S100TidalHeightsAndStreamsGenerator.Interface
{
    public interface ICI_Party : IXmlAssist
    {
        string Name { get; set; }
        CI_Contact[] ContactInfo { get; set; }
        MD_Identifier[] PartyIdentifier { get; set; }
    }
}
