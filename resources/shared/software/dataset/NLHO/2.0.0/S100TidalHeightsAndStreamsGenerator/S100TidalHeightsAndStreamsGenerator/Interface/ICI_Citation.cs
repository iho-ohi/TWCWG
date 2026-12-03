using S100TidalHeightsAndStreamsGenerator.Types;
using static S100TidalHeightsAndStreamsGenerator.Types.Enumerations;

namespace S100TidalHeightsAndStreamsGenerator.Interface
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
