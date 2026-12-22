namespace S100TidalHeightsAndStreamsGenerator.Interface
{
    public interface IMD_Identifier : IXmlAssist
    {
        string Code { get; set; }
        string Description { get; set; }
    }
}
