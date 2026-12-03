using S100TidalHeightsAndStreamsGenerator.Types;
using static S100TidalHeightsAndStreamsGenerator.Types.Enumerations;

namespace S100TidalHeightsAndStreamsGenerator.Interface
{
    public interface IMD_VectorSpatialRepresentation : IMD_SpatialRepresentation
    {
        MD_Scope? Scope { get; set; }
        MD_TopologyLevelCodeEnum TopologyLevel { get; set; }
        MD_GeometricObjects[] GeometricObjects { get; set; }
    }
}
