namespace S100ExchangeSetGenerator.Interface
{
    public interface IEX_TemporalExtent : IXmlAssist
    {
        DateTime StartDate { get; set; }
        DateTime EndDate { get; set; }
    }
}
