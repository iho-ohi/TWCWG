namespace S100ExchangeSetGenerator.Interface
{
    public interface IMD_Identifier : IXmlAssist
    {
        string Code { get; set; }
        string Description { get; set; }
    }
}
