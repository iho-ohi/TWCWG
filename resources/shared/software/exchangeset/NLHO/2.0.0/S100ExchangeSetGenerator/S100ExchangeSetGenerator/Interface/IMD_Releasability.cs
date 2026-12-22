using S100ExchangeSetGenerator.Types;
using static S100ExchangeSetGenerator.Types.Enumerations;

namespace S100ExchangeSetGenerator.Interface
{
    public interface IMD_Releasability : IXmlAssist
    {
        CI_Responsibility[] Addressee { get; set; }
        string Statement { get; set; }
        MD_RestrictionCodeEnum[] DisseminationConstraints { get; set; }
    }
}