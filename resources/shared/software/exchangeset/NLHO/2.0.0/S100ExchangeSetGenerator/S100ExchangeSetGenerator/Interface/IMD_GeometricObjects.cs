using static S100ExchangeSetGenerator.Types.Enumerations;

namespace S100ExchangeSetGenerator.Interface
{
    public interface IMD_GeometricObjects : IXmlAssist
    {
        MD_GeometricObjectTypeCodeEnum GeometricObjectType { get; set; }
        int GeometricObjectCount { get; set; }
    }
}
