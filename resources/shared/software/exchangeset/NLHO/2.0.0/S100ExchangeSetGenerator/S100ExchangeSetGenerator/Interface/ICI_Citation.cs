using S100ExchangeSetGenerator.Types;
using static S100ExchangeSetGenerator.Types.Enumerations;

namespace S100ExchangeSetGenerator.Interface
{
    public interface ICI_Citation : IXmlAssist
    {
        string Title { get; set; }
        string AlternateTitle { get; set; }
        CI_Date? Date { get; set; }
        string Edition { get; set; }
        DateTime EditionDate { get; set; }
        MD_Identifier Identifier { get; set; }
        CI_Responsibility CitedResponsibleParty { get; set; }
        CI_PresentationFormCodeEnum? PresentationForm { get; set; }
    }
}
