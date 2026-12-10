using S100TidalHeightsAndStreamsGenerator.Types;
using static S100TidalHeightsAndStreamsGenerator.Types.Enumerations;

namespace S100TidalHeightsAndStreamsGenerator.Interface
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