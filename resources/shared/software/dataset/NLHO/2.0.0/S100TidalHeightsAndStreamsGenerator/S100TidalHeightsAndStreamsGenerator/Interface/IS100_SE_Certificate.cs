namespace S100TidalHeightsAndStreamsGenerator.Interface
{
    public interface IS100_SE_Certificate : IXmlAssist
    {
        string Certificate { get; set; }
        string Id { get; set; }
        string Issuer { get; set; }
    }
}