namespace S100TidalHeightsAndStreamsGenerator.Interface
{
    public interface IConverterBase
    {
        (double Easting, double Northing) FromWgs84(double longitude, double latitude);
        (double Longitude, double Latitude) ToWgs84(double easting, double northing);
    }
}