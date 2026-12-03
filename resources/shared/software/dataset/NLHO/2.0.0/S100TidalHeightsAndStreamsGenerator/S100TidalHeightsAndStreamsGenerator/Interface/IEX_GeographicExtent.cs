namespace S100TidalHeightsAndStreamsGenerator.Interface
{
    public interface IEX_GeographicExtent : IXmlAssist
    {
        bool? ExtentTypeCode { get; set; }
    }
}
