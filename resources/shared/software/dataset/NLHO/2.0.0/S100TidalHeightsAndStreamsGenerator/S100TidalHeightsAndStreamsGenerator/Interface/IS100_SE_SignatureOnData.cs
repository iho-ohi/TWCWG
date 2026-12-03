namespace S100TidalHeightsAndStreamsGenerator.Interface
{
    public interface IS100_SE_SignatureOnData : IXmlAssist
    {
        string Certificate { get; set; }
        string CertificateRef { get; set; }
        string Id { get; set; }
    }
}