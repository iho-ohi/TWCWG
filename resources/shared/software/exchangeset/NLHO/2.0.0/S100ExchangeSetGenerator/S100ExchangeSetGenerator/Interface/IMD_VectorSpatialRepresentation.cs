using S100ExchangeSetGenerator.Types;
using static S100ExchangeSetGenerator.Types.Enumerations;

namespace S100ExchangeSetGenerator.Interface
{
    public interface IMD_VectorSpatialRepresentation : IMD_SpatialRepresentation
    {
        MD_Scope? Scope { get; set; }
        MD_TopologyLevelCodeEnum? TopologyLevel { get; set; }
        MD_GeometricObjects[] GeometricObjects { get; set; }
    }
}
