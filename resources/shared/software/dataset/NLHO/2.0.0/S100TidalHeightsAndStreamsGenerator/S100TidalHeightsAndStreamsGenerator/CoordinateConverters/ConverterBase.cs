namespace S100TidalHeightsAndStreamsGenerator.Interface
{
    public abstract class ConverterBase : IConverterBase
    {
        public abstract (double Longitude, double Latitude) ToWgs84(double easting, double northing);
        public abstract (double Easting, double Northing) FromWgs84(double longitude, double latitude);
    }
}
