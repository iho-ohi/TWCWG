namespace S100TidalHeightsAndStreamsGenerator.Interface
{
    public interface IEX_TemporalExtent : IXmlAssist
    {
        DateTime StartDate { get; set; }
        DateTime EndDate { get; set; }
    }
}
