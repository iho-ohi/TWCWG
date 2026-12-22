namespace S100ExchangeSetGenerator.Interface
{
    public interface IS100_19115DatasetMetadata : IXmlAssist
    {
        string FileName { get; set; }
    
        string FileUrl { get; set; }
    }
}
