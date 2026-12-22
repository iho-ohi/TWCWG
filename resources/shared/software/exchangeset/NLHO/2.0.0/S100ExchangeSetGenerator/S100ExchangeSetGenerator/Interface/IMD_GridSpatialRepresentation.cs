using S100ExchangeSetGenerator.Types;
using static S100ExchangeSetGenerator.Types.Enumerations;

namespace S100ExchangeSetGenerator.Interface
{
    public interface IMD_GridSpatialRepresentation : IMD_SpatialRepresentation
    {
        MD_Scope? Scope { get; set; }
        int NumberOfDimensions { get; set; }
        MD_Dimension? AxisDimensionProperties { get; set; }
        MD_CellGeometryCodeEnum CellGeometry { get; set; }
        bool TransformationParameterAvailability { get; set; }
    }
}