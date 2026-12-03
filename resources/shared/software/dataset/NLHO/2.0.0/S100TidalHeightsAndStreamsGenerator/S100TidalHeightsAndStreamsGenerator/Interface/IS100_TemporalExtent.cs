namespace S100TidalHeightsAndStreamsGenerator.Interface
{
    public interface IS100_TemporalExtent : IXmlAssist
    {
        /// <summary>
        ///     The instant at which the temporal extent begins
        /// </summary>
        DateTime TimeInstantBegin { get; set; }

        /// <summary>
        ///     
        /// </summary>
        DateTime TimeInstantEnd { get; set; }
    }
}