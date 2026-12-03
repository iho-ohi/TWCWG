namespace S100TidalHeightsAndStreamsGenerator.Types
{
    [Serializable]
    public class DataItem
    {
        public DateTime TimeStamp { get; set; } = DateTime.MinValue;
        public double Longitude { get; set; }
        public double Latitude { get; set; }
        public double LatSpacing { get; set; } = -9999.0;
        public double LonSpacing { get; set; } = -9999.0;
        public bool Assigned { get; set; } = false;
        public int x { get; set; }
        public int y { get; set; }
    }
}
