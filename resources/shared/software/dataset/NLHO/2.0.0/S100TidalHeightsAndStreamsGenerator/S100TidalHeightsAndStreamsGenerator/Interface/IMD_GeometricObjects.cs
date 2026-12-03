using static S100TidalHeightsAndStreamsGenerator.Types.Enumerations;

namespace S100TidalHeightsAndStreamsGenerator.Interface
{
    public interface IMD_GeometricObjects : IXmlAssist
    {
        MD_GeometricObjectTypeCodeEnum GeometricObjectType { get; set; }
        int GeometricObjectCount { get; set; }
    }
}
