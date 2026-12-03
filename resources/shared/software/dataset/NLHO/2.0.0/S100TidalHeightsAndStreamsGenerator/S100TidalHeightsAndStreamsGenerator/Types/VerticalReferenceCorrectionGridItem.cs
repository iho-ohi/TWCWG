using NetTopologySuite.Geometries;

namespace S100TidalHeightsAndStreamsGenerator.Types
{
    public class VerticalReferenceCorrectionGridItem
    {
        public float Longitude { get; set; } = 0f;
        public float Latitude { get; set; } = 0f;
        public float Correction { get; set;} = 0f;
        public Geometry? Geometry { get; set; } = null;
    }
}
