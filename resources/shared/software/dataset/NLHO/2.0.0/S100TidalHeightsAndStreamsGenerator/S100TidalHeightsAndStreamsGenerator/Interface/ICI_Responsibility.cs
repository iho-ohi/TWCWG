using S100TidalHeightsAndStreamsGenerator.Types;
using static S100TidalHeightsAndStreamsGenerator.Types.Enumerations;

namespace S100TidalHeightsAndStreamsGenerator.Interface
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