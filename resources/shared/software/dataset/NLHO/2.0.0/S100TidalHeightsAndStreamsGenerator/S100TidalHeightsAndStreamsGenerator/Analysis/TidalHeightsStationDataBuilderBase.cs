namespace S100TidalHeightsAndStreamsGenerator.Analysis
{
    public abstract class TidalHeightsStationDataBuilderBase : StationDataBuilderBase
    {
        public abstract float WaterLevelThreshHold { get; set; }
    }
}
