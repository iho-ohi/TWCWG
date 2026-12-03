namespace S100TidalHeightsAndStreamsGenerator.Types
{
    public class StreamDataContainer
    {
        public long Id { get; set; }
        public StreamDataItem[,] Grid2DData { get; set; } = new StreamDataItem[0, 0];
        public string Grid2DataTempFilePath { get; set; } = string.Empty;
        public List<StreamDataItem> LinearData { get; set; } = new List<StreamDataItem>();
        public string LinearDataTempFilePath { get; set; } = string.Empty;
        public bool TimeSeriesIsRelative { get; set; } = false;
        public List<TidalExtreme> ReferenceTimePoints { get; set; } = new List<TidalExtreme>();
        public DateTime StartDate { get; set; } = DateTime.MinValue;
        public DateTime EndDate { get; set; } = DateTime.MinValue;
        public List<(double Lat, double Lon)> PointCloud { get; set; } = new List<(double Lat, double Lon)>();
    }
}
