using S100TidalHeightsAndStreamsGenerator.Types;
using static S100TidalHeightsAndStreamsGenerator.Types.Enumerations;

namespace S100TidalHeightsAndStreamsGenerator.Interface
{
    public interface IMD_SecurityContraints : IMD_Constraints
    {
        MD_ClassificationCodeEnum? Classification { get; set; }
        string UserNote { get; set; }
        string ClassificationSystem { get; set; }
        string HandlingDescription { get; set; }
    }
}