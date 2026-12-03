using S100ExchangeSetGenerator.Types;
using static S100ExchangeSetGenerator.Types.Enumerations;

namespace S100ExchangeSetGenerator.Interface
{
    public interface IMD_SecurityContraints : IMD_Constraints
    {
        MD_ClassificationCodeEnum? Classification { get; set; }
        string UserNote { get; set; }
        string ClassificationSystem { get; set; }
        string HandlingDescription { get; set; }
    }
}