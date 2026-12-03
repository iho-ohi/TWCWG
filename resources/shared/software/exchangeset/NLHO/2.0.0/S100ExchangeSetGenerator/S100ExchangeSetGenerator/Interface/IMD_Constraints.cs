using S100ExchangeSetGenerator.Types;

namespace S100ExchangeSetGenerator.Interface
{
    public interface IMD_Constraints : IXmlAssist
    {
        string[] UseLimitation { get; set; }
        MD_Scope? ConstraintApplicationScope { get; set; }
        MD_BrowseGraphic[] Graphic { get; set; }
        CI_Citation[] Reference { get; set; }
        MD_Releasability? Releasability { get; set; }
        CI_Responsibility[] ResponsibleParty { get; set; }
    }
}