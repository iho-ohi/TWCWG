namespace S100TidalHeightsAndStreamsGenerator.Types
{
    [Serializable]
    public class StreamDataItem : DataItem
    {
        public float Direction { get; set; }
        public float Speed { get; set; }
        public float DirectionSpring { get; set; }
        public float SpeedSpring { get; set; }
        public float DirectionNeap { get; set; }
        public float SpeedNeap { get; set; }
    }
}
