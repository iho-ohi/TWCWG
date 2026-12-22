using S100TidalHeightsAndStreamsGenerator.Types;
using static S100TidalHeightsAndStreamsGenerator.Types.Enumerations;

namespace S100TidalHeightsAndStreamsGenerator.Interface
{
    public interface IMD_Releasability : IXmlAssist
    {
        CI_Responsibility[] Addressee { get; set; }
        string Statement { get; set; }
        MD_RestrictionCodeEnum[] DisseminationConstraints { get; set; }
    }
}