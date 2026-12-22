using static S100TidalHeightsAndStreamsGenerator.Types.Enumerations;

namespace S100TidalHeightsAndStreamsGenerator.Interface
{
    public interface IMD_LegalConstraints : IMD_Constraints
    {
        MD_RestrictionCodeEnum[] AccessConstraints { get; set; }
        MD_RestrictionCodeEnum[] UserConstraints { get; set; }
        string[] OtherConstraints { get; set; }
    }
}