using S100ExchangeSetGenerator.Types;
using static S100ExchangeSetGenerator.Types.Enumerations;

namespace S100ExchangeSetGenerator.Interface
{
    public interface ICI_Responsibility : IXmlAssist
    {
        /// <summary>
        /// 
        /// </summary>
        CI_RoleCodeEnum? Role { get; set; }

        /// <summary>
        /// 
        /// </summary>
        EX_Extent[] Extent { get; set; }

        /// <summary>
        /// 
        /// </summary>
        CI_Party[] Party { get; set; }
    }
}