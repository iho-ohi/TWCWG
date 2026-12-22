namespace S100TidalHeightsAndStreamsGenerator.Interface
{
    public interface IEX_BoundingPolygon : IEX_GeographicExtent
    {
        double[] Latitude { get; set; }
        double[] Longitude { get; set; }
    }
}
