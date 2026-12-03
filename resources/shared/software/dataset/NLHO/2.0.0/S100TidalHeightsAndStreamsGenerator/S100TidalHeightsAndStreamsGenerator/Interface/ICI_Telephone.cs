using static S100TidalHeightsAndStreamsGenerator.Types.Enumerations;

namespace S100TidalHeightsAndStreamsGenerator.Interface
{
    public interface ICI_Telephone : IXmlAssist
    {
        string Number { get; set; }
        CI_TelephoneTypeEnum? NumberType { get; set; }
    }
}
