using static S100TidalHeightsAndStreamsGenerator.Types.Enumerations;

namespace S100TidalHeightsAndStreamsGenerator.Types
{
    [Serializable]
    public class WaterLevelDataItem : DataItem
    {
        public float Height { get; set; } = -9999.0f;
        public WaterLevelTrend Trend { get; set; } = WaterLevelTrend.unknown;
        public float Uncertainty { get; set; } = -1f;
    }
}
