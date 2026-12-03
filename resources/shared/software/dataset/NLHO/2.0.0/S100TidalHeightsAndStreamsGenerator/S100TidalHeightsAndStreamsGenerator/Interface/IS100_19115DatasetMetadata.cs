namespace S100TidalHeightsAndStreamsGenerator.Interface
{
    public interface IS100_19115DatasetMetadata : IXmlAssist
    {
        string FileName { get; set; }
    
        string FileUrl { get; set; }
    }
}
