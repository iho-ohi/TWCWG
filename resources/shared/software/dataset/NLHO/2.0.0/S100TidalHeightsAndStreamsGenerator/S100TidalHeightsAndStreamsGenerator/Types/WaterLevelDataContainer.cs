namespace S100TidalHeightsAndStreamsGenerator.Types
{
    public class WaterLevelDataContainer
    {
        public long Id { get; set; }
        public WaterLevelDataItem[,] Grid2DData { get; set; } = new WaterLevelDataItem[0, 0];
        public string Grid2DataTempFilePath { get; set; } = string.Empty;
        public List<WaterLevelDataItem> LinearData { get; set; } = new List<WaterLevelDataItem>();
        public string LinearDataTempFilePath { get; set; } = string.Empty;
        public bool TimeSeriesIsRelative { get; set; } = false;
        public List<DateTime> ReferenceTimePoints { get; set; } = new List<DateTime>();
        public DateTime StartDate { get; set; } = DateTime.MinValue;
        public DateTime EndDate { get; set; } = DateTime.MinValue;
        public List<(double Lat, double Lon)> PointCloud { get; set; } = new List<(double Lat, double Lon)>();
    }
}
