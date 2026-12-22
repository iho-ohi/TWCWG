namespace S100TidalHeightsAndStreamsGenerator.Interface
{
    public interface IEX_GeographicBoundingBox : IEX_GeographicExtent
    {
        double WestBoundLongitude { get; set; }
        double EastBoundLongitude { get; set; }
        double NorthBoundLatitude { get; set; }
        double SouthBoundLatitude { get; set; }
    }
}